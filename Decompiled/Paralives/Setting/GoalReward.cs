namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class GoalReward
{
	public ulong GUID;

	public GoalRewardType RewardType;

	[VisibilityBasedOnEnumField("RewardType", 0, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemRewarded;

	[VisibilityBasedOnEnumField("RewardType", 1, false, false)]
	public int MoneyAmountRewarded;

	[VisibilityBasedOnEnumField("RewardType", 2, false, false)]
	[SettingItemReference(typeof(Wants), "AllWantPersonalityExperienceTiers", true)]
	public ulong ExperienceReward;

	[VisibilityBasedOnEnumField("RewardType", 3, false, false)]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong RelationshipLabel;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	[Tooltip("If true, one of the 'want' objectives of the goal must have UsesThisRequirementToGiveLabels that returns an EvaluateCharacters to give this label to non-request NPCs (i.e. lifegoals)")]
	public bool UsesGoalWantRequirementToGiveLabelToNonRequestNPCs;
}
