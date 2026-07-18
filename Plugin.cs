using BepInEx;
using BepInEx.Logging;
using ParalivesGraphicAdvanced.Core;

namespace ParalivesGraphicAdvanced
{
    [BepInPlugin(Guid, Name, Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.ankergames.paralives.graphicadvanced";
        public const string Name = "Paralives Graphic Advanced";
        public const string Version = "0.2.0";

        private ModRuntime _runtime;

        internal ManualLogSource Log => Logger;

        private void Awake()
        {
            _runtime = new ModRuntime(this);
            _runtime.Initialize();
        }

        private void OnDestroy()
        {
            if (_runtime != null)
            {
                _runtime.Dispose();
                _runtime = null;
            }
        }
    }
}
