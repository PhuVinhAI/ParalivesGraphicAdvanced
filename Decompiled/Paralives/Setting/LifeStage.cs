using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class LifeStage
{
	public ulong GUID;

	[TranslatedText("LifeStage_", "")]
	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[Tooltip("If checked, one character in the household must have one of the required lifestages, otherwise the player will not be able to exit character creation")]
	public bool RequiredToExitCharacterCreation;

	[Header("Personality")]
	public LevelUpTrait[] PersonalityUnlocks;

	[Tooltip("0 for no personality level")]
	public int MaximumPersonalityLevel;

	public bool HasWants = true;

	[Header("Character Visual")]
	[SettingItemReference(typeof(Species), "SpeciesItems", true)]
	public ulong CharacterSpecies;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelToUseAtThisStage;

	public FloatAndGuid[] GrowthSpurts;

	public bool NPCsAreNotLoaded;

	[Header("Durations")]
	public int StartAge;

	[Minutes(true)]
	public float StageDurationInMinutes;

	[Header("Together Cards")]
	[Tooltip("If checked, together cards or global outcomes that do not specify that they impact this lifestage will not impact characters with this lifestage")]
	public bool IgnoresTogetherCardOutcomes;

	[Tooltip("If checked, characters at this lifestage can only pick specific cards that specify they can be picked by this lifestage")]
	public bool CanOnlyUseCardsReferencingThisLifestage;

	[Header("Romance")]
	public bool IsRomanceAppropriate;

	[VisibilityBasedOnBoolField("IsRomanceAppropriate", true)]
	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public UlongAndGuid[] RomanticallyAppropriatePartnerLifeStages;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong CharacterCreatorAgeSlider;
}
