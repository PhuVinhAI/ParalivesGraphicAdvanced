using System;
using Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnOutcome]
public class Outcome
{
	[AlwaysHidden]
	public ulong GUID;

	public OutcomeType Type;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Actions) })]
	public ActionTiming Timing;

	[SettingItemReference(typeof(Skills), "AllSkills", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 30, 31, 170, 300, 35, 301, 41, 42, 43 }, false, false)]
	public ulong Skill;

	[VisibilityBasedOnEnumField("Type", new int[] { 35, 38 }, false, false)]
	public int SkillLevelToSet;

	[VisibilityBasedOnEnumField("Type", new int[] { 30, 33, 37, 36 }, false, false)]
	public int SkillExperienceGained;

	[VisibilityBasedOnEnumField("Type", new int[] { 32, 36 }, false, false)]
	public bool AmongSkillsAlreadyPractised;

	[VisibilityBasedOnEnumField("Type", new int[] { 32, 36 }, false, false)]
	public bool AmongSkillsUsefulForOccupation;

	[VisibilityBasedOnEnumField("Type", new int[] { 32, 36 }, false, false)]
	public bool AmongSkillsWorkedOnToday;

	[VisibilityBasedOnEnumField("Type", new int[] { 30 }, false, false)]
	public bool PreventSkillLevelUp;

	[VisibilityBasedOnEnumField("Type", 40, false, false)]
	public string MessageToCall;

	[VisibilityBasedOnEnumField("Type", 90, false, false)]
	public string CheatToCall;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 51, 50, 54, 55, 56, 61, 57, 58, 59 }, false, false)]
	public ulong LabelToAffect;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 59 }, false, false)]
	public ulong LabelToImprove;

	[VisibilityBasedOnEnumField("Type", 60, false, false)]
	public KnownInformationOnCharacter InformationToGet;

	[VisibilityBasedOnEnumField("Type", new int[] { 70, 170, 213 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllOccupations", true)]
	public ulong Occupation;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Actions) })]
	public bool TargetsSpecificCharacter;

	[VisibilityBasedOnBoolField("TargetsSpecificCharacter", true)]
	public int CharacterIndex;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Actions) })]
	public bool TargetsCharacterBeingCarried;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Actions) })]
	public bool TargetsCharacterCarrying;

	[VisibilityBasedOnEnumField("Type", new int[] { 85 }, false, false)]
	[SettingItemReference(typeof(Bills), "BillableElements", true)]
	public ulong BillableElement;

	[VisibilityBasedOnEnumField("Type", new int[] { 85 }, false, false)]
	public float UsageAmount;

	[VisibilityBasedOnEnumField("Type", new int[] { 80 }, false, false)]
	public int MoneyAmount;

	[VisibilityBasedOnEnumField("Type", 82, false, false)]
	public IntAndGuid[] MoneyAmounts;

	[VisibilityBasedOnEnumField("Type", 82, false, false)]
	public IntAndGuid[] MoneyOdds;

	[VisibilityBasedOnEnumField("Type", new int[] { 84 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinMoneyProperty;

	[VisibilityBasedOnEnumField("Type", new int[] { 100, 101 }, false, false)]
	public int StanceChangeValue;

	[VisibilityBasedOnEnumField("Type", 130, false, false)]
	public Outcome[] OutcomesSuccess;

	[VisibilityBasedOnEnumField("Type", 130, false, false)]
	public Outcome[] OutcomesFailure;

	[VisibilityBasedOnEnumField("Type", 130, false, false)]
	public bool UsesStaticSuccessRate;

	[VisibilityBasedOnEnumField("Type", 130, false, false)]
	public bool IgnoreGlobalModifiers;

	[VisibilityBasedOnBoolField("UsesStaticSuccessRate", true)]
	public float SuccessRateBaseLevel = 100f;

	[VisibilityBasedOnEnumField("Type", 130, false, false)]
	[VisibilityBasedOnBoolField("UsesStaticSuccessRate", false)]
	[SettingItemReference(typeof(SuccessRates), "AllSuccessRates", true)]
	public ulong SuccessRate;

	[VisibilityBasedOnEnumField("Type", new int[] { 130, 292 }, false, false)]
	public PickSeedType RandomSeedType;

	[VisibilityBasedOnBoolField("UsesStaticSuccessRate", true)]
	[SettingItemReference(typeof(SuccessRates), "AllSuccessRateModifierGroups", true)]
	public UlongAndGuid[] SuccessRateModifiers;

	[VisibilityBasedOnEnumField("Type", 140, false, false)]
	public InteractionToInject InjectedInteraction;

	[VisibilityBasedOnEnumField("Type", new int[] { 140, 45, 1100 }, false, false)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong InteractionSkinGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 170, 41, 42, 43, 44, 45, 46, 1103, 1106 }, false, false)]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong Notification;

	[VisibilityBasedOnEnumField("Type", 170, false, false)]
	public bool IgnoreNonHouseholdCharacters = true;

	[VisibilityBasedOnEnumField("Type", new int[] { 41 }, false, false)]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationNoMoreSkins;

	[VisibilityBasedOnEnumField("Type", new int[] { 41 }, false, false)]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationAlreadyKnown;

	[VisibilityBasedOnEnumField("Type", new int[] { 10000, 10001, 10002, 10004 }, false, false)]
	public ItemEffects ChangeStateEffect;

	[VisibilityBasedOnEnumField("Type", 10020, false, false)]
	[AssetInspector(AssetType.Prefab)]
	public ulong PrefabGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 10020, 1100, 1101 }, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong CatalogueItemGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 1100 }, false, false)]
	public bool DoNotAttemptToAddDataItem;

	[VisibilityBasedOnEnumField("Type", new int[] { 1100 }, false, false)]
	public bool ShowNotification = true;

	[VisibilityBasedOnEnumField("Type", new int[] { 10020, 10003 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong CatalogueItemSkinnedByTag;

	[VisibilityBasedOnUndefinedUlongField("CatalogueItemSkinnedByTag", false)]
	public bool CatalogueItemSkinnedByTagHasSteps;

	[VisibilityBasedOnBoolField("CatalogueItemSkinnedByTagHasSteps", true)]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong CatalogueItemSkinnedByTagStepState;

	[VisibilityBasedOnEnumField("Type", new int[] { 10020, 10003 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public bool CatalogueItemFurtherSkinned;

	[VisibilityBasedOnBoolField("CatalogueItemFurtherSkinned", true)]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong CatalogueItemFurtherSkinnedByTagStepState;

	[VisibilityBasedOnEnumField("Type", new int[] { 327 }, false, false)]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong CatalogueItemTag;

	[VisibilityBasedOnEnumField("Type", 10020, false, false)]
	public bool CopyItemStates;

	[Tooltip("Random value can only be whole numbers")]
	[VisibilityBasedOnEnumField("Type", 10004, false, false)]
	public bool WholeNumberOnly;

	[VisibilityBasedOnEnumField("Type", 1201, false, false)]
	[SettingItemReference(typeof(Collectibles), "AllCollectibleElements", true)]
	public ulong CollectibleElement;

	[VisibilityBasedOnEnumField("Type", new int[] { 240, 353, 10020 }, false, false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong ItemLocatorTagGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 242, 241 }, false, false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	[Tooltip("Order which the system will prioritize if the locator is available")]
	public UlongAndGuid[] PriorityLocatorTag;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		190, 191, 192, 193, 310, 311, 312, 313, 314, 315,
		316, 317, 318, 319, 325, 326, 327, 328
	}, false, false)]
	[SettingItemReference(typeof(Wants), "AllWants", true)]
	public ulong Want;

	[VisibilityBasedOnEnumField("Type", new int[] { 190 }, false, false)]
	public bool WantIgnoresLimit;

	[VisibilityBasedOnEnumField("Type", new int[] { 316, 317, 5002 }, false, false)]
	public ContextRequirement TargettedCharacterRequirement;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		310, 311, 312, 340, 342, 341, 314, 315, 317, 318,
		319, 325, 326, 327, 328
	}, false, false)]
	public bool IsGenericEmotion;

	[VisibilityBasedOnBoolField("IsGenericEmotion", false)]
	[VisibilityBasedOnEnumField("Type", new int[]
	{
		310, 311, 312, 340, 342, 341, 314, 315, 317, 318,
		319, 325, 326, 327
	}, false, false)]
	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public ulong Emotion;

	[VisibilityBasedOnEnumField("Type", new int[] { 314 }, false, false)]
	public float ExperienceToLevelUpPercentage;

	[VisibilityBasedOnEnumField("Type", new int[] { 315 }, false, false)]
	public bool IsSkillRangeValues;

	[VisibilityBasedOnBoolField("IsSkillRangeValues", false)]
	[VisibilityBasedOnEnumField("Type", new int[] { 315, 38 }, false, false)]
	public ComparaisonOperator SkillLevelRule;

	[VisibilityBasedOnBoolField("IsSkillRangeValues", false)]
	[VisibilityBasedOnEnumField("Type", new int[] { 315, 38 }, false, false)]
	public int SkillLevelValue;

	[VisibilityBasedOnBoolField("IsSkillRangeValues", true)]
	public int StartSkillLevelValue;

	[VisibilityBasedOnBoolField("IsSkillRangeValues", true)]
	public int EndSkillLevelValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 340, 341 }, false, false)]
	public EmotionsInControl EmotionType;

	[VisibilityBasedOnEnumField("Type", new int[] { 340, 341 }, false, false)]
	public bool ConsumeEmotionHasRules;

	[VisibilityBasedOnBoolField("ConsumeEmotionHasRules", true)]
	public ComparaisonOperator ConsumeEmotionRule;

	[VisibilityBasedOnBoolField("ConsumeEmotionHasRules", true)]
	public float ConsumeEmotionRuleValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 200 }, false, false)]
	[SettingItemReference(typeof(Secrets), "AllSecrets", true)]
	public ulong Secret;

	[VisibilityBasedOnEnumField("Type", new int[] { 218, 75, 83, 87 }, false, false)]
	public OccupationFrom AffectedOccupation = OccupationFrom.ContextDataOccupationIndex;

	[VisibilityBasedOnEnumField("AffectedOccupation", new int[] { 3 }, false, false)]
	public ContextRequirement[] AffectedOccupationRequirements;

	[VisibilityBasedOnEnumField("Type", new int[] { 210 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllOccupationOffers", true)]
	public UlongAndGuid[] OccupationOffers;

	[VisibilityBasedOnEnumField("Type", new int[] { 211 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllCompanies", true)]
	public ulong Company;

	[VisibilityBasedOnEnumField("Type", new int[] { 213, 76, 77, 78 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllUnlockables", true)]
	public ulong Unlockable;

	[VisibilityBasedOnEnumField("Type", new int[] { 72 }, false, false)]
	public int NumberOfVacationDays = 1;

	[VisibilityBasedOnEnumField("Type", 180, false, false)]
	public bool StayInCurrentInteraction = true;

	[VisibilityBasedOnEnumField("Type", new int[]
	{
		10010, 10000, 10030, 10040, 10021, 10002, 10001, 10003, 1120, 2040,
		1070, 1092, 1090, 10060, 1061, 1103
	}, false, false)]
	public ItemTargetType ItemTarget;

	[VisibilityBasedOnEnumField("Type", new int[] { 10010 }, false, false)]
	public bool GiveMoney;

	[VisibilityBasedOnEnumField("Type", new int[] { 10030 }, false, false)]
	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong BodyLocatorGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 10030 }, false, false)]
	public bool MakeTakenItemCreatedItem;

	[VisibilityBasedOnEnumField("Type", new int[] { 10030 }, false, false)]
	public bool InjectSkinFromItemIntoInteraction;

	[VisibilityBasedOnEnumField("Type", new int[] { 10030 }, false, false)]
	public bool MakeItemPlacedOnClickedItem;

	[VisibilityBasedOnEnumField("Type", new int[] { 1060 }, false, false)]
	public bool InjectSkinnedSkin;

	[VisibilityBasedOnBoolField("InjectSkinnedSkin", true)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinPropertyTagToGrabSkinFrom;

	[VisibilityBasedOnEnumField("Type", new int[] { 1080, 1091 }, false, false)]
	[Minutes(false)]
	public float Duration;

	[VisibilityBasedOnEnumField("Type", new int[] { 1080 }, false, false)]
	[Tooltip("True: Pulls the covers down. False: Pulls the covers up")]
	public bool PullCovers;

	[VisibilityBasedOnEnumField("Type", new int[] { 1080 }, false, false)]
	public bool RemoveFromDeformation;

	[VisibilityBasedOnEnumField("Type", new int[] { 1091 }, false, false)]
	[VisibilityBasedOnRootClass(new Type[] { typeof(BrainLogic) })]
	public ActionTiming ItemDirtinessLogic = ActionTiming.Prestart;

	[VisibilityBasedOnEnumField("Type", new int[] { 1061 }, false, false)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong SkinToInject;

	[VisibilityBasedOnEnumField("Type", new int[] { 2000, 325, 326, 41, 42, 43, 328, 1061, 46 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinTypes", true)]
	public ulong ItemSkinType;

	[VisibilityBasedOnEnumField("Type", new int[] { 2000, 2020, 325, 326, 41, 43 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinSkillRequirementProperty;

	[VisibilityBasedOnEnumField("Type", new int[] { 2010 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong AudioContainerSkinTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 220, 221 }, false, false)]
	[SettingItemReference(typeof(Equipment), "EquipmentItems", true)]
	public ulong Equipment;

	[VisibilityBasedOnEnumField("Type", new int[] { 10, 280, 12, 15, 11, 13, 310, 16 }, false, false)]
	[SettingItemReference(typeof(Needs), "AllNeeds", true)]
	public ulong NeedToAffect;

	[VisibilityBasedOnEnumField("Type", new int[] { 14 }, false, false)]
	[SettingItemReference(typeof(Needs), "AllNeeds", true)]
	public UlongAndGuid[] NeedsToAffect;

	[VisibilityBasedOnEnumField("Type", new int[] { 290, 291, 292, 293, 342 }, false, false)]
	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ulong StatusEffectGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 290, 292, 293, 342 }, false, false)]
	public bool StatusEffectHasOverrideDuration;

	[VisibilityBasedOnBoolField("StatusEffectHasOverrideDuration", true)]
	[Minutes(false)]
	public float StatusEffectOverrideDuration;

	[VisibilityBasedOnEnumField("Type", new int[] { 290 }, false, false)]
	[VisibilityBasedOnRootClass(new Type[] { typeof(Together) })]
	public bool ShowStatusEffectAdded;

	[VisibilityBasedOnEnumField("Type", new int[] { 400 }, false, false)]
	public float PersonalityExperienceGained;

	[VisibilityBasedOnEnumField("Type", new int[] { 10, 13, 290, 76, 36, 400 }, false, false)]
	public bool BasedOnVariable;

	[VisibilityBasedOnBoolField("BasedOnVariable", true)]
	public ContextRequirement VariableRequirement;

	[VisibilityBasedOnBoolField("BasedOnVariable", true)]
	public float Multiplier = 1f;

	[VisibilityBasedOnBoolField("BasedOnVariable", false)]
	[VisibilityBasedOnEnumField("Type", new int[] { 10, 16 }, false, false)]
	public float NeedDecayValue = 1f;

	[VisibilityBasedOnBoolField("BasedOnVariable", false)]
	[VisibilityBasedOnEnumField("Type", new int[] { 13, 15 }, false, false)]
	public float NeedReliefValue = 1f;

	[VisibilityBasedOnBoolField("BasedOnVariable", false)]
	[VisibilityBasedOnEnumField("Type", new int[] { 12 }, false, false)]
	public float NeedValue = 1f;

	[VisibilityBasedOnEnumField("Type", new int[] { 34 }, false, false)]
	public float SkillPercentageValueToLevelUp = 0.85f;

	[VisibilityBasedOnEnumField("Type", new int[] { 171, 73, 341, 14 }, false, false)]
	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong FloatingTextProfile;

	[VisibilityBasedOnEnumField("Type", new int[] { 171, 73, 341, 14 }, false, false)]
	[TranslatedText(null, "")]
	public ulong FloatingTextTranslationKey;

	[VisibilityBasedOnEnumField("Type", new int[] { 75, 79 }, false, false)]
	public int NumberOfPoints = 1;

	[VisibilityBasedOnEnumField("Type", new int[] { 79 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllDomains", true)]
	public ulong Domain;

	[VisibilityBasedOnEnumField("Type", new int[] { 76, 59, 83, 218, 87 }, false, false)]
	public int Increment;

	[VisibilityBasedOnEnumField("Type", new int[] { 77 }, false, false)]
	public int UnlockableValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 2030 }, false, false)]
	public Outcome[] OutcomesToPerformOnTargetCharacter;

	[VisibilityBasedOnEnumField("Type", new int[] { 2030 }, false, false)]
	public bool MakeTargetMainCharacter;

	[VisibilityBasedOnEnumField("Type", new int[] { 5000, 5001, 5002, 5004, 5006, 5009 }, false, false)]
	public Outcome[] OutcomesToPerform;

	[VisibilityBasedOnEnumField("Type", new int[] { 5002, 5004 }, false, false)]
	public bool IgnoringSelf;

	[VisibilityBasedOnEnumField("Type", new int[] { 302 }, false, false)]
	[Minutes(false)]
	public float MinutesValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 351 }, false, false)]
	public float AngleOffset;

	[VisibilityBasedOnEnumField("Type", new int[] { 243 }, false, false)]
	[SettingItemReference(typeof(SpecialLots), "Lots", true)]
	public ulong SpecialLot;

	[VisibilityBasedOnEnumField("Type", new int[] { 3010 }, false, false)]
	[SettingItemReference(typeof(ScrollingEnvironment), "ScrollingEnvironmentSquences", true)]
	public ulong ScrollingEnvironmentSquence;

	[VisibilityBasedOnEnumField("Type", new int[] { 5003 }, false, false)]
	public string AchievementToTrigger;

	[VisibilityBasedOnEnumField("Type", new int[] { 6002 }, false, false)]
	public string Name;

	[VisibilityBasedOnEnumField("Type", new int[] { 3033 }, false, false)]
	public float NormalizedPosition;

	[VisibilityBasedOnEnumField("Type", new int[] { 6001 }, false, false)]
	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong Storyboard;

	[VisibilityBasedOnEnumField("Type", new int[] { 225 }, false, false)]
	[SettingItemReference(typeof(CharacterOutfits), "OutfitTypes", true)]
	public ulong OutfitType;

	[VisibilityBasedOnEnumField("Type", new int[] { 229 }, false, false)]
	[AssetInspector(AssetType.Outfit)]
	public ulong SpecificOutfit;

	[VisibilityBasedOnEnumField("Type", new int[] { 500 }, false, false)]
	[SettingItemReference(typeof(CharacterCreatorAccess), "LimitedCharacterCreatorAccess", true)]
	public ulong LimitedCharacterCreatorAccess;

	[VisibilityBasedOnEnumField("Type", new int[] { 6004, 6005, 86, 10004 }, false, false)]
	public int Value;

	[VisibilityBasedOnEnumField("Type", new int[] { 2041 }, false, false)]
	[SettingItemReference(typeof(CalendarEvents), "AllCalendarEvents", true)]
	public ulong CalendarEvent;

	[VisibilityBasedOnEnumField("Type", new int[] { 196 }, false, false)]
	[SettingItemReference(typeof(Goals), "AllGoals", true)]
	public ulong Goal;

	[VisibilityBasedOnEnumField("Type", new int[] { 370 }, false, false)]
	[SettingItemReference(typeof(Mailbox), "Letters", true)]
	public ulong Letter;

	[VisibilityBasedOnEnumField("Type", new int[] { 5006 }, false, false)]
	[SettingItemReference(typeof(Auras), "AllAuras", true)]
	public ulong Aura;

	[VisibilityBasedOnEnumField("Type", new int[] { 10000 }, false, false)]
	public bool AlsoUpdateInteraction;

	[VisibilityBasedOnEnumField("Type", new int[] { 10020, 10040 }, false, false)]
	[SettingItemReference(typeof(ItemPlacementSlots), "Tags", true)]
	public ulong ItemPlacementSlotsTypeGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 10020 }, false, false)]
	public bool PlaceItemOnTargetedItemPlacementSlot = true;

	[VisibilityBasedOnEnumField("Type", new int[] { 6009 }, false, false)]
	[SettingItemReference(typeof(Pages), "AllPages", true)]
	public ulong PageToOpen;

	[VisibilityBasedOnEnumField("Type", new int[] { 2501 }, false, false)]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioContainer;

	[VisibilityBasedOnEnumField("Type", new int[] { 347 }, false, false)]
	[SettingItemReference(typeof(Autonomy), "TownAutonomyRules", true)]
	public ulong TownAutonomyRule;

	[VisibilityBasedOnEnumField("Type", new int[] { 347 }, false, false)]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationOnUserSelectedCharacter;

	[VisibilityBasedOnEnumField("Type", new int[] { 347 }, false, false)]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationOnUserSelectedCharacterError;

	[VisibilityBasedOnEnumField("Type", new int[] { 10040 }, false, false)]
	public bool DropOnFloor;

	[VisibilityBasedOnEnumField("Type", new int[] { 5008 }, false, false)]
	[SettingItemReference(typeof(FastTravelMethods), "AllFastTravelMethods", true)]
	public ulong FastTravelMethod;

	[VisibilityBasedOnEnumField("Type", new int[] { 6020 }, false, false)]
	[SettingItemReference(typeof(LotTypes), "AllLotTypes", true)]
	public ulong LotTypeToZoom;

	[VisibilityBasedOnEnumField("Type", new int[] { 6020 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllCompanies", true)]
	public ulong CompanyLotToZoom;

	[VisibilityBasedOnEnumField("Type", new int[] { 6020 }, false, false)]
	public ulong LotGUIDToZoom;

	[VisibilityBasedOnEnumField("Type", new int[] { 6030 }, false, false)]
	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfile;

	[VisibilityBasedOnEnumField("Type", new int[] { 6040 }, false, false)]
	public string TextToPrint;

	[VisibilityBasedOnEnumField("Type", new int[] { 501 }, false, false)]
	[SettingItemReference(typeof(Together), "ConversationTags", true)]
	public ulong ConversationTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 1105 }, false, false)]
	[SettingItemReference(typeof(ItemSpawnerGroups), "AllItemSpawnerGroups", true)]
	public ulong ItemSpawnerGroup;

	[VisibilityBasedOnEnumField("Type", new int[] { 249 }, false, false)]
	public bool InvertRotation;

	public OutcomeProcessor Processor { get; set; }
}
