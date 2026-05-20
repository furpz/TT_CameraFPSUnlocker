using System;
using HarmonyLib;
using UnityEngine;

namespace TT_CameraFPSUnlocker.Patches
{
    internal static class FiringPatch
    {
        //i was surprised this actually worked to fix the tech shooting itself with interpolation on
        //this seems super hacky tho
        [HarmonyPatch(typeof(Projectile))]
        [HarmonyPatch("Fire")]
        internal static class FiringOffsetPatch
        {
            private const float offsetMultiplier = 1.0f; //could make this a setting

            internal static void Prefix(Projectile __instance, Tank shooter)
            {
                if (!ModSettings.ModActive.Value || shooter == null || !shooter.IsPlayer || !ModSettings.FiringOffsetPatchActive.Value) return;

                try
                {
                    Vector3 projectileDirection = __instance.transform.forward;
                    float forwardComponent = Vector3.Dot(shooter.rbody.velocity, projectileDirection);

                    if (forwardComponent > 0)
                    {
                        __instance.transform.position += projectileDirection * forwardComponent * Time.fixedDeltaTime;
                    }
                }
                catch (Exception e)
                {
                    Debug.Log($"[{CameraFPSUnlockerMod.MOD_NAME}]: {e}");
                }
            }
        }
    }
}
