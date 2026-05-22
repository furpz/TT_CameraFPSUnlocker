using System;
using HarmonyLib;
using TT_CameraFPSUnlocker;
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
                Debug.Log("Harmony.PatchAll threw" + ex.Message);
            }
        }

        public static void DeInit()
        {
            s_Harmony?.UnpatchAll(CameraFPSUnlockerMod.MOD_ID);
        }
    }
}
