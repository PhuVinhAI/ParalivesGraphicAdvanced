public class SetTargetedLocatorProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (character.Data.CurrentInteractionsInQueue == null || character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			return _errorResult;
		}
		character.Data.UsedItemSlotGUIDsOfPreviousInteraction.IsSome(out var value);
		LocatorData validLocatorWithPriorityList = ItemLocatorManager.Instance.GetValidLocatorWithPriorityList(data.ItemInstanceID, outcome.PriorityLocatorTag, character.Visual.Data.CharacterHeight, character.Data.CurrentCharacterModelGUID, value.ItemSlotGUID[0], 0uL);
		if (validLocatorWithPriorityList == null)
		{
			return _errorResult;
		}
		character.Data.CurrentInteractionsInQueue[0].TargetedLocatorTagGUID = validLocatorWithPriorityList.TagGUID;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Set Targeted Locator";
	}
}
