public class OtherNPCsOwnsLotEvaluator : ContextEvaluator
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
		if (householdOwnerOfLot == HouseholdManager.Instance.CurrentHousehold)
		{
			return false;
		}
		if (householdOwnerOfLot == HouseholdManager.Instance.GetHouseholdOfCharacter(data.CharacterGUID))
		{
			return false;
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Other NPC household owns lot";
	}
}
