public class RequirementMustBeTrueBetweenCharacterAndAtLeastOneLotOwnerHouseholdMemberEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || data.LotGUID == 0L)
		{
			return false;
		}
		AssetHousehold householdOwnerOfLot = HouseholdManager.Instance.GetHouseholdOwnerOfLot(data.LotGUID);
		if (householdOwnerOfLot == null)
		{
			return false;
		}
		foreach (ulong character in householdOwnerOfLot.Data.Characters)
		{
			if (character != data.CharacterGUID)
			{
				data.OtherCharacterGUID = character;
				if (ContextEvaluationManager.Instance.Evaluate(requirement.Requirement, data))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Requirement must be true between character and at least one lot owner household member";
	}
}
