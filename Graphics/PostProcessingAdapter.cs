using System;
using System.Collections.Generic;
using BepInEx.Logging;
using ParalivesGraphicAdvanced.Configuration;
using ParalivesGraphicAdvanced.Utilities;

namespace ParalivesGraphicAdvanced.Graphics
{
    public sealed class PostProcessingAdapter
    {
        private const long BloomFlag = 4L;
        private const long ChromaticAberrationFlag = 16L;
        private const long DepthOfFieldFlag = 64L;
        private const long FilmGrainFlag = 128L;
        private const long AmbientOcclusionFlag = 65536L;

        private sealed class PresetState
        {
            public object Preset;
            public ReflectionSnapshot Snapshot = new ReflectionSnapshot();
        }

        private readonly ManualLogSource _logger;
        private readonly List<PresetState> _states = new List<PresetState>();

        public PostProcessingAdapter(ManualLogSource logger)
        {
            _logger = logger;
        }

        public void Apply(AdvancedGraphicsSettings settings)
        {
            object preset = GetSelectedPreset();
            if (preset == null)
            {
                if (settings.VerboseLogging)
                {
                    _logger.LogWarning("The selected Paralives post-processing preset could not be resolved.");
                }
                return;
            }

            PresetState state = GetOrCreateState(preset);
            ApplyEffect(state, preset, "Bloom", BloomFlag, settings.Bloom, "Intensity", settings.BloomIntensity);
            ApplyEffect(state, preset, "DepthOfField", DepthOfFieldFlag, settings.DepthOfField, null, null);
            ApplyEffect(state, preset, "FilmGrain", FilmGrainFlag, settings.FilmGrain, "Intensity", settings.FilmGrainIntensity);
            ApplyEffect(state, preset, "ChromaticAberration", ChromaticAberrationFlag, settings.ChromaticAberration, "Intensity", settings.ChromaticAberrationIntensity);
            ApplyEffect(state, preset, "HorizonBasedAmbientOcclusion", AmbientOcclusionFlag, settings.AmbientOcclusion, "Intensity", settings.AmbientOcclusionIntensity);

            try
            {
                Type managerType = ReflectionUtil.FindType("PostProcessingManager");
                object manager = managerType != null ? ReflectionUtil.GetMemberValue(managerType, "Instance") : null;
                ReflectionUtil.Invoke(manager, "Update");
            }
            catch
            {
                // The manager is not present in every scene.
            }
        }

        public void Restore()
        {
            for (int index = _states.Count - 1; index >= 0; index--)
            {
                _states[index].Snapshot.Restore();
            }
        }

        private void ApplyEffect(PresetState state, object preset, string dataFieldName, long flag,
            EffectOverride mode, string valueFieldName, object value)
        {
            if (mode == EffectOverride.KeepGameSetting)
            {
                return;
            }

            state.Snapshot.Capture(preset, "Components");
            state.Snapshot.Capture(preset, dataFieldName);

            object componentsObject = ReflectionUtil.GetMemberValue(preset, "Components");
            long components = componentsObject != null ? Convert.ToInt64(componentsObject) : 0L;

            if (mode == EffectOverride.ForceDisabled)
            {
                components &= ~flag;
                ReflectionUtil.SetMemberValue(preset, components, "Components");
                return;
            }

            components |= flag;
            ReflectionUtil.SetMemberValue(preset, components, "Components");
            object data = ReflectionUtil.EnsureObjectField(preset, dataFieldName);
            if (data != null && valueFieldName != null)
            {
                state.Snapshot.Capture(data, valueFieldName);
                ReflectionUtil.SetMemberValue(data, value, valueFieldName);
            }
        }

        private PresetState GetOrCreateState(object preset)
        {
            foreach (PresetState state in _states)
            {
                if (ReferenceEquals(state.Preset, preset))
                {
                    return state;
                }
            }

            PresetState created = new PresetState { Preset = preset };
            _states.Add(created);
            return created;
        }

        private static object GetSelectedPreset()
        {
            if (Settings.Instance == null)
            {
                return null;
            }

            object accessibility = Settings.GetByClassName("Setting.Accessibility");
            object presets = Settings.GetByClassName("Setting.PostProcessingPresets");
            if (accessibility == null || presets == null)
            {
                return null;
            }

            object guidObject = ReflectionUtil.GetMemberValue(accessibility, "DefaultPostProcessingPreset");
            if (guidObject == null)
            {
                return null;
            }

            return ReflectionUtil.Invoke(presets, "GetFilterByGUID", Convert.ToUInt64(guidObject));
        }
    }
}
