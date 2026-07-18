namespace Setting;

[ArrayItemNameBasedOnMemoryLogType]
[ClassGUID("GUID", "DisplayName", "")]
public class BrainTrigger
{
	public ulong GUID;

	public MemoryLogType MemoryLogType;

	[VisibilityBasedOnEnumField("MemoryLogType", 0, false, false)]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ActionGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 0, false, false)]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateGUID;

	[VisibilityBasedOnUndefinedUlongField("ItemStateGUID", false)]
	public ComparaisonOperator ItemStateComparaisonOperator;

	[VisibilityBasedOnUndefinedUlongField("ItemStateGUID", false)]
	public float ItemStateComparaisonValue;

	[VisibilityBasedOnEnumField("MemoryLogType", 0, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong ItemSkinPropertyTag;

	[VisibilityBasedOnUndefinedUlongField("ItemSkinPropertyTag", false)]
	public bool ItemSkinPropertyTagMustBePresent;

	[VisibilityBasedOnEnumField("MemoryLogType", 0, false, false)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong ItemSkin;

	[VisibilityBasedOnEnumField("MemoryLogType", 100, false, false)]
	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public ulong EmotionGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 200, 201, 202 }, false, false)]
	[SettingItemReference(typeof(Needs), "AllNeeds", true)]
	public ulong NeedGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 300, 301 }, false, false)]
	[SettingItemReference(typeof(Skills), "AllSkills", true)]
	public ulong SkillGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 400, 401 }, false, false)]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong RelationshipLabelGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 500, false, false)]
	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ulong StatusEffectGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 500, false, false)]
	[SettingItemReference(typeof(BrainLogic), "BrainTriggersAndLogics", true)]
	public ulong BrainLogicThatGaveStatusEffectGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 600, 601, 604 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllOccupations", true)]
	public ulong OccupationGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 703, false, false)]
	[SettingItemReference(typeof(Occupations), "AllUnlockables", true)]
	public ulong OccupationUnlockableGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 700, false, false)]
	[SettingItemReference(typeof(LotTypes), "AllLotTypes", true)]
	public ulong LotTypeGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 802, false, false)]
	[SettingItemReference(typeof(Together), "AllTogetherCards", true)]
	public ulong TogetherCardGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 1000, false, false)]
	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong PersonalityTraitGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 1201, 1203, 1205, 1206 }, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", 1300, false, false)]
	[SettingItemReference(typeof(Equipment), "EquipmentItems", true)]
	public ulong EquipmentGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 1400, 1401 }, false, false)]
	[SettingItemReference(typeof(Auras), "AllAuras", true)]
	public ulong AuraGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 1500, 1501 }, false, false)]
	[SettingItemReference(typeof(Wants), "AllWants", true)]
	public ulong WantGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 50 }, false, false)]
	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong LifeStageGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 2100 }, false, false)]
	[SettingItemReference(typeof(Goals), "AllGoals", true)]
	public ulong GoalGUID;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 0, 1500 }, false, false)]
	public MemoryLogTriggerWithCancelAndComplete MemoryLogActionTrigger;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 300, 500, 600, 700, 800, 1400, 702, 1204, 1300, 1401 }, false, false)]
	public MemoryLogTrigger MemoryLogTrigger;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 100, 200, 1000, 1100, 1200, 602 }, false, false)]
	public MemoryLogValueTrigger MemoryLogValueTrigger;

	[VisibilityBasedOnEnumField("MemoryLogValueTrigger", new int[] { 0, 1, 2, 5, 6 }, false, false)]
	public float Value;

	[VisibilityBasedOnEnumField("MemoryLogValueTrigger", new int[] { 3, 4 }, false, false)]
	public float ValueRangeStart;

	[VisibilityBasedOnEnumField("MemoryLogValueTrigger", new int[] { 3, 4 }, false, false)]
	public float ValueRangeEnd;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 900, 701 }, false, false)]
	public MemoryLogValueTrigger MemoryLogTimeTrigger;

	[VisibilityBasedOnEnumField("MemoryLogTimeTrigger", new int[] { 0, 1, 2, 5, 6 }, false, false)]
	[Minutes(false)]
	public float TimeValue;

	[VisibilityBasedOnEnumField("MemoryLogTimeTrigger", new int[] { 3, 4 }, false, false)]
	[Minutes(false)]
	public float TimeValueRangeStart;

	[VisibilityBasedOnEnumField("MemoryLogTimeTrigger", new int[] { 3, 4 }, false, false)]
	[Minutes(false)]
	public float TimeValueRangeEnd;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 901 }, false, false)]
	[Minutes(false)]
	public float TimeInterval;

	[VisibilityBasedOnEnumField("MemoryLogType", new int[] { 702 }, false, false)]
	public bool CheckInside;

	public MemoryLogLogic MemoryLogic { get; set; }
}
