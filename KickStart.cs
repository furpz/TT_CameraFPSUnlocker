using System;
using System.Reflection;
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
            //ModSettings.Init();
            //test2
            try
            {
                s_Harmony = new Harmony("furpz.camerafpsunlocker");
                s_Harmony.PatchAll();
            }
            catch (Exception ex)
            {
                Debug.Log("Harmony.PatchAll threw" + ex.Message);
            }
        }

        public static void DeInit()
        {
            s_Harmony?.PatchAll();
        }
    }
}
