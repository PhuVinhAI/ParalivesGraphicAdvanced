using BepInEx.Logging;
using ParalivesGraphicAdvanced.Configuration;
using ParalivesGraphicAdvanced.Graphics;

namespace ParalivesGraphicAdvanced.Core
{
    public static class PgaServices
    {
        public static AdvancedGraphicsSettings Settings { get; internal set; }
        public static ConfigStore Config { get; internal set; }
        public static GraphicsController Controller { get; internal set; }
        public static ManualLogSource Logger { get; internal set; }
        public static bool IsReady { get; internal set; }

        public static void Clear()
        {
            IsReady = false;
            Controller = null;
            Config = null;
            Settings = null;
            Logger = null;
        }
    }
}
