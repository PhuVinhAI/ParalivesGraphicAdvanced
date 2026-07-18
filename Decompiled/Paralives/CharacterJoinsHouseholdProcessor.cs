public class CharacterJoinsHouseholdProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(data.CharacterGUID);
		if (householdOfCharacter != null)
		{
			householdOfCharacter.Data.Characters.Remove(data.CharacterGUID);
			householdOfCharacter.IsSaveDirty = true;
		}
		HouseholdManager.Instance.CurrentHousehold.Data.Characters.Add(data.CharacterGUID);
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Character joins the household";
	}
}
