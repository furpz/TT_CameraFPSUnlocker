using HarmonyLib;
using UnityEngine;

namespace TT_CameraFPSUnlocker.Patches
{
    internal static class FiringPatch
    {
        [HarmonyPatch(typeof(Projectile))]
        [HarmonyPatch("Fire")]
        internal static class FiringOffsetPatch
        {
            internal static void Prefix(Projectile __instance, Tank shooter)
            {
                if (!ModSettings.ModActive.Value || !ModSettings.FiringOffsetPatchActive.Value) return;
                if (__instance == null || shooter == null || shooter.trans == null || shooter.rbody == null) return;
                if (shooter.rbody.interpolation == RigidbodyInterpolation.None) return;

                Vector3 localSpawnPos = shooter.trans.InverseTransformPoint(__instance.transform.position);
                Vector3 fixedPos = shooter.rbody.position + shooter.rbody.rotation * localSpawnPos;

                __instance.transform.position = fixedPos;
                if (__instance.rbody != null)
                {
                    __instance.rbody.position = fixedPos;
                }
            }
        }
    }
}
