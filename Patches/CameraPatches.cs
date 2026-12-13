using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace TT_CameraFPSUnlocker.Patches
{
    internal static class CameraPatches
    {
        private static bool s_Initialized;
        private static bool s_InitFailed;
        private static bool s_HasLoggedUpdateError;

        private static AccessTools.FieldRef<TankCamera, Tank> s_PassiveFollowTankRef;
        private static AccessTools.FieldRef<TankCamera, float> s_TankVelDampingRef;

        private static Action<TankCamera> s_GauntletCameraUpdate;
        private static Action<TankCamera, Tank> s_UpdatePlayerControlledCamera;

        private static Tank s_LastInterpolatedTank;

        internal static bool EnsureInitialized()
        {
            if (s_Initialized) return true;
            if (s_InitFailed) return false;

            try
            {
                s_PassiveFollowTankRef = AccessTools.FieldRefAccess<TankCamera, Tank>("m_PassiveFollowTank");
                s_TankVelDampingRef = AccessTools.FieldRefAccess<TankCamera, float>("tankVelDamping");

                MethodInfo gauntletMethod = AccessTools.Method(typeof(TankCamera), "GauntletCameraUpdate");
                MethodInfo playerCamMethod = AccessTools.Method(typeof(TankCamera), "UpdatePlayerControlledCamera", new[] { typeof(Tank) });

                if (gauntletMethod == null || playerCamMethod == null)
                {
                    throw new MissingMethodException("TankCamera update methods could not be resolved.");
                }

                s_GauntletCameraUpdate = AccessTools.MethodDelegate<Action<TankCamera>>(gauntletMethod);
                s_UpdatePlayerControlledCamera = AccessTools.MethodDelegate<Action<TankCamera, Tank>>(playerCamMethod);

                s_Initialized = true;
                return true;
            }
            catch (Exception e)
            {
                s_InitFailed = true;
                Debug.LogError($"[{CameraFPSUnlockerMod.MOD_NAME}]: Failed to initialize TankCamera accessors; mod camera patches disabled.\n{e}");
                return false;
            }
        }

        internal static void ResetInterpolation()
        {
            SyncTechInterpolation(null, false);
        }

        private static void SyncTechInterpolation(Tank targetTank, bool shouldInterpolate)
        {
            if (s_LastInterpolatedTank != null && (s_LastInterpolatedTank != targetTank || !shouldInterpolate))
            {
                if (s_LastInterpolatedTank.rbody != null && s_LastInterpolatedTank.rbody.interpolation != RigidbodyInterpolation.None)
                {
                    s_LastInterpolatedTank.rbody.interpolation = RigidbodyInterpolation.None;
                }
                s_LastInterpolatedTank = null;
            }

            if (shouldInterpolate && targetTank != null && targetTank.rbody != null)
            {
                if (targetTank.rbody.interpolation != RigidbodyInterpolation.Interpolate)
                {
                    targetTank.rbody.interpolation = RigidbodyInterpolation.Interpolate;
                }
                s_LastInterpolatedTank = targetTank;
            }
        }

        private static Vector3 GetInterpolatedWorldCenterOfMass(Tank tank)
        {
            if (tank != null && tank.rbody != null && tank.rbody.interpolation != RigidbodyInterpolation.None)
            {
                return tank.trans.TransformPoint(tank.rbody.centerOfMass);
            }
            return tank.WorldCenterOfMass;
        }

        [HarmonyPatch(typeof(TankCamera), "FixedUpdate")]
        internal static class CameraFixedUpdatePatch
        {
            internal static bool Prepare() => EnsureInitialized();

            internal static bool Prefix()
            {
                return !ModSettings.ModActive.Value;
            }
        }

        [HarmonyPatch(typeof(TankCamera), "Update")]
        internal static class CameraUpdatePatch
        {
            internal static bool Prepare() => EnsureInitialized();

            internal static void Postfix(TankCamera __instance)
            {
                bool modActive = ModSettings.ModActive.Value;
                Tank passiveFollowTank = s_PassiveFollowTankRef(__instance);
                Tank playerTank = Singleton.playerTank;
                Tank trackedTank = passiveFollowTank != null ? passiveFollowTank : playerTank;

                SyncTechInterpolation(trackedTank, modActive && ModSettings.InterpolateTech.Value);

                if (!modActive || Time.timeScale <= 0f || Time.deltaTime <= 0f)
                {
                    return;
                }

                try
                {
                    if (passiveFollowTank != null)
                    {
                        s_GauntletCameraUpdate(__instance);
                        return;
                    }

                    ref float velDamping = ref s_TankVelDampingRef(__instance);
                    float origDamping = velDamping;

                    try
                    {
                        float fixedDt = Time.fixedDeltaTime;
                        if (fixedDt > 0f)
                        {
                            //tankVelDamping isnt multiplied by deltaTime in vanilla so at more than 60hz it snaps way too fast, this scales it back to how it normally feels (NO MORE ARBITRARY CAMERA SETTINGS!!!)
                            velDamping = 1f - Mathf.Pow(1f - Mathf.Clamp01(origDamping), Time.deltaTime / fixedDt);
                        }

                        s_UpdatePlayerControlledCamera(__instance, playerTank);
                    }
                    finally
                    {
                        velDamping = origDamping;
                    }
                }
                catch (Exception e)
                {
                    if (!s_HasLoggedUpdateError)
                    {
                        Debug.LogError($"[{CameraFPSUnlockerMod.MOD_NAME}]: Failed to update camera.\n{e}");
                        s_HasLoggedUpdateError = true;
                    }
                }
            }
        }

        [HarmonyPatch] //swap out Tank.WorldCenterOfMass in the camera methods cuz rbody.worldCenterOfMass stays at 50hz while trans.position is what actually interpolates
        internal static class InterpolatedCameraCenterOfMassPatch
        {
            private static readonly MethodInfo s_WorldComGetter =
                AccessTools.PropertyGetter(typeof(Tank), nameof(Tank.WorldCenterOfMass));

            private static readonly MethodInfo s_InterpolatedComHelper =
                AccessTools.Method(typeof(CameraPatches), nameof(GetInterpolatedWorldCenterOfMass));

            internal static bool Prepare() => EnsureInitialized() && s_WorldComGetter != null && s_InterpolatedComHelper != null;

            internal static IEnumerable<MethodBase> TargetMethods()
            {
                yield return AccessTools.Method(typeof(TankCamera), "UpdatePlayerControlledCamera", new[] { typeof(Tank) });
                yield return AccessTools.Method(typeof(TankCamera), "GauntletCameraUpdate");
            }

            //static takes the Tank arg off the stack the same way the getter did just gotta use Call instead of Callvirt
            internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
            {
                int replaced = 0;
                foreach (CodeInstruction code in instructions)
                {
                    // evil il stuff
                    if ((code.opcode == OpCodes.Callvirt || code.opcode == OpCodes.Call) && Equals(code.operand, s_WorldComGetter))
                    {
                        code.opcode = OpCodes.Call;
                        code.operand = s_InterpolatedComHelper;
                        replaced++;
                    }
                    yield return code;
                }

                if (replaced == 0)
                {
                    Debug.LogWarning($"[{CameraFPSUnlockerMod.MOD_NAME}]: WorldCenterOfMass transpiler found no calls in {original.Name}.");
                }
            }
        }
    }
}