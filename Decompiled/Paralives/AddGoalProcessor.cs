using Setting;

public class AddGoalProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Goal == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (Settings.Get<Goals>().GetGoalByGUID(outcome.Goal).IsHouseholdGoal)
		{
			GoalsManager.Instance.AddGoalToHouseholdCharacters(characterByGUID.Household, outcome.Goal, 0uL, data.OtherCharacterGUID);
		}
		else
		{
			GoalsManager.Instance.AddGoalToCharacter(characterByGUID, outcome.Goal, 0uL, data.OtherCharacterGUID);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "not set";
		if (outcome.Goal != 0L)
		{
			Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(outcome.Goal);
			text = ((goalByGUID != null) ? goalByGUID.DisplayName : "NULL");
		}
		return "Add goal [" + text + "] to character";
	}
}
