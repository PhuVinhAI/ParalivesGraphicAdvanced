public class CancelAllInteractionsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		foreach (AssetCharacterDataInteraction item in AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.CurrentInteractionsInQueue)
		{
			item.State = AssetCharacterDataInteractionState.ToBeCanceled;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Cancel all interactions";
	}
}
