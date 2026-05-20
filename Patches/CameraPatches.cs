using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace TT_CameraFPSUnlocker.Patches
{
    internal static class CameraPatches
    {
        //private const float LOOKAHEAD_DEFAULT = 0.15f;
        //private const float DISTMULT_DEFAULT = 0.25f;

        private static bool hasErrored = false;

        //erase camera logic from fixed update
        [HarmonyPatch(typeof(TankCamera))]
        [HarmonyPatch("FixedUpdate")]
        internal static class CameraFixedUpdatePatch 
        {
            internal static bool Prefix()
            {
                return !ModSettings.ModActive.Value;
            }
        }

        //move camera logic to update!
        [HarmonyPatch(typeof(TankCamera))]
        [HarmonyPatch("Update")]
        internal static class CameraUpdatePatch
        {
            private static MethodInfo gauntUpdateMethod;
            private static MethodInfo playerCamMethod;


            internal static void Prepare()
            {
                //i did this so it wouldnt have to do the reflection every frame, idk if thats how it works tho
                //im not sure if it even does anything but after some unthorough benchmarking i got a few more frames!
                gauntUpdateMethod = AccessTools.Method(typeof(TankCamera), "GauntletCameraUpdate"); 
                playerCamMethod = AccessTools.Method(typeof(TankCamera), "UpdatePlayerControlledCamera", new[] { typeof(Tank) });
            }

            internal static void Postfix(TankCamera __instance)
            {

                if (!ModSettings.ModActive.Value) //reset the interpolation back to none so it doesn't look choppy at 60hz
                {
                    Tank playerTank2 = Singleton.playerTank;

                    if (playerTank2 != null && playerTank2.rbody != null)
                        playerTank2.rbody.interpolation = RigidbodyInterpolation.None;

                    return;
                }

                try
                {
                    var traversedTankCam = Traverse.Create(__instance);
                    Tank passiveFollowTank = traversedTankCam.Field("m_PassiveFollowTank").GetValue<Tank>();

                    if (passiveFollowTank != null)
                    {
                        //traversedTankCam.Method("GauntletCameraUpdate").GetValue();
                        gauntUpdateMethod.Invoke(__instance, null);
                        return;
                    }

                    Tank playerTank2 = Singleton.playerTank;

                    if (playerTank2 != null)
                    {
                        if (playerTank2.rbody != null)
                        {
                            playerTank2.rbody.interpolation = ModSettings.InterpolateTech.Value ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
                        }

                        //i coudlnt be bothered to look into the math behind how these values are calculated so im just setting them directly each frame 
                        //because without changing it it makes the camera super sensitive to velocity

                        //traversedTankCam.Method("UpdatePlayerControlledCamera", playerTank2).GetValue();

                        traversedTankCam.Field("tankVelocityLookahead").SetValue(ModSettings.VelocityLookAhead.Value);
                        traversedTankCam.Field("tankSpeedDistanceMultiplier").SetValue(ModSettings.SpeedDistanceMultiplier.Value);

                        playerCamMethod.Invoke(__instance, new object[] { playerTank2 });
                    }
                }
                catch (Exception e)
                {
                    if (!hasErrored) //idk how to handle this, im doing this so it doesnt inflate the log with errors since it runs each frame
                    {
                        Debug.Log($"[{CameraFPSUnlockerMod.MOD_NAME}]: {e} failed to update camera?");
                        hasErrored = true;
                    }
                }
            }
        }

    }
}
