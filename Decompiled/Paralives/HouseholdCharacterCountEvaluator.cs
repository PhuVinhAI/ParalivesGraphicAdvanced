public class HouseholdCharacterCountEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		return ComparaisonService.Compare(requirement.Rule, currentHousehold.Data.Characters.Count, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of characters in household {requirement.Rule} {requirement.Value}";
	}
}
