using Setting;

public class ActionByAccessToLocatorEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		if (ItemLocatorManager.Instance.GetValidLocatorRaw(data.ItemInstanceID, characterByGUID, 0uL, 0uL, requirement.LocatorTag) != null)
		{
			return true;
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Has access to locator with tag [" + (Settings.Get<ItemLocators>().GetTagByGUID(requirement.LocatorTag)?.DisplayName ?? "NULL") + "]";
	}
}
