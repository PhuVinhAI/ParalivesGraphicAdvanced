namespace Setting;

public class ScoreBasedIdleAutonomyRule : AutonomyRule
{
	public int Score;

	public ScoreModifier[] ScoreModifiers;

	public bool AlwaysChooseThisRuleIfRequirementsAreMet;

	public bool AlwaysChooseThisRuleIfCharacterHasTags;

	[VisibilityBasedOnBoolField("AlwaysChooseThisRuleIfCharacterHasTags", true)]
	[SettingItemReference(typeof(Autonomy), "AutonomyTags", true)]
	public UlongAndGuid[] AutonomyTagsForPriority;
}
