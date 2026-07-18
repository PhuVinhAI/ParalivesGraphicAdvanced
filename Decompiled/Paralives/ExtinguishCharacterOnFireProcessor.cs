public class ExtinguishCharacterOnFireProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		FireManager.Instance.ExtinguishFireOnCharacter(data.CharacterGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Extinguish character on fire";
	}
}
