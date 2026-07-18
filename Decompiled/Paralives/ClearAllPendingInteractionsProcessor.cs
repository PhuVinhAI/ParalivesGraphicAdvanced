public class ClearAllPendingInteractionsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		foreach (AssetCharacterDataInteraction item in characterByGUID.Data.CurrentInteractionsInQueue)
		{
			if (item.State == AssetCharacterDataInteractionState.Pending)
			{
				item.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
		}
		return _normalResult;
	}
}
