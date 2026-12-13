using System;
using HarmonyLib;
using TT_CameraFPSUnlocker;
using TT_CameraFPSUnlocker.Patches;
using UnityEngine;

namespace CameraFPSUnlocker
{
    public static class KickStart
    {
        private static Harmony s_Harmony;
        public static void Init()
        {
            ModSettings.Init();
            try
            {
                s_Harmony = new Harmony(CameraFPSUnlockerMod.MOD_ID);
                s_Harmony.PatchAll();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{CameraFPSUnlockerMod.MOD_NAME}]: Harmony.PatchAll threw an exception.\n{ex}");
            }
        }

        public static void DeInit()
        {
            CameraPatches.ResetInterpolation();
            s_Harmony?.UnpatchAll(CameraFPSUnlockerMod.MOD_ID);
            s_Harmony = null;
        }
    }
}
