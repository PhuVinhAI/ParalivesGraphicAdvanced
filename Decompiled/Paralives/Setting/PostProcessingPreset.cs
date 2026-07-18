using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PostProcessingPreset
{
	public ulong GUID;

	[TranslatedText("Settings_AccessibilityOptions_PostProcessPreset_", "")]
	public string DisplayName;

	[Slider(0f, 1f)]
	[Round(2)]
	public float Weight;

	public int Priority;

	public ParaVolumeComponentType Components;

	[VisibilityBasedOnEnumField("Components", 1, false, false)]
	public ParaVignette Vignette;

	[VisibilityBasedOnEnumField("Components", 2, false, false)]
	public ParaColorAdjustments ColorAdjustments;

	[VisibilityBasedOnEnumField("Components", 4, false, false)]
	public ParaBloom Bloom;

	[VisibilityBasedOnEnumField("Components", 8, false, false)]
	public ParaChannelMixer ChannelMixer;

	[VisibilityBasedOnEnumField("Components", 16, false, false)]
	public ParaChromaticAberration ChromaticAberration;

	[VisibilityBasedOnEnumField("Components", 32, false, false)]
	public ParaColorCurves ColorCurves;

	[VisibilityBasedOnEnumField("Components", 8192, false, false)]
	public ParaColorLookup ColorLookup;

	[VisibilityBasedOnEnumField("Components", 64, false, false)]
	public ParaDepthOfField DepthOfField;

	[VisibilityBasedOnEnumField("Components", 128, false, false)]
	public ParaFilmGrain FilmGrain;

	[VisibilityBasedOnEnumField("Components", 256, false, false)]
	public ParaLensDistortion LensDistortion;

	[VisibilityBasedOnEnumField("Components", 32768, false, false)]
	public ParaLiftGammaGain LiftGammaGain;

	[VisibilityBasedOnEnumField("Components", 4096, false, false)]
	public ParaPaniniProjection PaniniProjection;

	[VisibilityBasedOnEnumField("Components", 16384, false, false)]
	public ParaShadowsMigtonesHighlights ShadowsMigtonesHighlights;

	[VisibilityBasedOnEnumField("Components", 512, false, false)]
	public ParaSplitToning SplitToning;

	[VisibilityBasedOnEnumField("Components", 1024, false, false)]
	public ParaTonemapping Tonemapping;

	[VisibilityBasedOnEnumField("Components", 2048, false, false)]
	public ParaWhiteBalance WhiteBalance;

	[VisibilityBasedOnEnumField("Components", 65536, false, false)]
	public ParaHorizonBasedAmbientOcclusion HorizonBasedAmbientOcclusion;

	[Header("Test the filter")]
	public Action ActionApplyPostProcessing;
}
