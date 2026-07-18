public class ItemHasCharacterRestrictedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.ItemReference == null)
		{
			return false;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.Data.RestrictedOnItem.IsSome(out var value) && value.ItemInstanceID == data.ItemReference.InstanceID)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Item has character restricted on it";
	}
}
