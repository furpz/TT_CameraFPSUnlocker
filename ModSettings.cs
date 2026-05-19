using Nuterra.NativeOptions;

namespace TT_CameraFPSUnlocker
{
    public static class ModSettings
    {
        private const string MOD_NAME = "Camera FPS Unlocker";

        public static OptionRange VelocityLookAhead;
        public static OptionRange SpeedDistanceMultiplier;
        public static OptionToggle ModActive;

        //yea we gotta work on this LOL the optiontext is invisible so maybe slidermaxx
        public static void Init()
        {
            VelocityLookAhead = new OptionRange("Velocity Look Ahead", MOD_NAME, 0.15f, 0f, 0.5f, 0.01f);
            SpeedDistanceMultiplier = new OptionRange("Speed Distance Multiplier", MOD_NAME, 0.25f, 0f, 0.5f, 0.01f);
            ModActive = new OptionToggle("Enable Mod", MOD_NAME, true);
        }
    }
}
