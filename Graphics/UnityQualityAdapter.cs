using BepInEx.Logging;
using ParalivesGraphicAdvanced.Configuration;
using ParalivesGraphicAdvanced.Utilities;
using UnityEngine;

namespace ParalivesGraphicAdvanced.Graphics
{
    public sealed class UnityQualityAdapter
    {
        private readonly ManualLogSource _logger;
        private readonly ReflectionSnapshot _snapshot = new ReflectionSnapshot();
        private bool _captured;
        private int _originalTargetFrameRate;
        private FullScreenMode _originalFullScreenMode;
        private bool _overrodeFrameRate;
        private bool _overrodeFullScreenMode;

        public UnityQualityAdapter(ManualLogSource logger)
        {
            _logger = logger;
        }

        public void Capture()
        {
            if (_captured)
            {
                return;
            }

            TypeTargetCapture("shadowDistance");
            TypeTargetCapture("shadowResolution");
            TypeTargetCapture("shadowCascades");
            TypeTargetCapture("antiAliasing");
            TypeTargetCapture("anisotropicFiltering");
            TypeTargetCapture("softParticles");
            TypeTargetCapture("realtimeReflectionProbes");
            TypeTargetCapture("lodBias");
            TypeTargetCapture("maximumLODLevel");
            TypeTargetCapture("pixelLightCount");
            TypeTargetCapture("particleRaycastBudget");
            TypeTargetCapture("streamingMipmapsActive");
            TypeTargetCapture("streamingMipmapsMemoryBudget");
            TypeTargetCapture("asyncUploadTimeSlice");
            TypeTargetCapture("asyncUploadBufferSize");
            TypeTargetCapture("asyncUploadPersistentBuffer");
            _originalTargetFrameRate = Application.targetFrameRate;
            _originalFullScreenMode = Screen.fullScreenMode;
            _captured = true;
        }

        public void Apply(AdvancedGraphicsSettings settings)
        {
            Set("shadowDistance", settings.ShadowDistance);
            Set("shadowResolution", settings.ShadowResolution);
            Set("shadowCascades", (int)settings.ShadowCascades);
            Set("antiAliasing", (int)settings.AntiAliasing);
            Set("anisotropicFiltering", settings.AnisotropicFiltering);
            Set("softParticles", settings.SoftParticles);
            Set("realtimeReflectionProbes", settings.RealtimeReflectionProbes);
            Set("lodBias", settings.LodBias);
            Set("maximumLODLevel", settings.MaximumLodLevel);
            Set("pixelLightCount", (int)settings.PixelLightCount);
            Set("particleRaycastBudget", settings.ParticleRaycastBudget);
            Set("streamingMipmapsActive", settings.StreamingMipmapsActive);
            Set("streamingMipmapsMemoryBudget", settings.StreamingMipmapsMemoryBudgetMb);
            Set("asyncUploadTimeSlice", (int)settings.AsyncUploadTimeSliceMs);
            Set("asyncUploadBufferSize", (int)settings.AsyncUploadBufferSizeMb);
            Set("asyncUploadPersistentBuffer", true);

            if (settings.OverrideFullScreenMode)
            {
                _overrodeFullScreenMode = true;
                Screen.fullScreenMode = settings.FullScreenMode;
            }

            if (settings.OverrideCustomFrameRate)
            {
                _overrodeFrameRate = true;
                Application.targetFrameRate = settings.CustomFrameRateCap;
            }
        }

        public void Restore()
        {
            _snapshot.Restore();
            if (_overrodeFrameRate)
            {
                Application.targetFrameRate = _originalTargetFrameRate;
            }
            if (_overrodeFullScreenMode)
            {
                Screen.fullScreenMode = _originalFullScreenMode;
            }
        }

        private void TypeTargetCapture(string propertyName)
        {
            _snapshot.Capture(typeof(QualitySettings), propertyName);
        }

        private void Set(string propertyName, object value)
        {
            if (!ReflectionUtil.SetMemberValue(typeof(QualitySettings), value, propertyName) &&
                Core.PgaServices.Settings != null && Core.PgaServices.Settings.VerboseLogging)
            {
                _logger.LogWarning("QualitySettings property is unavailable in this Unity version: " + propertyName);
            }
        }
    }
}
