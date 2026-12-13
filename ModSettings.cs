using Nuterra.NativeOptions;

namespace TT_CameraFPSUnlocker
{
    public static class ModSettings
    {
        public static OptionToggle ModActive;
        public static OptionToggle InterpolateTech;
        public static OptionToggle FiringOffsetPatchActive;

        public static void Init()
        {
            ModActive = new OptionToggle("Enable Mod", CameraFPSUnlockerMod.MOD_NAME, true);

            string interpolationName = "<b>Smooth Tech Movement (Interpolation)</b>\n<size=12><color=#FF5555>WARNING:</color> <color=#c1c1c1>Makes the tech visually smooth, but causes projectiles to hit your own tech while driving unless the fix below is on.</color></size>\n";
            InterpolateTech = new OptionToggle(interpolationName, CameraFPSUnlockerMod.MOD_NAME, true);

            string firingOffsetName = "<b>Fix Projectile Self-Collision</b>\n<size=12><color=#ffdb00>UNWARNING<size=11>?</size>:</color> <color=#c1c1c1>Aligns projectile spawns to physics to fix the self-collision mentioned above.</color></size>";
            FiringOffsetPatchActive = new OptionToggle(firingOffsetName, CameraFPSUnlockerMod.MOD_NAME, true);
        }
    }
}
