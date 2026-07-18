public class SendToDaycareProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		CharacterManager.Instance.ResetCharacterInteractionsUncarryUnrestrict(characterByGUID);
		characterByGUID.Data.IsAtDaycare = true;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Send to daycare";
	}
}
