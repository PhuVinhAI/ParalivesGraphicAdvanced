using Setting;

public class HasTownAutonomyRuleEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		return requirement.TownAutonomyRule == characterByGUID.Data.CurrentTownAutonomyRule;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		TownAutonomyRule townAutonomyRuleByGUID = Settings.Get<Autonomy>().GetTownAutonomyRuleByGUID(requirement.TownAutonomyRule);
		string text = ((townAutonomyRuleByGUID == null) ? "[NULL]" : townAutonomyRuleByGUID.DisplayName);
		return "Has town autonomy rule " + text;
	}
}
