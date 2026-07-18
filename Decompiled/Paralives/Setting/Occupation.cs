using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Occupation
{
	public ulong GUID;

	[TranslatedText("OccupationName_", "")]
	public string DisplayName;

	public SchoolJobTypes Type;

	[SettingItemReference(typeof(Occupations), "AllCompanies", true)]
	public ulong Company;

	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	public int MaxNumberOfExtraSlots = 3;

	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	public PossibleUnlockable[] Unlockables;

	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public UlongAndGuid[] AppropriateLifestages;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(Occupations), "AllLevels", true)]
	public ulong ProgressionLevel;

	[SettingItemReference(typeof(Occupations), "AllDomains", true)]
	public UlongAndGuid[] Domains;

	[SettingItemReference(typeof(Occupations), "AllScheduleTypes", true)]
	public ulong Schedule;

	[Minutes(false)]
	public float TravelDuration;

	[Header("Autonomy")]
	[SettingItemReference(typeof(Autonomy), "AutonomyTags", true)]
	public UlongAndGuid[] AutonomyTags;

	public bool OverridesCompanyRabbithole;

	[VisibilityBasedOnBoolField("OverridesCompanyRabbithole", true)]
	public bool IsRabbithole;

	[Header("Application information")]
	[Tooltip("Maximum number of jobs that can be found in the company's hiring offers.")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public int RarityWeight = 1;

	[Tooltip("Skills that give points to the applicant")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public UsefulSkill[] UsefulSkills;

	[Header("Homework and tasks")]
	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	public GenerateOccupationTask GenerateTaskType;

	[VisibilityBasedOnEnumField("GenerateTaskType", 1, false, false)]
	public ScheduleDaysOfWeek SpecificDays;

	[Header("Outfits")]
	[SettingItemReference(typeof(CharacterOutfits), "OutfitTypes", true)]
	public ulong OutfitType;

	[VisibilityBasedOnUndefinedUlongField("OutfitType", true)]
	[AssetInspector(AssetType.Outfit, ShowEditButton = true)]
	public ulong WorkOutfit;

	[Header("Debug")]
	public Action EnrollSelectedCharacterToOccupation;

	public Action SetWorkOutfitToSelectedCharacter;

	public bool ForcedToAppearEveryday;
}
