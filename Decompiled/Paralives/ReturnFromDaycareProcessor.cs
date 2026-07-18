public class ReturnFromDaycareProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.IsAtDaycare = false;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Return from daycare";
	}
}
