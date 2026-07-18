using Setting;

public class AddNPCInitiativeGoalProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.OtherCharacterGUID == 0L || data.TogetherCardTargetGUID == 0L || data.RequestGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.TogetherCardTargetGUID);
		if (Settings.Get<Goals>().GetGoalByGUID(data.RequestGUID).IsHouseholdGoal)
		{
			GoalsManager.Instance.AddGoalToHouseholdCharacters(characterByGUID.Household, data.RequestGUID, data.OtherCharacterGUID, 0uL);
		}
		else
		{
			GoalsManager.Instance.AddGoalToCharacter(characterByGUID, data.RequestGUID, data.OtherCharacterGUID, 0uL);
		}
		GoalsManager.Instance.RemoveRequest(data.RequestGUID, data.OtherCharacterGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Add request from NPC Initiative to answering character";
	}
}
