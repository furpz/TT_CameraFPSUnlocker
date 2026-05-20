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
            internal static void Prefix(Projectile __instance, Tank shooter)
            {
                if (!ModSettings.ModActive.Value || shooter == null || !shooter.IsPlayer || !ModSettings.FiringOffsetPatchActive.Value) return;

                try
                {
                    __instance.transform.position += shooter.rbody.velocity * Time.fixedDeltaTime;
                }
                catch (Exception e)
                {
                    Debug.Log($"[{CameraFPSUnlockerMod.MOD_NAME}]: {e}");
                }
            }
        }
    }
}
