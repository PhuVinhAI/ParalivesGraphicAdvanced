public class SetParentInteractionStateToDeleteProcessor : OutcomeProcessor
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
		if (data.Interaction == null || data.Interaction.ParentInteractionGUID == 0L)
		{
			return _normalResult;
		}
		int interactionIndex = InteractionManager.GetInteractionIndex(characterByGUID.Data.CurrentInteractionsInQueue, data.Interaction.ParentInteractionGUID);
		if (interactionIndex == -1)
		{
			return _normalResult;
		}
		characterByGUID.Data.CurrentInteractionsInQueue[interactionIndex].State = AssetCharacterDataInteractionState.ToBeDeleted;
		return _normalResult;
	}
}
