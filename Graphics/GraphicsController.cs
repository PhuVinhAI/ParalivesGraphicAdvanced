using System;
using BepInEx.Logging;
using ParalivesGraphicAdvanced.Configuration;
using ParalivesGraphicAdvanced.Integration;
using UnityEngine;

namespace ParalivesGraphicAdvanced.Graphics
{
    public sealed class GraphicsController : IDisposable
    {
        private readonly AdvancedGraphicsSettings _settings;
        private readonly ConfigStore _config;
        private readonly ManualLogSource _logger;
        private readonly UnityQualityAdapter _unityQuality;
        private readonly UrpAdapter _urp;
        private readonly GameSettingsAdapter _gameSettings;
        private readonly PostProcessingAdapter _postProcessing;

        private bool _captured;
        private bool _applying;

        public GraphicsController(AdvancedGraphicsSettings settings, ConfigStore config, ManualLogSource logger)
        {
            _settings = settings;
            _config = config;
            _logger = logger;
            _unityQuality = new UnityQualityAdapter(logger);
            _urp = new UrpAdapter(logger);
            _gameSettings = new GameSettingsAdapter(logger);
            _postProcessing = new PostProcessingAdapter(logger);
        }

        public void CaptureOriginalState()
        {
            if (_captured)
            {
                return;
            }

            _unityQuality.Capture();
            _gameSettings.Capture();
            _urp.CaptureCurrentAsset();
            _captured = true;
        }

        public void ApplyNow()
        {
            if (_applying)
            {
                return;
            }

            _applying = true;
            try
            {
                CaptureOriginalState();
                if (!_settings.EnableAdvancedGraphics)
                {
                    RestoreOriginalStateInternal();
                    return;
                }

                _gameSettings.Apply(_settings);
                _unityQuality.Apply(_settings);
                _urp.Apply(_settings);
                _postProcessing.Apply(_settings);
            }
            catch (Exception exception)
            {
                _logger.LogError("Failed to apply advanced graphics settings: " + exception);
            }
            finally
            {
                _applying = false;
            }
        }

        public void ApplyAfterNativeVideoChanged()
        {
            if (!_settings.EnableAdvancedGraphics || _applying)
            {
                return;
            }

            // Native Video.UpdateWhenDirty changes LOD and display state. Reapply only the layers that may be overwritten.
            _unityQuality.Apply(_settings);
            _urp.Apply(_settings);
        }

        public void ApplyAfterPostProcessingPresetChanged()
        {
            if (!_settings.EnableAdvancedGraphics || _applying)
            {
                return;
            }

            _postProcessing.Apply(_settings);
        }

        public void OnUiFieldChanged(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName))
            {
                return;
            }

            if (fieldName == "Preset")
            {
                ApplySelectedPreset();
                _config.SaveAll();
                ApplyNow();
                return;
            }

            if (fieldName == "EnableAdvancedGraphics")
            {
                _config.SaveField(fieldName);
                if (_settings.EnableAdvancedGraphics)
                {
                    ApplyNow();
                }
                else
                {
                    RestoreOriginalState();
                }
                return;
            }

            if (_settings.Preset != GraphicsPreset.Custom)
            {
                _settings.Preset = GraphicsPreset.Custom;
                _config.SaveAll();
            }
            else
            {
                _config.SaveField(fieldName);
            }

            ApplyNow();
        }

        public void ResetToBalancedDefaults()
        {
            AdvancedGraphicsSettings defaults = AdvancedGraphicsSettings.CreateDefaults();
            _settings.CopyValuesFrom(defaults);
            _settings.Preset = GraphicsPreset.Balanced;
            _settings.EnableAdvancedGraphics = true;
            _settings.InitializeActions(ApplyNow, ResetToBalancedDefaults);
            ApplyPresetValues(GraphicsPreset.Balanced);
            _config.SaveAll();
            ApplyNow();
        }

        public void RestoreOriginalState()
        {
            if (!_captured || _applying)
            {
                return;
            }

            _applying = true;
            try
            {
                RestoreOriginalStateInternal();
            }
            finally
            {
                _applying = false;
            }
        }

        private void RestoreOriginalStateInternal()
        {
            if (!_captured)
            {
                return;
            }

            try
            {
                _postProcessing.Restore();
                _urp.Restore();
                _unityQuality.Restore();
                _gameSettings.Restore();
            }
            catch (Exception exception)
            {
                _logger.LogWarning("Failed to restore one or more captured graphics values: " + exception.Message);
            }
        }

        private void ApplySelectedPreset()
        {
            if (_settings.Preset == GraphicsPreset.GameDefault)
            {
                _settings.EnableAdvancedGraphics = false;
                RestoreOriginalStateInternal();
                return;
            }

            if (_settings.Preset == GraphicsPreset.Custom)
            {
                return;
            }

            _settings.EnableAdvancedGraphics = true;
            ApplyPresetValues(_settings.Preset);
        }

        private void ApplyPresetValues(GraphicsPreset preset)
        {
            switch (preset)
            {
                case GraphicsPreset.Performance:
                    _settings.ShadowDistance = 60f;
                    _settings.ShadowResolution = ShadowResolution.Medium;
                    _settings.ShadowCascades = ShadowCascadeMode.TwoCascades;
                    _settings.AntiAliasing = AntiAliasingMode.Disabled;
                    _settings.AnisotropicFiltering = AnisotropicFiltering.Enable;
                    _settings.SoftParticles = false;
                    _settings.RealtimeReflectionProbes = false;
                    _settings.LodBias = 1.5f;
                    _settings.PixelLightCount = 2f;
                    _settings.RenderScale = 0.8f;
                    _settings.UrpShadowDistance = 60f;
                    _settings.UrpShadowCascades = ShadowCascadeMode.TwoCascades;
                    _settings.MainLightShadowMapSize = ShadowMapSize.Size1024;
                    _settings.AdditionalLightsShadowMapSize = ShadowMapSize.Size512;
                    _settings.MaximumAdditionalLights = 2;
                    _settings.AdditionalLightShadows = false;
                    _settings.UrpSoftShadows = false;
                    _settings.MaximumCharacterRenderDistance = 70f;
                    _settings.AlwaysKeepNpcVisualsLoaded = false;
                    _settings.MainLightShadows = true;
                    _settings.Terrain3DMeshesCastShadows = false;
                    _settings.StreamingMipmapsMemoryBudgetMb = 512f;
                    break;

                case GraphicsPreset.Balanced:
                    _settings.ShadowDistance = 100f;
                    _settings.ShadowResolution = ShadowResolution.High;
                    _settings.ShadowCascades = ShadowCascadeMode.TwoCascades;
                    _settings.AntiAliasing = AntiAliasingMode.MSAA2x;
                    _settings.AnisotropicFiltering = AnisotropicFiltering.Enable;
                    _settings.SoftParticles = true;
                    _settings.RealtimeReflectionProbes = true;
                    _settings.LodBias = 2f;
                    _settings.PixelLightCount = 4f;
                    _settings.RenderScale = 1f;
                    _settings.UrpShadowDistance = 100f;
                    _settings.UrpShadowCascades = ShadowCascadeMode.TwoCascades;
                    _settings.MainLightShadowMapSize = ShadowMapSize.Size2048;
                    _settings.AdditionalLightsShadowMapSize = ShadowMapSize.Size1024;
                    _settings.MaximumAdditionalLights = 4;
                    _settings.AdditionalLightShadows = true;
                    _settings.UrpSoftShadows = true;
                    _settings.MaximumCharacterRenderDistance = 100f;
                    _settings.AlwaysKeepNpcVisualsLoaded = false;
                    _settings.MainLightShadows = true;
                    _settings.Terrain3DMeshesCastShadows = true;
                    _settings.StreamingMipmapsMemoryBudgetMb = 1024f;
                    break;

                case GraphicsPreset.High:
                    _settings.ShadowDistance = 150f;
                    _settings.ShadowResolution = ShadowResolution.VeryHigh;
                    _settings.ShadowCascades = ShadowCascadeMode.FourCascades;
                    _settings.AntiAliasing = AntiAliasingMode.MSAA4x;
                    _settings.AnisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    _settings.SoftParticles = true;
                    _settings.RealtimeReflectionProbes = true;
                    _settings.LodBias = 4f;
                    _settings.PixelLightCount = 8f;
                    _settings.RenderScale = 1f;
                    _settings.UrpShadowDistance = 150f;
                    _settings.UrpShadowCascades = ShadowCascadeMode.FourCascades;
                    _settings.MainLightShadowMapSize = ShadowMapSize.Size2048;
                    _settings.AdditionalLightsShadowMapSize = ShadowMapSize.Size1024;
                    _settings.MaximumAdditionalLights = 8;
                    _settings.MainLightShadows = true;
                    _settings.AdditionalLightShadows = true;
                    _settings.UrpSoftShadows = true;
                    _settings.MaximumCharacterRenderDistance = 120f;
                    _settings.AlwaysKeepNpcVisualsLoaded = false;
                    _settings.Terrain3DMeshesCastShadows = true;
                    _settings.StreamingMipmapsMemoryBudgetMb = 1024f;
                    break;

                case GraphicsPreset.Ultra:
                    _settings.ShadowDistance = 250f;
                    _settings.ShadowResolution = ShadowResolution.VeryHigh;
                    _settings.ShadowCascades = ShadowCascadeMode.FourCascades;
                    _settings.AntiAliasing = AntiAliasingMode.MSAA8x;
                    _settings.AnisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    _settings.SoftParticles = true;
                    _settings.RealtimeReflectionProbes = true;
                    _settings.LodBias = 6f;
                    _settings.PixelLightCount = 12f;
                    _settings.RenderScale = 1.25f;
                    _settings.UrpShadowDistance = 250f;
                    _settings.UrpShadowCascades = ShadowCascadeMode.FourCascades;
                    _settings.MainLightShadowMapSize = ShadowMapSize.Size4096;
                    _settings.AdditionalLightsShadowMapSize = ShadowMapSize.Size2048;
                    _settings.MaximumAdditionalLights = 16;
                    _settings.MainLightShadows = true;
                    _settings.AdditionalLightShadows = true;
                    _settings.UrpSoftShadows = true;
                    _settings.MaximumCharacterRenderDistance = 180f;
                    _settings.AlwaysKeepNpcVisualsLoaded = false;
                    _settings.Terrain3DMeshesCastShadows = true;
                    _settings.StreamingMipmapsMemoryBudgetMb = 2048f;
                    break;

                case GraphicsPreset.Cinematic:
                    _settings.ShadowDistance = 400f;
                    _settings.ShadowResolution = ShadowResolution.VeryHigh;
                    _settings.ShadowCascades = ShadowCascadeMode.FourCascades;
                    _settings.AntiAliasing = AntiAliasingMode.MSAA8x;
                    _settings.AnisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    _settings.SoftParticles = true;
                    _settings.RealtimeReflectionProbes = true;
                    _settings.LodBias = 8f;
                    _settings.PixelLightCount = 16f;
                    _settings.RenderScale = 1.5f;
                    _settings.UrpShadowDistance = 400f;
                    _settings.UrpShadowCascades = ShadowCascadeMode.FourCascades;
                    _settings.MainLightShadowMapSize = ShadowMapSize.Size8192;
                    _settings.AdditionalLightsShadowMapSize = ShadowMapSize.Size4096;
                    _settings.MaximumAdditionalLights = 32;
                    _settings.MainLightShadows = true;
                    _settings.AdditionalLightShadows = true;
                    _settings.UrpSoftShadows = true;
                    _settings.MaximumCharacterRenderDistance = 300f;
                    _settings.AlwaysKeepNpcVisualsLoaded = true;
                    _settings.Terrain3DMeshesCastShadows = true;
                    _settings.StreamingMipmapsMemoryBudgetMb = 4096f;
                    break;
            }
        }

        public void Dispose()
        {
            // Adapters own only captured managed state and require no independent disposal.
        }
    }
}
