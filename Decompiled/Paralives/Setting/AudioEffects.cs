using System;

namespace Setting;

[Flags]
public enum AudioEffects
{
	None = 0,
	RandomPitch = 1,
	RandomVolume = 2,
	DuckChannelWhenPlaying = 4,
	RealTimeParameterControls = 8,
	AutoPlayWhenGameStartsUp = 0x10,
	Loop = 0x20,
	PlayRestriction = 0x40,
	LowAndHighPassFilters = 0x80,
	StartDelay = 0x100,
	RandomStartTime = 0x200,
	CopyEffectsFromOtherAudioUnit = 0x400,
	StopConditions = 0x800,
	CanPlayIfTooFar = 0x1000
}
