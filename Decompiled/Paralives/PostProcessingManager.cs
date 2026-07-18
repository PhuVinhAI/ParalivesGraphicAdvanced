using System.Collections.Generic;
using HorizonBasedAmbientOcclusion.Universal;
using Setting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessingManager : MonoBehaviour
{
	private Dictionary<ulong, (PostProcessingPreset, Volume)> _currentFilters = new Dictionary<ulong, (PostProcessingPreset, Volume)>();

	private (Volume, ParaVignette) _mainVignetteFilter;

	private (Volume, ParaDepthOfField) _mainDepthOfFieldFilter;

	private (Volume, ParaHorizonBasedAmbientOcclusion) _mainHorizonBasedAmbientOcclusionFilter;

	public static PostProcessingManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset);
		AddMainHorizonBasedAmbientOcclusionFilter(Settings.Get<PostProcessingPresets>().HorizonBasedAmbienOcclusionSettings);
	}

	private bool HasFlag(ParaVolumeComponentType components, ParaVolumeComponentType component)
	{
		return (components & component) == component;
	}

	private void Update()
	{
		PostProcessingPresets postProcessingPresets = Settings.Get<PostProcessingPresets>();
		if (_currentFilters != null)
		{
			foreach (KeyValuePair<ulong, (PostProcessingPreset, Volume)> currentFilter in _currentFilters)
			{
				Volume item = currentFilter.Value.Item2;
				PostProcessingPreset item2 = currentFilter.Value.Item1;
				item.weight = item2.Weight;
				item.priority = item2.Priority;
				bool shouldUpdateMainBloomWithDayNightRatio = Settings.Get<Accessibility>().DefaultPostProcessingPreset == currentFilter.Key && postProcessingPresets.MainPostProcessDefaultBloomIsTiedToHourOfDay;
				if (HasFlag(item2.Components, ParaVolumeComponentType.Vignette))
				{
					UpdateVignette(item, item2.Vignette);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.ColorAdjustments))
				{
					UpdateColorAdjustments(item, item2.ColorAdjustments);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.ChromaticAberration))
				{
					UpdateChromaticAberration(item, item2.ChromaticAberration);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.Bloom))
				{
					UpdateBloom(item, item2.Bloom, shouldUpdateMainBloomWithDayNightRatio);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.ChannelMixer))
				{
					UpdateChannelMixer(item, item2.ChannelMixer);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.DepthOfField))
				{
					UpdateDepthOfField(item, item2.DepthOfField);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.FilmGrain))
				{
					UpdateFilmGrain(item, item2.FilmGrain);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.LensDistortion))
				{
					UpdateLensDistortion(item, item2.LensDistortion);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.SplitToning))
				{
					UpdateSplitToning(item, item2.SplitToning);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.WhiteBalance))
				{
					UpdateWhiteBalance(item, item2.WhiteBalance);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.ColorCurves))
				{
					UpdateColorCurves(item, item2.ColorCurves);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.Tonemapping))
				{
					UpdateTonemapping(item, item2.Tonemapping);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.PaniniProjection))
				{
					UpdatePaniniProjection(item, item2.PaniniProjection);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.ColorLookup))
				{
					UpdateColorLookup(item, item2.ColorLookup);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.LiftGammaGain))
				{
					UpdateLiftGammaGain(item, item2.LiftGammaGain);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.ShadowsMidtonesHighlights))
				{
					UpdateShadowsMidlightHighlights(item, item2.ShadowsMigtonesHighlights);
				}
				if (HasFlag(item2.Components, ParaVolumeComponentType.HorizonBasedAmbientOcclusion))
				{
					UpdateHorizonBasedAmbientOcclusion(item, item2.HorizonBasedAmbientOcclusion);
				}
			}
		}
		if (_mainVignetteFilter.Item1 != null)
		{
			UpdateVignette(_mainVignetteFilter.Item1, _mainVignetteFilter.Item2);
		}
		if (_mainDepthOfFieldFilter.Item1 != null)
		{
			UpdateDepthOfField(_mainDepthOfFieldFilter.Item1, _mainDepthOfFieldFilter.Item2);
		}
		if (_mainHorizonBasedAmbientOcclusionFilter.Item1 != null)
		{
			UpdateHorizonBasedAmbientOcclusion(_mainHorizonBasedAmbientOcclusionFilter.Item1, _mainHorizonBasedAmbientOcclusionFilter.Item2);
		}
	}

	public bool HasFilter(ulong guid)
	{
		return _currentFilters.ContainsKey(guid);
	}

	public void AddFilter(ulong guid, bool isOnlyFilter = false)
	{
		if (!_currentFilters.ContainsKey(guid))
		{
			PostProcessingPreset filterByGUID = Settings.Get<PostProcessingPresets>().GetFilterByGUID(guid);
			if (filterByGUID != null)
			{
				Volume volume = base.gameObject.AddComponent<Volume>();
				if (!isOnlyFilter || volume.sharedProfile == null)
				{
					volume.sharedProfile = ScriptableObject.CreateInstance<VolumeProfile>();
				}
				_currentFilters.Add(guid, (filterByGUID, volume));
			}
		}
		List<ulong> list = new List<ulong>();
		if (isOnlyFilter)
		{
			foreach (KeyValuePair<ulong, (PostProcessingPreset, Volume)> currentFilter in _currentFilters)
			{
				if (currentFilter.Key != guid)
				{
					list.Add(currentFilter.Key);
				}
			}
		}
		foreach (ulong item in list)
		{
			RemoveFilter(item);
		}
		Update();
	}

	public void AddMainVignetteFilter(ParaVignette vignetteData)
	{
		if (_mainVignetteFilter.Item1 == null)
		{
			Volume volume = base.gameObject.AddComponent<Volume>();
			if (volume.sharedProfile == null)
			{
				volume.sharedProfile = ScriptableObject.CreateInstance<VolumeProfile>();
			}
			volume.priority = 1f;
			_mainVignetteFilter.Item1 = volume;
		}
		_mainVignetteFilter.Item2 = vignetteData;
	}

	public void RemoveMainVignetteFilter()
	{
		if (_mainVignetteFilter.Item1 != null)
		{
			Object.Destroy(_mainVignetteFilter.Item1);
		}
		_mainVignetteFilter.Item1 = null;
		_mainVignetteFilter.Item2 = null;
	}

	public void AddMainDepthOfFiledFilter(ParaDepthOfField depthOfFieldData)
	{
		if (_mainDepthOfFieldFilter.Item1 == null)
		{
			Volume volume = base.gameObject.AddComponent<Volume>();
			if (volume.sharedProfile == null)
			{
				volume.sharedProfile = ScriptableObject.CreateInstance<VolumeProfile>();
			}
			volume.priority = 1f;
			_mainDepthOfFieldFilter.Item1 = volume;
		}
		_mainDepthOfFieldFilter.Item2 = depthOfFieldData;
	}

	public void RemoveMainDepthOfFieldFilter()
	{
		if (_mainDepthOfFieldFilter.Item1 != null)
		{
			Object.Destroy(_mainDepthOfFieldFilter.Item1);
		}
		_mainDepthOfFieldFilter.Item1 = null;
		_mainDepthOfFieldFilter.Item2 = null;
	}

	public void AddMainHorizonBasedAmbientOcclusionFilter(ParaHorizonBasedAmbientOcclusion horizonBasedAmbientOcclusionData)
	{
		if (_mainVignetteFilter.Item1 == null)
		{
			Volume volume = base.gameObject.AddComponent<Volume>();
			if (volume.sharedProfile == null)
			{
				volume.sharedProfile = ScriptableObject.CreateInstance<VolumeProfile>();
			}
			volume.priority = 1f;
			_mainHorizonBasedAmbientOcclusionFilter.Item1 = volume;
		}
		_mainHorizonBasedAmbientOcclusionFilter.Item2 = horizonBasedAmbientOcclusionData;
	}

	public void RemoveFilter(ulong guid)
	{
		if (_currentFilters.ContainsKey(guid))
		{
			Object.Destroy(_currentFilters[guid].Item2);
			_currentFilters.Remove(guid);
		}
	}

	public void TogglePostProcessingPreset(ulong guid)
	{
		if (_currentFilters.ContainsKey(guid))
		{
			RemoveFilter(guid);
		}
		else
		{
			AddFilter(guid, isOnlyFilter: true);
		}
	}

	public void SetFilterWeight(ulong filterGUID, float weight)
	{
		if (_currentFilters.ContainsKey(filterGUID))
		{
			PostProcessingPreset item = _currentFilters[filterGUID].Item1;
			if (HasFlag(item.Components, ParaVolumeComponentType.ColorLookup))
			{
				item.ColorLookup.Contribution = weight;
			}
			else
			{
				_currentFilters[filterGUID].Item2.weight = weight;
			}
		}
	}

	private void UpdateColorLookup(Volume volume, ParaColorLookup data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<ColorLookup>(out var component))
			{
				component = volume.profile.Add<ColorLookup>();
			}
			component.contribution.Override(data.Contribution);
			component.texture.Override(AssetManager.Instance.GetTexture(data.LookupTexture));
		}
	}

	private void UpdatePaniniProjection(Volume volume, ParaPaniniProjection data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<PaniniProjection>(out var component))
			{
				component = volume.profile.Add<PaniniProjection>();
			}
			component.distance.Override(data.Distance);
			component.cropToFit.Override(data.CropToFit);
		}
	}

	private void UpdateChromaticAberration(Volume volume, ParaChromaticAberration data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<ChromaticAberration>(out var component))
			{
				component = volume.profile.Add<ChromaticAberration>();
			}
			component.intensity.Override(data.Intensity);
		}
	}

	private void UpdateColorCurves(Volume volume, ParaColorCurves data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<ColorCurves>(out var component))
			{
				component = volume.profile.Add<ColorCurves>();
			}
			if (data.Master.GetAnimationCurve() != null)
			{
				component.master.Override(new TextureCurve(data.Master.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
			if (data.Blue.GetAnimationCurve() != null)
			{
				component.blue.Override(new TextureCurve(data.Blue.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
			if (data.Red.GetAnimationCurve() != null)
			{
				component.red.Override(new TextureCurve(data.Red.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
			if (data.Green.GetAnimationCurve() != null)
			{
				component.green.Override(new TextureCurve(data.Green.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
			if (data.HueVsHue.GetAnimationCurve() != null)
			{
				component.hueVsHue.Override(new TextureCurve(data.HueVsHue.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
			if (data.HueVsSat.GetAnimationCurve() != null)
			{
				component.hueVsSat.Override(new TextureCurve(data.HueVsSat.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
			if (data.SatVsSat.GetAnimationCurve() != null)
			{
				component.satVsSat.Override(new TextureCurve(data.SatVsSat.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
			if (data.LumVsSat.GetAnimationCurve() != null)
			{
				component.lumVsSat.Override(new TextureCurve(data.LumVsSat.GetAnimationCurve(), 0f, loop: false, Vector2.one));
			}
		}
	}

	private void UpdateVignette(Volume volume, ParaVignette data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<Vignette>(out var component))
			{
				component = volume.profile.Add<Vignette>();
			}
			component.color.Override(data.Color);
			component.center.Override(data.Center);
			component.intensity.Override(data.Intensity);
			component.smoothness.Override(data.Smoothness);
			component.rounded.Override(data.Rounded);
		}
	}

	private void UpdateColorAdjustments(Volume volume, ParaColorAdjustments data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<ColorAdjustments>(out var component))
			{
				component = volume.profile.Add<ColorAdjustments>();
			}
			component.postExposure.Override(data.PostExposure);
			component.contrast.Override(data.Contrast);
			component.colorFilter.Override(data.ColorFilter);
			component.hueShift.Override(data.HueShift);
			component.saturation.Override(data.Saturation);
		}
	}

	private void UpdateShadowsMidlightHighlights(Volume volume, ParaShadowsMigtonesHighlights data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<ShadowsMidtonesHighlights>(out var component))
			{
				component = volume.profile.Add<ShadowsMidtonesHighlights>();
			}
			component.shadows.Override(data.Shadows);
			component.midtones.Override(data.Midtones);
			component.highlights.Override(data.Highlights);
			component.shadowsStart.Override(data.ShadowStart);
			component.shadowsEnd.Override(data.ShadowEnd);
			component.highlightsStart.Override(data.HighlightStart);
			component.highlightsEnd.Override(data.HighlightEnd);
		}
	}

	private void UpdateLiftGammaGain(Volume volume, ParaLiftGammaGain data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<LiftGammaGain>(out var component))
			{
				component = volume.profile.Add<LiftGammaGain>();
			}
			component.lift.Override(data.Lift);
			component.gamma.Override(data.Gamma);
			component.gain.Override(data.Gain);
		}
	}

	private void UpdateBloom(Volume volume, ParaBloom data, bool shouldUpdateMainBloomWithDayNightRatio)
	{
		if (data != null)
		{
			PostProcessingPresets postProcessingPresets = Settings.Get<PostProcessingPresets>();
			if (!volume.profile.TryGet<Bloom>(out var component))
			{
				component = volume.profile.Add<Bloom>();
			}
			component.threshold.Override(data.Threshold);
			float num = ((postProcessingPresets.BloomIntensityDay > postProcessingPresets.BloomIntensityNight) ? ParaTime.DayNightRatio : (1f - ParaTime.DayNightRatio));
			float num2 = Mathf.Min(postProcessingPresets.BloomIntensityDay, postProcessingPresets.BloomIntensityNight);
			float num3 = Mathf.Max(postProcessingPresets.BloomIntensityDay, postProcessingPresets.BloomIntensityNight);
			float num4 = num2 + num * (num3 - num2);
			component.intensity.Override(shouldUpdateMainBloomWithDayNightRatio ? num4 : data.Intensity);
			component.scatter.Override(data.Scatter);
			component.tint.Override(data.Tint);
			component.clamp.Override(data.Clamp);
			component.highQualityFiltering.Override(data.HighQualityFiltering);
			component.skipIterations.Override(data.SkipIterations);
			component.dirtTexture.Override(AssetManager.Instance.GetTexture(data.LensDirtTexture));
			component.dirtIntensity.Override(data.LensDirtIntensity);
		}
	}

	private void UpdateChannelMixer(Volume volume, ParaChannelMixer data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<ChannelMixer>(out var component))
			{
				component = volume.profile.Add<ChannelMixer>();
			}
			component.redOutBlueIn.Override(data.RedOutBlueIn);
			component.redOutGreenIn.Override(data.RedOutGreenIn);
			component.redOutRedIn.Override(data.RedOutRedIn);
			component.greenOutBlueIn.Override(data.GreenOutBlueIn);
			component.greenOutGreenIn.Override(data.GreenOutGreenIn);
			component.greenOutRedIn.Override(data.GreenOutRedIn);
			component.blueOutBlueIn.Override(data.BlueOutBlueIn);
			component.blueOutGreenIn.Override(data.BlueOutGreenIn);
			component.blueOutRedIn.Override(data.BlueOutRedIn);
		}
	}

	private void UpdateDepthOfField(Volume volume, ParaDepthOfField data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<DepthOfField>(out var component))
			{
				component = volume.profile.Add<DepthOfField>();
			}
			if (data.Mode == DepthOfFieldMode.Bokeh)
			{
				component.mode.Override(data.Mode);
				component.focusDistance.Override(data.FocusDistance);
				component.focalLength.Override(data.FocalLength);
				component.aperture.Override(data.Aperture);
				component.bladeCount.Override(data.BladeCount);
				component.bladeCurvature.Override(data.BladeCurvature);
				component.bladeRotation.Override(data.BladeRotation);
			}
			else if (data.Mode == DepthOfFieldMode.Gaussian)
			{
				component.gaussianStart.Override(data.Start);
				component.gaussianEnd.Override(data.End);
				component.gaussianMaxRadius.Override(data.MaxRadius);
				component.highQualitySampling.Override(data.HighQualitySampling);
			}
		}
	}

	private void UpdateFilmGrain(Volume volume, ParaFilmGrain data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<FilmGrain>(out var component))
			{
				component = volume.profile.Add<FilmGrain>();
			}
			component.type.Override(data.Type);
			component.intensity.Override(data.Intensity);
			component.response.Override(data.Response);
		}
	}

	private void UpdateLensDistortion(Volume volume, ParaLensDistortion data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<LensDistortion>(out var component))
			{
				component = volume.profile.Add<LensDistortion>();
			}
			component.intensity.Override(data.Intensity);
			component.xMultiplier.Override(data.XMultiplier);
			component.yMultiplier.Override(data.YMultiplier);
			component.center.Override(data.Center);
			component.scale.Override(data.Scale);
		}
	}

	private void UpdateSplitToning(Volume volume, ParaSplitToning data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<SplitToning>(out var component))
			{
				component = volume.profile.Add<SplitToning>();
			}
			component.shadows.Override(data.Shadows);
			component.highlights.Override(data.Highlights);
			component.balance.Override(data.Balance);
		}
	}

	private void UpdateWhiteBalance(Volume volume, ParaWhiteBalance data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<WhiteBalance>(out var component))
			{
				component = volume.profile.Add<WhiteBalance>();
			}
			component.temperature.Override(data.Temperature);
			component.tint.Override(data.Tint);
		}
	}

	private void UpdateHorizonBasedAmbientOcclusion(Volume volume, ParaHorizonBasedAmbientOcclusion data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<HBAO>(out var component))
			{
				component = volume.profile.Add<HBAO>();
			}
			component.radius.Override(data.Radius);
			component.bias.Override(data.Bias);
			component.intensity.Override(data.Intensity);
			component.baseColor.Override(data.BaseColor);
			component.quality.Override(data.Quality);
			component.debugMode.Override(data.DebugMode);
			component.mode.Override(data.Mode);
		}
	}

	private void UpdateTonemapping(Volume volume, ParaTonemapping data)
	{
		if (data != null)
		{
			if (!volume.profile.TryGet<Tonemapping>(out var component))
			{
				component = volume.profile.Add<Tonemapping>();
			}
			component.mode.Override(data.Mode);
		}
	}
}
