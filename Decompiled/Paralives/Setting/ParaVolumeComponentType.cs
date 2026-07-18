using System;

namespace Setting;

[Flags]
public enum ParaVolumeComponentType
{
	None = 0,
	Vignette = 1,
	ColorAdjustments = 2,
	Bloom = 4,
	ChannelMixer = 8,
	ChromaticAberration = 0x10,
	ColorCurves = 0x20,
	DepthOfField = 0x40,
	FilmGrain = 0x80,
	LensDistortion = 0x100,
	SplitToning = 0x200,
	Tonemapping = 0x400,
	WhiteBalance = 0x800,
	PaniniProjection = 0x1000,
	ColorLookup = 0x2000,
	ShadowsMidtonesHighlights = 0x4000,
	LiftGammaGain = 0x8000,
	HorizonBasedAmbientOcclusion = 0x10000
}
