public class StopChildInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		if (data.Interaction == null || data.Interaction.ChildInteractionGUID == 0L)
		{
			return _normalResult;
		}
		int interactionIndex = InteractionManager.GetInteractionIndex(characterByGUID.Data.CurrentInteractionsInQueue, data.Interaction.ChildInteractionGUID);
		if (interactionIndex == -1)
		{
			return _normalResult;
		}
		characterByGUID.Data.CurrentInteractionsInQueue[interactionIndex].State = AssetCharacterDataInteractionState.ToBeCanceled;
		return _normalResult;
	}
}
