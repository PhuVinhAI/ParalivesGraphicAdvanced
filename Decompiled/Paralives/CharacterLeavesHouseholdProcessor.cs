public class CharacterLeavesHouseholdProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(data.CharacterGUID);
		if (householdOfCharacter != null)
		{
			householdOfCharacter.Data.Characters.Remove(data.CharacterGUID);
			householdOfCharacter.IsSaveDirty = true;
		}
		PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID.Remove(data.CharacterGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Character leaves the household";
	}
}
