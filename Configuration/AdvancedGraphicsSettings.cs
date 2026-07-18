using System;
using UnityEngine;

namespace ParalivesGraphicAdvanced.Configuration
{
    [InspectorComponentHeader(false)]
    public sealed class AdvancedGraphicsSettings
    {
        [Header("Paralives Graphic Advanced")]
        [global::Tooltip("Master switch for settings controlled by the mod. Turning this off restores the values captured when the mod initialized.")]
        public bool EnableAdvancedGraphics = true;

        [global::Tooltip("Applies a tested group of values. Editing an individual advanced field switches this back to Custom.")]
        public GraphicsPreset Preset = GraphicsPreset.Balanced;

        [global::Tooltip("Reapply advanced graphics settings after a scene is loaded.")]
        public bool ApplyAfterSceneLoad = true;

        [global::Tooltip("Restore captured game, Unity and URP values when the plugin is unloaded or disabled.")]
        public bool RestoreOnUnload = true;

        [global::Tooltip("Write detailed compatibility and reflection diagnostics to the BepInEx log.")]
        public bool VerboseLogging;

        [Header("Display override")]
        [global::Tooltip("Leave disabled to respect the original Full Screen toggle and resolution selection.")]
        public bool OverrideFullScreenMode;

        [VisibilityBasedOnBoolField("OverrideFullScreenMode", true)]
        public FullScreenMode FullScreenMode = FullScreenMode.FullScreenWindow;

        [global::Tooltip("Override the FPS profile selected in the original menu with a custom target. Zero means unlimited.")]
        public bool OverrideCustomFrameRate;

        [VisibilityBasedOnBoolField("OverrideCustomFrameRate", true)]
        [global::Tooltip("Application.targetFrameRate. Use 0 for unlimited; VSync may still impose the monitor refresh rate.")]
        public int CustomFrameRateCap = 60;

        [Header("Hidden game graphics")]
        [global::Tooltip("Use Paralives' internal terrain setting to enable shadows from grass and terrain 3D meshes.")]
        public bool Terrain3DMeshesCastShadows = true;

        [global::Tooltip("Override the four hidden numeric values inside the currently selected grass/terrain rendering quality profile.")]
        public bool OverrideSelectedGrassProfile;

        [VisibilityBasedOnBoolField("OverrideSelectedGrassProfile", true)]
        [Slider(-1f, 500f)]
        [Round(0)]
        [global::Tooltip("Maximum rendering distance for the low-detail terrain 3D mesh layer. -1 means infinite.")]
        public float GrassLowDetailDistance = 40f;

        [VisibilityBasedOnBoolField("OverrideSelectedGrassProfile", true)]
        [Slider(-1f, 500f)]
        [Round(0)]
        public float GrassMediumDetailDistance = 80f;

        [VisibilityBasedOnBoolField("OverrideSelectedGrassProfile", true)]
        [Slider(-1f, 1000f)]
        [Round(0)]
        public float GrassFarDetailDistance = 140f;

        [VisibilityBasedOnBoolField("OverrideSelectedGrassProfile", true)]
        [Slider(1f, 100f)]
        [Round(1)]
        [global::Tooltip("Culling grouping size. Lower values create rounder borders but cost more CPU.")]
        public float GrassCullingGroupingSize = 10f;

        [global::Tooltip("Use Paralives' internal gameplay setting to make ceilings cast shadows.")]
        public bool CeilingsCastShadows = true;

        [Slider(20f, 500f)]
        [Round(0)]
        [global::Tooltip("Maximum distance from the camera at which characters remain visible.")]
        public float MaximumCharacterRenderDistance = 100f;

        [global::Tooltip("Keep NPC visual objects loaded. This reduces pop-in but consumes more memory.")]
        public bool AlwaysKeepNpcVisualsLoaded;

        [global::Tooltip("Debug-compatible internal switch. Keep disabled during normal play or NPC visuals may never load.")]
        public bool NeverLoadNpcVisuals;

        [VisibilityBasedOnBoolField("AlwaysKeepNpcVisualsLoaded", false)]
        [Slider(10f, 300f)]
        [Round(0)]
        public float MaximumNpcUnloadDistance = 50f;

        [VisibilityBasedOnBoolField("AlwaysKeepNpcVisualsLoaded", false)]
        [Slider(0f, 10f)]
        [Round(2)]
        public float NpcLoadDelaySeconds = 0.5f;

        [Slider(0f, 60f)]
        [Round(1)]
        public float NpcUnloadDelaySeconds = 10f;

        [Slider(30f, 120f)]
        [Round(0)]
        [global::Tooltip("Free camera field of view. The game default is normally 60 degrees.")]
        public float CameraFieldOfView = 60f;

        [Header("Unity quality")]
        [Slider(0f, 1000f)]
        [Round(0)]
        public float ShadowDistance = 150f;

        public ShadowResolution ShadowResolution = ShadowResolution.VeryHigh;

        public ShadowCascadeMode ShadowCascades = ShadowCascadeMode.FourCascades;

        public AntiAliasingMode AntiAliasing = AntiAliasingMode.MSAA4x;

        public AnisotropicFiltering AnisotropicFiltering = AnisotropicFiltering.ForceEnable;

        public bool SoftParticles = true;

        public bool RealtimeReflectionProbes = true;

        [Slider(0.1f, 10f)]
        [Round(2)]
        [global::Tooltip("Global Unity LOD bias. Paralives' own Object Display Distance setting also changes this value.")]
        public float LodBias = 4f;

        [global::Tooltip("The highest LOD index Unity is allowed to use. Zero permits the most detailed LOD.")]
        public int MaximumLodLevel;

        [Slider(0f, 32f)]
        [Round(0)]
        public float PixelLightCount = 8f;

        [global::Tooltip("Maximum particle collision raycasts per frame.")]
        public int ParticleRaycastBudget = 4096;

        [Header("Texture streaming and upload")]
        public bool StreamingMipmapsActive = true;

        [Slider(128f, 8192f)]
        [Round(0)]
        [global::Tooltip("Texture streaming memory budget in MB. Applied only when supported by this Unity build.")]
        public float StreamingMipmapsMemoryBudgetMb = 1024f;

        [Slider(1f, 33f)]
        [Round(0)]
        [global::Tooltip("CPU time slice in milliseconds for asynchronous texture uploads.")]
        public float AsyncUploadTimeSliceMs = 4f;

        [Slider(2f, 256f)]
        [Round(0)]
        [global::Tooltip("Asynchronous texture upload buffer size in MB.")]
        public float AsyncUploadBufferSizeMb = 16f;

        [Header("Universal Render Pipeline")]
        [global::Tooltip("Enable best-effort modification of the currently active URP asset. Unsupported properties are skipped safely.")]
        public bool OverrideUrpAsset = true;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        [Slider(0.5f, 2f)]
        [Round(2)]
        public float RenderScale = 1f;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public bool HighDynamicRange = true;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public bool CameraDepthTexture = true;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public bool CameraOpaqueTexture = true;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public bool MainLightShadows = true;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public bool AdditionalLightShadows = true;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public bool UrpSoftShadows = true;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        [Slider(0f, 1000f)]
        [Round(0)]
        public float UrpShadowDistance = 150f;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public ShadowCascadeMode UrpShadowCascades = ShadowCascadeMode.FourCascades;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public ShadowMapSize MainLightShadowMapSize = ShadowMapSize.Size2048;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        public ShadowMapSize AdditionalLightsShadowMapSize = ShadowMapSize.Size1024;

        [VisibilityBasedOnBoolField("OverrideUrpAsset", true)]
        [global::Tooltip("Maximum number of additional lights evaluated per object by URP.")]
        public int MaximumAdditionalLights = 8;

        [Header("Post-processing overrides")]
        [global::Tooltip("Overrides are applied to the currently selected Paralives post-processing preset. KeepGameSetting leaves an effect untouched.")]
        public EffectOverride Bloom = EffectOverride.KeepGameSetting;

        [VisibilityBasedOnEnumField("Bloom", 1, false, false)]
        [Slider(0f, 20f)]
        [Round(2)]
        public float BloomIntensity = 1f;

        public EffectOverride DepthOfField = EffectOverride.KeepGameSetting;

        public EffectOverride FilmGrain = EffectOverride.KeepGameSetting;

        [VisibilityBasedOnEnumField("FilmGrain", 1, false, false)]
        [Slider(0f, 1f)]
        [Round(2)]
        public float FilmGrainIntensity = 0.25f;

        public EffectOverride ChromaticAberration = EffectOverride.KeepGameSetting;

        [VisibilityBasedOnEnumField("ChromaticAberration", 1, false, false)]
        [Slider(0f, 1f)]
        [Round(2)]
        public float ChromaticAberrationIntensity = 0.1f;

        public EffectOverride AmbientOcclusion = EffectOverride.KeepGameSetting;

        [VisibilityBasedOnEnumField("AmbientOcclusion", 1, false, false)]
        [Slider(0f, 5f)]
        [Round(2)]
        public float AmbientOcclusionIntensity = 1f;

        [Header("Actions")]
        [global::Tooltip("Apply all current advanced values immediately.")]
        public Action ApplyNow;

        [global::Tooltip("Reset only the mod-controlled advanced values to the Balanced defaults.")]
        public Action ResetAdvancedSettings;

        public static AdvancedGraphicsSettings CreateDefaults()
        {
            AdvancedGraphicsSettings settings = new AdvancedGraphicsSettings();
            settings.InitializeActions(null, null);
            return settings;
        }

        public void InitializeActions(Action applyNow, Action reset)
        {
            ApplyNow = applyNow;
            ResetAdvancedSettings = reset;
        }

        public void CopyValuesFrom(AdvancedGraphicsSettings source)
        {
            if (source == null)
            {
                return;
            }

            System.Reflection.FieldInfo[] fields = typeof(AdvancedGraphicsSettings).GetFields();
            foreach (System.Reflection.FieldInfo field in fields)
            {
                if (typeof(Delegate).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                field.SetValue(this, field.GetValue(source));
            }
        }
    }
}
