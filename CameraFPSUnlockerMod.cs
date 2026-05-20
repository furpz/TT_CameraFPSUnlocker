using CameraFPSUnlocker;

namespace TT_CameraFPSUnlocker
{
    public class CameraFPSUnlockerMod : ModBase
    {
        public const string MOD_ID = "furpz.camerafpsunlocker";
        public const string MOD_NAME = "Smooth Camera / Camera FPS Unlocker";

        public override void Init()
        {
            KickStart.Init();
        }

        public override void DeInit()
        {
            KickStart.DeInit();
        }
    }
}