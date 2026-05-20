using Nuterra.NativeOptions;

namespace TT_CameraFPSUnlocker
{
    public static class ModSettings
    {
        public static OptionRange VelocityLookAhead;
        public static OptionRange SpeedDistanceMultiplier;
        public static OptionToggle ModActive;
        public static OptionToggle InterpolateTech;
        public static OptionToggle FiringOffsetPatchActive;

        public static void Init()
        {
            VelocityLookAhead = new OptionRange("Velocity Look Ahead", CameraFPSUnlockerMod.MOD_NAME, 0.15f, 0f, 0.5f, 0.01f);

            SpeedDistanceMultiplier = new OptionRange("Speed Distance Multiplier", CameraFPSUnlockerMod.MOD_NAME, 0.25f, 0f, 0.5f, 0.01f);

            ModActive = new OptionToggle("Enable Mod", CameraFPSUnlockerMod.MOD_NAME, true);

            string interpolationName = "<b>Tech Interpolation</b>\n<size=12><color=#FF5555>WARNING:</color> <color=#c1c1c1>Makes the tech visually smooth, but causes projectiles to hit your own tech while driving.</color></size>\n";
            InterpolateTech = new OptionToggle(interpolationName, CameraFPSUnlockerMod.MOD_NAME, true);

            //there HAS to be an easier way to make this concisely
            string firingOffsetName = "<b>Interpolation Self-Collision Fix</b>\n<size=12><color=#ffdb00>UNWARNING<size=11>?</size>:</color> <color=#c1c1c1>Offsets projectile spawns to fix the projectile self-collision mentioned above, unsure if this breaks anything</color></size>";
            FiringOffsetPatchActive = new OptionToggle(firingOffsetName, CameraFPSUnlockerMod.MOD_NAME, true);
        }
    }
}
