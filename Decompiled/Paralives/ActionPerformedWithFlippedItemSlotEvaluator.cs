public class ActionPerformedWithFlippedItemSlotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		foreach (ItemIDAndSlot characterCurrentUsedItemSlot in ItemSlotManager.Instance.GetCharacterCurrentUsedItemSlots(character))
		{
			foreach (ItemObjectSlot activeItemObjectSlot in ItemSlotManager.Instance.GetActiveItemObjectSlots(characterCurrentUsedItemSlot.ItemInstanceID))
			{
				if (characterCurrentUsedItemSlot.ItemSlotGUID.Contains(activeItemObjectSlot.GUID))
				{
					return activeItemObjectSlot.IsFlipped;
				}
			}
		}
		return false;
	}
}
