public class TeleportToValidCharacterLocatorProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		data.Interaction.TargetItem.IsSome(out var value);
		ulong slotGUID = 0uL;
		if (data.Interaction != null && value.ItemSlotGUID != null && value.ItemSlotGUID.Count > 0)
		{
			slotGUID = value.ItemSlotGUID[0];
		}
		LocatorData validLocatorWithPriorityList = ItemLocatorManager.Instance.GetValidLocatorWithPriorityList(data.ItemInstanceID, outcome.PriorityLocatorTag, character.Visual.Data.CharacterHeight, character.Data.CurrentCharacterModelGUID, slotGUID, 0uL);
		if (validLocatorWithPriorityList == null)
		{
			return _errorResult;
		}
		character.Data.Position = validLocatorWithPriorityList.Position;
		character.Data.Rotation = validLocatorWithPriorityList.Rotation;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Teleport to valid locator";
	}
}
