public class NumberOfLotsOwnedByCharacterHouseholdEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return false;
		}
		int num = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(data.CharacterGUID)?.Count ?? 0;
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of lots owned by character household is {requirement.Rule} {requirement.Value}";
	}
}
