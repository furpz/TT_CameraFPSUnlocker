using Nuterra.NativeOptions;

namespace TT_CameraFPSUnlocker
{
    public static class ModSettings
    {
        public static OptionText VelocityLookAhead;
        public static OptionText SpeedDistanceMultiplier;

        //yea we gotta work on this LOL the optiontext is invisible so maybe slidermaxx
        public static void Init()
        {
            VelocityLookAhead = new OptionText("Velocity Look Ahead", "Camera FPS Unlocker", "0.15", 5, UnityEngine.UI.InputField.ContentType.DecimalNumber);
            SpeedDistanceMultiplier = new OptionText("Speed Distance Multiplier", "Camera FPS Unlocker", "0.25", 5, UnityEngine.UI.InputField.ContentType.DecimalNumber);
        }
    }
}
