using System;
using System.Collections.Generic;
using BepInEx.Logging;
using ParalivesGraphicAdvanced.Configuration;
using ParalivesGraphicAdvanced.Utilities;
using UnityEngine;

namespace ParalivesGraphicAdvanced.Graphics
{
    public sealed class UrpAdapter
    {
        private readonly ManualLogSource _logger;
        private readonly List<object> _capturedAssets = new List<object>();
        private readonly ReflectionSnapshot _snapshot = new ReflectionSnapshot();

        public UrpAdapter(ManualLogSource logger)
        {
            _logger = logger;
        }

        public void CaptureCurrentAsset()
        {
            object asset = GetCurrentPipelineAsset();
            if (asset == null || ContainsReference(_capturedAssets, asset))
            {
                return;
            }

            Capture(asset, "renderScale", "m_RenderScale");
            Capture(asset, "msaaSampleCount", "m_MSAA");
            Capture(asset, "supportsHDR", "m_SupportsHDR");
            Capture(asset, "supportsCameraDepthTexture", "m_RequireDepthTexture");
            Capture(asset, "supportsCameraOpaqueTexture", "m_RequireOpaqueTexture");
            Capture(asset, "supportsMainLightShadows", "m_MainLightShadowsSupported");
            Capture(asset, "supportsAdditionalLightShadows", "m_AdditionalLightShadowsSupported");
            Capture(asset, "supportsSoftShadows", "m_SoftShadowsSupported");
            Capture(asset, "shadowDistance", "m_ShadowDistance");
            Capture(asset, "shadowCascadeCount", "m_ShadowCascadeCount");
            Capture(asset, "mainLightShadowmapResolution", "m_MainLightShadowmapResolution");
            Capture(asset, "additionalLightsShadowmapResolution", "m_AdditionalLightsShadowmapResolution");
            Capture(asset, "maxAdditionalLightsCount", "m_AdditionalLightsPerObjectLimit");
            _capturedAssets.Add(asset);
        }

        public void Apply(AdvancedGraphicsSettings settings)
        {
            if (!settings.OverrideUrpAsset)
            {
                return;
            }

            object asset = GetCurrentPipelineAsset();
            if (asset == null)
            {
                if (settings.VerboseLogging)
                {
                    _logger.LogWarning("No active render-pipeline asset was found; URP overrides were skipped.");
                }
                return;
            }

            CaptureCurrentAsset();
            Set(asset, settings.RenderScale, "renderScale", "m_RenderScale");
            Set(asset, (int)settings.AntiAliasing, "msaaSampleCount", "m_MSAA");
            Set(asset, settings.HighDynamicRange, "supportsHDR", "m_SupportsHDR");
            Set(asset, settings.CameraDepthTexture, "supportsCameraDepthTexture", "m_RequireDepthTexture");
            Set(asset, settings.CameraOpaqueTexture, "supportsCameraOpaqueTexture", "m_RequireOpaqueTexture");
            Set(asset, settings.MainLightShadows, "supportsMainLightShadows", "m_MainLightShadowsSupported");
            Set(asset, settings.AdditionalLightShadows, "supportsAdditionalLightShadows", "m_AdditionalLightShadowsSupported");
            Set(asset, settings.UrpSoftShadows, "supportsSoftShadows", "m_SoftShadowsSupported");
            Set(asset, settings.UrpShadowDistance, "shadowDistance", "m_ShadowDistance");
            Set(asset, (int)settings.UrpShadowCascades, "shadowCascadeCount", "m_ShadowCascadeCount");
            Set(asset, (int)settings.MainLightShadowMapSize, "mainLightShadowmapResolution", "m_MainLightShadowmapResolution");
            Set(asset, (int)settings.AdditionalLightsShadowMapSize, "additionalLightsShadowmapResolution", "m_AdditionalLightsShadowmapResolution");
            Set(asset, settings.MaximumAdditionalLights, "maxAdditionalLightsCount", "m_AdditionalLightsPerObjectLimit");
        }

        public void Restore()
        {
            _snapshot.Restore();
        }

        private object GetCurrentPipelineAsset()
        {
            object asset = ReflectionUtil.GetMemberValue(typeof(QualitySettings), "renderPipeline");
            if (asset != null)
            {
                return asset;
            }

            Type graphicsSettingsType = typeof(QualitySettings).Assembly.GetType("UnityEngine.Rendering.GraphicsSettings");
            if (graphicsSettingsType == null)
            {
                return null;
            }

            return ReflectionUtil.GetMemberValue(graphicsSettingsType, "currentRenderPipeline", "defaultRenderPipeline", "renderPipelineAsset");
        }

        private void Capture(object target, params string[] names)
        {
            _snapshot.Capture(target, names);
        }

        private void Set(object target, object value, params string[] names)
        {
            if (!ReflectionUtil.SetMemberValue(target, value, names) && Core.PgaServices.Settings.VerboseLogging)
            {
                _logger.LogWarning("URP member not available: " + target.GetType().FullName + "." + string.Join("/", names));
            }
        }

        private static bool ContainsReference(List<object> list, object value)
        {
            foreach (object item in list)
            {
                if (ReferenceEquals(item, value))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
