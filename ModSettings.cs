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
            InterpolateTech = new OptionToggle("Enable Tech Intepolation (WARNING: This makes the tech appear smooth, but may cause projectiles to collide with the tech itself while moving and shooting)", CameraFPSUnlockerMod.MOD_NAME, true);
            FiringOffsetPatchActive = new OptionToggle("Enable Projectile Firing Offset (Fixes the issue with interpolation above, but im not sure if this breaks anything)", CameraFPSUnlockerMod.MOD_NAME, true);
        }
    }
}
