using System;
using Setting;
using UnityEngine.Animations;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnContextRequirement]
public class ContextRequirement
{
	[AlwaysHidden]
	public ulong GUID;

	public ContextRequirementType Type;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		5000, 5001, 3070, 5002, 4001, 3071, 3073, 3074, 4002, 5050,
		3061, 4043, 3072, 3075, 5051
	}, false, false)]
	public ContextRequirement[] MultipleRequirements;

	[VisibilityBasedOnEnumField("Type", new int[] { 5040, 403, 5060, 1186, 5041, 234 }, false, false)]
	public ContextRequirement Requirement;

	[VisibilityBasedOnEnumField("Type", new int[] { 3071, 3073, 773, 4001, 781, 3075 }, false, false)]
	public bool IgnoringSelf;

	[VisibilityBasedOnEnumField("Type", new int[] { 3040 }, false, false)]
	public bool OneSideOfPairMustBeInHousehold;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		70, 72, 71, 75, 73, 78, 770, 773, 774, 775,
		776, 4044, 777, 450, 4070, 778, 74, 781
	}, false, false)]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong RecentAction;

	[VisibilityBasedOnEnumField("Type", new int[] { 772, 784, 783 }, false, false)]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public UlongAndGuid[] RecentActions;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		40, 41, 42, 43, 44, 45, 3040, 3041, 3050, 3051,
		47, 3052, 49, 46, 802, 3053, 64, 3055, 67, 108,
		234, 3056
	}, false, false)]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong RelationshipLabel;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		40, 41, 42, 43, 44, 45, 3040, 3041, 3050, 3051,
		47, 3052, 46, 802, 64, 67
	}, false, false)]
	public bool RelationshipLabelUseEquivalences;

	[VisibilityBasedOnEnumField("Type", new int[] { 67 }, false, false)]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong WithRelationshipLabel;

	[VisibilityBasedOnEnumField("Type", new int[] { 3052 }, false, false)]
	public bool OtherCharacterMustBeInHousehold;

	[VisibilityBasedOnEnumField("Type", new int[] { 3052 }, false, false)]
	public bool OtherCharacterMustNotBeInHousehold;

	[VisibilityBasedOnEnumField("Type", new int[] { 3030 }, false, false)]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public UlongAndGuid[] MustHaveAtLeastOneOfTheseLabels;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		30, 31, 32, 3020, 3021, 35, 3022, 37, 39, 271,
		279, 281, 800, 771, 801, 802, 463, 804
	}, false, false)]
	[SettingItemReference(typeof(Skills), "AllSkills", true)]
	public ulong Skill;

	[VisibilityBasedOnEnumField("Type", new int[] { 463, 464, 465 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinTypes", true)]
	public ulong ItemSkinType;

	[VisibilityBasedOnEnumField("Type", new int[] { 463 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinSkillRequirementProperty;

	[VisibilityBasedOnEnumField("Type", new int[] { 290, 3023 }, false, false)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong InteractionSkin;

	[VisibilityBasedOnEnumField("Type", new int[] { 35, 39 }, false, false)]
	public bool IgnoreKnowledgeSkills;

	[VisibilityBasedOnEnumField("Type", new int[] { 35 }, false, false)]
	public bool WithLevelRequirement;

	[VisibilityBasedOnBoolField("WithLevelRequirement", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 35 }, false, false)]
	public ComparaisonOperator SkillLevelingRequirementRule;

	[VisibilityBasedOnBoolField("WithLevelRequirement", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 35 }, false, false)]
	public float SkillLevelingRequirementValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 20, 21, 22, 23 }, false, false)]
	[SettingItemReference(typeof(Wants), "AllWants", true)]
	public ulong Want;

	[VisibilityBasedOnEnumField("Type", new int[] { 240, 5050, 5051 }, false, false)]
	[SettingItemReference(typeof(Auras), "AllAuras", true)]
	public ulong Aura;

	[VisibilityBasedOnEnumField("Type", new int[] { 50, 52, 55, 273, 860, 63 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllOccupations", true)]
	public ulong Occupation;

	[VisibilityBasedOnEnumField("Type", new int[] { 56, 259 }, false, false)]
	public SchoolJobTypes OccupationType;

	[VisibilityBasedOnEnumField("Type", new int[] { 57, 58, 265 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllUnlockables", true)]
	public ulong OccupationUnlockable;

	[Tooltip("Check if unlockable is from the occupation that the character is currently at (within the work hours)")]
	[VisibilityBasedOnEnumField("Type", new int[] { 57, 65 }, false, false)]
	public bool IsUnlockableFromPresentOccupation;

	[VisibilityBasedOnEnumField("Type", new int[] { 57, 68, 275 }, false, false)]
	public OccupationFrom OccupationFrom = OccupationFrom.ContextDataOccupationIndex;

	[VisibilityBasedOnEnumField("Type", new int[] { 57, 263 }, false, false)]
	public int MinLevel;

	[VisibilityBasedOnEnumField("Type", 260, false, false)]
	[SettingItemReference(typeof(Occupations), "AllCompanyTags", true)]
	public ulong CompanyTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 274, 290 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllCompanies", true)]
	public ulong Company;

	[VisibilityBasedOnEnumField("Type", new int[] { 261, 277, 65, 860, 63 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllDomains", true)]
	public ulong Domain;

	[VisibilityBasedOnEnumField("Type", new int[] { 120, 121, 290, 292, 187 }, false, false)]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong Interaction;

	[VisibilityBasedOnEnumField("Type", new int[] { 782 }, false, false)]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public UlongAndGuid[] MultipleInteractions;

	[VisibilityBasedOnEnumField("Type", new int[] { 291 }, false, false)]
	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong InteractionGroup;

	[VisibilityBasedOnEnumField("Type", new int[] { 79 }, false, false)]
	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong InteractionGroupToIgnore;

	[VisibilityBasedOnEnumField("Type", new int[] { 2000, 2006, 2007, 2011, 2012 }, false, false)]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemState;

	[VisibilityBasedOnEnumField("Type", new int[] { 190, 195, 196, 198 }, false, false)]
	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong PersonalityTrait;

	[VisibilityBasedOnEnumField("Type", new int[] { 198 }, false, false)]
	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong OtherPersonalityTrait;

	[VisibilityBasedOnEnumField("Type", new int[] { 197 }, false, false)]
	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong PersonalityTraitCategory;

	[VisibilityBasedOnEnumField("Type", new int[] { 181, 774, 186, 2091, 292, 784, 290, 1200 }, false, false)]
	[SettingItemReference(typeof(LotTypes), "AllLotTypes", true)]
	public ulong LotType;

	[VisibilityBasedOnEnumField("Type", new int[] { 290 }, false, false)]
	public bool IsLotTypeForbidden;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		202, 16, 13, 11, 14, 12, 15, 10, 122, 17,
		203, 18, 204, 206
	}, false, false)]
	[SettingItemReference(typeof(Needs), "AllNeeds", true)]
	public ulong Need;

	[VisibilityBasedOnEnumField("Type", new int[] { 5010, 5030, 5011 }, false, false)]
	public PickSeedType RandomSeedType;

	[VisibilityBasedOnEnumField("Type", new int[] { 36 }, false, false)]
	public int ValueFrom;

	[VisibilityBasedOnEnumField("Type", new int[] { 270 }, false, false)]
	public int NumberOfSkillsToHaveLeveled;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		80, 81, 82, 83, 88, 87, 89, 4050, 4051, 4054,
		280, 4055, 4056
	}, false, false)]
	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public ulong Emotion;

	[VisibilityBasedOnEnumField("Type", new int[] { 280, 284, 285 }, false, false)]
	[Tooltip("If false: negative emotion")]
	public bool PositiveEmotion = true;

	[VisibilityBasedOnEnumField("Type", new int[] { 88, 207 }, false, false)]
	[SettingItemReference(typeof(BrainLogic), "BrainTriggersAndLogics", true)]
	public ulong BrainLogicGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 84, 85, 82, 86 }, false, false)]
	public EmotionsInControl EmotionsInControl;

	[VisibilityBasedOnEnumField("Type", new int[] { 83 }, false, false)]
	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public UlongAndGuid[] StatusEffectsToIgnore;

	[VisibilityBasedOnEnumField("Type", new int[] { 250 }, false, false)]
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong BodySlider;

	[VisibilityBasedOnEnumField("Type", new int[] { 4031, 4030, 4032, 4033, 4052, 4034, 4035, 4036 }, false, false)]
	[SettingItemReference(typeof(Together), "AllTogetherCards", true)]
	public ulong TogetherCard;

	[VisibilityBasedOnEnumField("Type", new int[] { 4034, 4044, 4045, 4036 }, false, false)]
	[SettingItemReference(typeof(Together), "AllCategories", true)]
	public ulong TogetherCardCategory;

	[VisibilityBasedOnEnumField("Type", new int[] { 67 }, false, false)]
	[Tooltip("Value of requirement will only be compared with relationship label level if this is checked on")]
	public bool CheckLevelValue;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		30, 41, 52, 90, 110, 1020, 1030, 1031, 42, 71,
		72, 290, 291, 73, 74, 75, 44, 32, 33, 1021,
		2000, 2012, 1001, 1002, 3060, 3020, 48, 3000, 195, 14,
		202, 5010, 210, 79, 1130, 183, 184, 240, 1054, 80,
		250, 203, 37, 82, 85, 1082, 100, 770, 215, 265,
		268, 269, 270, 1056, 6010, 4020, 2006, 3071, 275, 276,
		278, 206, 4053, 281, 4051, 4054, 89, 800, 771, 772,
		1057, 24, 774, 216, 2007, 775, 776, 801, 263, 777,
		450, 4070, 778, 779, 1058, 1059, 185, 3053, 780, 462,
		186, 3062, 292, 285, 781, 287, 3075, 123, 1183, 1187,
		1188, 4055, 1189, 1090, 217, 4013, 64, 4036, 783, 860,
		63, 784, 2041, 2042, 68, 1084, 1085, 2043, 790, 67,
		1064, 231, 808, 187, 1006, 141, 142, 234, 226, 474,
		3063, 2160, 26
	}, false, false)]
	public ComparaisonOperator Rule;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		30, 41, 52, 90, 110, 1020, 1030, 1031, 42, 71,
		72, 290, 291, 73, 74, 75, 44, 32, 33, 1021,
		2000, 2012, 1001, 1002, 3060, 3020, 3000, 195, 1005, 14,
		2041, 2042, 202, 5010, 210, 79, 184, 240, 36, 80,
		250, 203, 5020, 37, 38, 82, 85, 1082, 770, 215,
		265, 269, 270, 1056, 4020, 87, 2006, 3071, 275, 278,
		206, 281, 4051, 4054, 89, 800, 771, 772, 1057, 24,
		774, 216, 2007, 3061, 775, 776, 801, 263, 777, 450,
		4070, 778, 779, 1058, 1059, 3053, 780, 462, 186, 3062,
		292, 285, 781, 287, 3075, 123, 1183, 1188, 4055, 1189,
		217, 4053, 782, 4013, 64, 4036, 783, 860, 63, 784,
		68, 69, 1084, 1085, 2043, 790, 67, 1064, 231, 108,
		808, 2092, 2093, 187, 1006, 141, 142, 234, 226, 474,
		3063, 2140, 2160, 26
	}, false, false)]
	public float Value;

	[VisibilityBasedOnEnumField("Type", new int[] { 2007, 1064 }, false, false)]
	public ComparaisonOperator NumberOfItemsRule = ComparaisonOperator.GreaterOrEqualThan;

	[VisibilityBasedOnEnumField("Type", new int[] { 2007, 1064 }, false, false)]
	public float NumberOfItemsValue = 1f;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		48, 79, 502, 1130, 268, 6010, 183, 281, 800, 772,
		803, 185, 3062, 1187, 782
	}, false, false)]
	[Minutes(true)]
	public float MinutesValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 1000 }, false, false)]
	[Minutes(false)]
	[Tooltip("Inclusive")]
	public float TimeOfDayMinimum;

	[VisibilityBasedOnEnumField("Type", new int[] { 1000 }, false, false)]
	[Minutes(false)]
	[Tooltip("Exclusive")]
	public float TimeOfDayMaximum;

	[VisibilityBasedOnEnumField("Type", new int[] { 790 }, false, false)]
	public MemoryLogType MemoryType;

	[VisibilityBasedOnEnumField("Type", new int[] { 6000 }, false, false)]
	[Minutes(false)]
	public float Interval;

	[VisibilityBasedOnEnumField("Type", new int[] { 182, 184, 240 }, false, false)]
	public bool CheckInside;

	[VisibilityBasedOnEnumField("Type", new int[] { 71, 770, 291, 72 }, false, false)]
	public bool TargettingSpecificItemTag;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		1050, 1051, 2060, 1056, 1057, 1058, 1059, 1062, 780, 2061,
		290
	}, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong CatalogueItem;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		1052, 1053, 1055, 71, 770, 2005, 2006, 291, 1057, 72,
		779, 1058, 1059, 1062, 1085, 290, 2062
	}, false, false)]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong CatalogueItemTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 71, 70, 78, 1057, 72, 1062 }, false, false)]
	public bool TargettingSpecificItemSkin;

	[VisibilityBasedOnBoolField("TargettingSpecificItemSkin", true)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong ItemSkin;

	[VisibilityBasedOnEnumField("Type", new int[] { 450 }, false, false)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public UlongAndGuid[] ItemSkins;

	[VisibilityBasedOnEnumField("Type", new int[] { 71, 1057, 72, 450 }, false, false)]
	public bool TargettingSpecificItemSkinProperty;

	[VisibilityBasedOnBoolField("TargettingSpecificItemSkinProperty", true)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinPropertyTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 1054 }, false, false)]
	public int Price;

	[VisibilityBasedOnEnumField("Type", new int[] { 150, 151 }, false, false)]
	[SettingItemReference(typeof(Equipment), "EquipmentItems", true)]
	public ulong Equipment;

	[VisibilityBasedOnEnumField("Type", new int[] { 152 }, false, false)]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong EquipmentTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 1090, 1091 }, false, false)]
	[SettingItemReference(typeof(Newspapers), "AllArticles", true)]
	public ulong NewspaperArticle;

	[VisibilityBasedOnEnumField("Type", new int[] { 1090 }, false, false)]
	[Tooltip("If -1, will check if newspaper article was ever published")]
	public int NumberOfIssuesSinceLastPublished;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		72, 71, 75, 290, 74, 73, 33, 1021, 55, 44,
		45, 32, 33, 3020, 3021, 70, 203, 204, 1052, 4032,
		269, 276, 4053, 4034, 773, 22, 23, 1150, 270, 225,
		1083, 102, 4036, 860, 105, 224, 63, 103, 108, 1151,
		808, 483
	}, false, false)]
	[VisibilityBasedOnRootClass(new Type[]
	{
		typeof(Interactions),
		typeof(Together),
		typeof(BrainLogic),
		typeof(Autonomy),
		typeof(Wants),
		typeof(Occupations),
		typeof(StoryCards),
		typeof(Newspapers),
		typeof(Audio)
	})]
	[Minutes(true)]
	public float TimePeriodSinceInMinutes;

	[VisibilityBasedOnEnumField("Type", new int[] { 51, 50, 52, 261, 274, 860, 289 }, false, false)]
	public bool OnlyCheckActiveOccupations = true;

	[VisibilityBasedOnEnumField("Type", new int[] { 51, 289 }, false, false)]
	public ContextRequirement[] WithOccupationRequirements;

	[VisibilityBasedOnEnumField("Type", new int[] { 1110, 3090, 3091 }, false, false)]
	public KnownInformationOnCharacter KnownInformation;

	[VisibilityBasedOnEnumField("Type", 1092, false, false)]
	[SettingItemReference(typeof(Mailbox), "Letters", true)]
	public ulong Letter;

	[VisibilityBasedOnEnumField("Type", 3080, false, false)]
	public SocialGroupActivity.CharacterState SocialActivityCharacterState;

	[VisibilityBasedOnEnumField("Type", 3100, false, false)]
	public SocialGroup.SocialGroupCluster.CharacterStatus SocialClusterCharacterStatus;

	[VisibilityBasedOnEnumField("Type", 3101, false, false)]
	public SocialGroup.ClusterStatus SocialClusterStatus;

	[VisibilityBasedOnEnumField("Type", 170, false, false)]
	[SettingItemReference(typeof(Secrets), "AllSecrets", true)]
	public ulong Secret;

	[VisibilityBasedOnEnumField("Type", new int[] { 200, 201, 207 }, false, false)]
	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ulong StatusEffect;

	[VisibilityBasedOnEnumField("Type", 122, false, false)]
	public OutcomeType OutcomeType;

	[VisibilityBasedOnEnumField("Type", new int[] { 2000, 420, 2011 }, false, false)]
	public ItemTargetType ItemTarget;

	[VisibilityBasedOnEnumField("Type", new int[] { 480, 481, 482, 483 }, false, false)]
	[SettingItemReference(typeof(Goals), "AllGoals", true)]
	public ulong Goal;

	[VisibilityBasedOnEnumField("Type", new int[] { 481 }, false, false)]
	public bool CheckForAnyCharacterInHousehold;

	[VisibilityBasedOnEnumField("Type", new int[] { 5002 }, false, true)]
	[VisibilityBasedOnRootClass(new Type[]
	{
		typeof(StoryCards),
		typeof(Bills),
		typeof(Mailbox),
		typeof(SuccessRates),
		typeof(ItemStates),
		typeof(Occupations),
		typeof(StatusEffects)
	})]
	public float Score;

	[Tooltip("Because certain evaluators used for scoring cannot use a fixed maximum, use this field to indicate the max value")]
	[VisibilityBasedOnEnumField("Type", new int[] { 34 }, false, false)]
	public float MaximumScoreValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 220, 221 }, false, false)]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirement;

	[VisibilityBasedOnEnumField("Type", new int[] { 230 }, false, false)]
	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong ModelType;

	[VisibilityBasedOnEnumField("Type", new int[] { 60, 61, 2092, 2093, 2150 }, false, false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong LocatorTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 100 }, false, false)]
	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong LifeStage;

	[VisibilityBasedOnEnumField("Type", new int[] { 212 }, false, false)]
	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public ulong EmotionToIgnore;

	[VisibilityBasedOnEnumField("Type", new int[] { 272 }, false, false)]
	public ScheduleDaysOfWeek Days;

	[VisibilityBasedOnEnumField("Type", 5030, false, false)]
	public float SuccessRateBaseLevel = 100f;

	[VisibilityBasedOnEnumField("Type", 5030, false, false)]
	[SettingItemReference(typeof(SuccessRates), "AllSuccessRateModifierGroups", true)]
	public UlongAndGuid[] SuccessRateModifiers;

	[VisibilityBasedOnEnumField("Type", new int[] { 4060 }, false, false)]
	public CharacterConversationRole CharacterConversationRole;

	[VisibilityBasedOnEnumField("Type", new int[] { 4061 }, false, false)]
	[SettingItemReference(typeof(Together), "ConversationTags", true)]
	public ulong ConversationTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 1140 }, false, false)]
	public bool CheckOnlyIdleCharacters;

	[VisibilityBasedOnEnumField("Type", new int[] { 772 }, false, false)]
	public bool MustBeDifferentActions;

	[VisibilityBasedOnEnumField("Type", new int[] { 3070, 3071, 3072, 3073, 3074, 4001, 4002, 3075 }, false, false)]
	public ConditionEvaluation MultipleRequirementConditionType;

	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public bool RandomValueMinIsDynamic;

	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public bool RandomValueMaxIsDynamic;

	[VisibilityBasedOnBoolField("RandomValueMinIsDynamic", false)]
	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public float RandomValueMin;

	[VisibilityBasedOnBoolField("RandomValueMaxIsDynamic", false)]
	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public float RandomValueMax;

	[VisibilityBasedOnBoolField("RandomValueMinIsDynamic", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public ContextRequirement RandomValueMinDynamicRequirement;

	[VisibilityBasedOnBoolField("RandomValueMaxIsDynamic", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public ContextRequirement RandomValueMaxDynamicRequirement;

	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public bool RandomValueWeighted;

	[VisibilityBasedOnEnumField("Type", new int[] { 5011 }, false, false)]
	public bool RoundToInt;

	[VisibilityBasedOnEnumField("Type", new int[] { 4034, 4052, 4036 }, false, false)]
	public bool TogetherCardMustSucceed;

	[VisibilityBasedOnEnumField("Type", new int[] { 5070 }, false, false)]
	[SettingItemReference(typeof(SpecialLots), "Lots", true)]
	public ulong SpecialLot;

	[VisibilityBasedOnEnumField("Type", new int[] { 235 }, false, false)]
	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong Gender;

	[VisibilityBasedOnEnumField("Type", new int[] { 470, 474 }, false, false)]
	[SettingItemReference(typeof(Autonomy), "AutonomyTags", true)]
	public UlongAndGuid[] AutonomyTags;

	[VisibilityBasedOnEnumField("Type", new int[] { 5080 }, false, false)]
	[SettingItemReference(typeof(Collectibles), "CommunityBundles", true)]
	public ulong CommunityBundle;

	[VisibilityBasedOnEnumField("Type", new int[] { 5090 }, false, false)]
	public StorytellerBools StorytellerBool;

	[VisibilityBasedOnEnumField("Type", new int[] { 64 }, false, false)]
	public int Level;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Together) })]
	public bool DoNotUseForTargetting;

	[VisibilityBasedOnEnumField("Type", new int[] { 472, 1250 }, false, false)]
	[SettingItemReference(typeof(Autonomy), "TownAutonomyRules", true)]
	public ulong TownAutonomyRule;

	[VisibilityBasedOnEnumField("Type", new int[] { 473 }, false, false)]
	public TownAutonomyDestinationState TownAutonomyDestinationState;

	[VisibilityBasedOnEnumField("Type", new int[] { 2120 }, false, false)]
	[SettingItemReference(typeof(LotItemLayers), "AllLotItemLayers", true)]
	public ulong LotItemLayer;

	[VisibilityBasedOnEnumField("Type", new int[] { 1023 }, false, false)]
	[SettingItemReference(typeof(FastTravelMethods), "AllFastTravelMethods", true)]
	public ulong FastTravelMethod;

	[VisibilityBasedOnEnumField("Type", new int[] { 2092, 2093, 2150 }, false, false)]
	[SettingItemReference(typeof(ItemFinderRules), "Rules", true)]
	public ulong ItemFinderRule;

	[VisibilityBasedOnEnumField("Type", new int[] { 2092, 2093, 2150 }, false, false)]
	[SettingItemReference(typeof(ItemSlots), "ItemSlotTypes", true)]
	public ulong ItemSlotType;

	[VisibilityBasedOnEnumField("Type", new int[] { 2092, 2093, 2150 }, false, false)]
	public bool AllSlotMustBeAvailable;

	[VisibilityBasedOnEnumField("Type", new int[] { 810 }, false, false)]
	public ulong CharacterGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 81, 5002, 18, 86, 1082 }, false, true)]
	[Tooltip("Uncheck this if the condition in question must NOT be present for the requirement to return true (equivalent to MustBeFalse)")]
	public bool MustBeTrue = true;

	[VisibilityBasedOnEnumField("Type", new int[] { 2130 }, false, false)]
	[SettingItemReference(typeof(ItemSpawnerGroups), "AllItemSpawnerGroups", true)]
	public ulong ItemSpawnerGroup;

	[VisibilityBasedOnEnumField("Type", new int[] { 2030 }, false, false)]
	[SettingItemReference(typeof(Collectibles), "AllCollectibleCollections", true)]
	public ulong FromCollection;

	[VisibilityBasedOnEnumField("Type", new int[] { 180 }, false, false)]
	public float DistanceFromLot;

	[VisibilityBasedOnEnumField("Type", new int[] { 4013 }, false, false)]
	public bool WithCurrentGroup;

	[VisibilityBasedOnEnumField("Type", new int[] { 5101 }, false, false)]
	public bool IsMainMenu;

	[Tooltip("If true, will not check other character from data")]
	[VisibilityBasedOnEnumField("Type", new int[] { 40, 41 }, false, false)]
	public bool WithAnyCharacter;

	[VisibilityBasedOnEnumField("Type", new int[] { 1120, 1050 }, false, false)]
	public bool CheckCurrentHouseholdLots = true;

	[VisibilityBasedOnEnumField("Type", new int[] { 1120, 1050 }, false, false)]
	public bool CheckContextDataLots;

	[VisibilityBasedOnEnumField("Type", new int[] { 2140 }, false, false)]
	public int MeshIndex;

	[VisibilityBasedOnEnumField("Type", new int[] { 2140 }, false, false)]
	public bool AllowIfNoAlternateMesh;

	[VisibilityBasedOnEnumField("Type", new int[] { 2160 }, false, false)]
	public Axis Axis;

	public ContextEvaluator Evaluator { get; set; }
}
