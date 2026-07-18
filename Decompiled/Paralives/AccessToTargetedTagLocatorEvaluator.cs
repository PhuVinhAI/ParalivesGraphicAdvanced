using Setting;

public class AccessToTargetedTagLocatorEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		if (character.Data.CurrentInteractionsInQueue == null || character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			return false;
		}
		return character.Data.CurrentInteractionsInQueue[0].TargetedLocatorTagGUID == requirement.LocatorTag;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Target locator is [" + (Settings.Get<ItemLocators>().GetTagByGUID(requirement.LocatorTag)?.DisplayName ?? "NULL") + "]";
	}
}
