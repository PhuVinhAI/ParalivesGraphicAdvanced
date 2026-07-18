public class CancelRunningInteractionsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		foreach (AssetCharacterDataInteraction item in AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.CurrentInteractionsInQueue)
		{
			if (item.State == AssetCharacterDataInteractionState.Running)
			{
				item.State = AssetCharacterDataInteractionState.ToBeCanceled;
				Logger<OutcomeManager>.GetLogger()?.LogOutcome(outcome, data, $"Canceling interaction {item.InteractionSettingGUID} which was running", "Process", 2582, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs");
			}
		}
		return _normalResult;
	}
}
