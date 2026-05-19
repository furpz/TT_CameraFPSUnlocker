using CameraFPSUnlocker;

namespace TT_CameraFPSUnlocker
{
    public class CameraFPSUnlockerMod : ModBase
    {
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