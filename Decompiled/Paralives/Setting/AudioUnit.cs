using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AudioUnit
{
	[AudioPlayStop]
	[InspectorColor("#6CBDBD")]
	public ulong GUID;

	public string DisplayName;

	[Header("Type")]
	public AudioUnitType Type;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[AssetInspector(AssetType.Audio)]
	public ulong AudioAsset;

	[VisibilityBasedOnEnumField("Type", new int[] { 1, 2, 3, 4 }, false, false)]
	public AudioUnit[] Container;

	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	public AudioVariableTypes SwitchCondition;

	[VisibilityBasedOnEnumField("SwitchCondition", new int[] { 200, 300, 301, 400 }, false, true)]
	public FloatAndGuid[] SwitchRanges;

	[VisibilityBasedOnEnumField("SwitchCondition", 200, false, false)]
	public EnumAndGuid<AudioSystemGameMode>[] SwitchConditionGameModes;

	[SettingItemReference(typeof(Audio), "AudioMaterials", true)]
	[VisibilityBasedOnEnumField("SwitchCondition", 300, false, false)]
	public UlongAndGuid[] SwitchConditionAudioMaterials;

	[SettingItemReference(typeof(Audio), "AudioEquipments", true)]
	[VisibilityBasedOnEnumField("SwitchCondition", 301, false, false)]
	public UlongAndGuid[] SwitchConditionAudioEquipments;

	[VisibilityBasedOnEnumField("SwitchCondition", 400, false, false)]
	public ContextRequirement[] ContextRequirement;

	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	public SwitchContainerTransition SwitchTransition;

	[VisibilityBasedOnEnumField("Type", 3, false, false)]
	[Tooltip("SimpleRandom: Pick a random unit each time, regardless of the units that were drawn before. \n\nDrawFromBag: Put all units in a bag and one is drawn everytime we need one. When the bag is empty, put all units back in the bag.")]
	public RandomContainerMode RandomMode;

	[VisibilityBasedOnEnumField("RandomMode", 1, false, false)]
	[Tooltip("The number of other audio units that must have played before playing a given audio unit again. Set to 0 if the same unit is allowed to play twice in a row.")]
	public int MinimumIntervalBeforeRepetition;

	[Header("Voice over")]
	[VisibilityBasedOnEnumField("Type", 5, false, false)]
	[Tooltip("The name of the animation as written in the name of the audio files")]
	public string AnimationName;

	[Header("Volume and pitch")]
	[Tooltip("Volume increment in decibels")]
	[Slider(-96f, 12f)]
	[Round(0)]
	public float Volume;

	[Tooltip("Pitch increment in semitones")]
	[Slider(-24f, 24f)]
	[Round(1)]
	public float Pitch;

	[Header("Effects")]
	public AudioEffects Effects;

	[VisibilityBasedOnEnumField("Effects", 2, false, false)]
	public AudioEffectRandomVolume RandomVolume;

	[VisibilityBasedOnEnumField("Effects", 1, false, false)]
	public AudioEffectRandomPitch RandomPitch;

	[VisibilityBasedOnEnumField("Effects", 8, false, false)]
	public AudioEffectRealTimeParameterControl[] RealTimeParameterControls;

	[VisibilityBasedOnEnumField("Effects", 32, false, false)]
	public AudioEffectLoop Loop;

	[VisibilityBasedOnEnumField("Effects", 64, false, false)]
	public AudioEffectRestriction PlayRestriction;

	[VisibilityBasedOnEnumField("Effects", 128, false, false)]
	public AudioEffectLowAndHighPassFilters LowAndHighPassFilters;

	[VisibilityBasedOnEnumField("Effects", 256, false, false)]
	public AudioEffectStartDelay StartDelay;

	[VisibilityBasedOnEnumField("Effects", 512, false, false)]
	public AudioEffectRandomStartTime RandomStartTime;

	[VisibilityBasedOnEnumField("Effects", 1024, false, false)]
	public AudioEffectCopyEffectsFromOtherAudioUnit CopyEffects;

	[VisibilityBasedOnEnumField("Effects", 2048, false, false)]
	public AudioEffectStopConditions StopConditions;

	[VisibilityBasedOnEnumField("Effects", 4096, false, false)]
	public CanPlayIfTooFar CanPlayIfTooFar;

	[VisibilityBasedOnEnumField("Effects", 4, false, false)]
	public AudioEffectDuckChannel[] ChannelsToDuck;
}
