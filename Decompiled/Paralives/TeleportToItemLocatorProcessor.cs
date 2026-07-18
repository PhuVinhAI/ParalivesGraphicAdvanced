using Setting;

public class TeleportToItemLocatorProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacterDataInteraction interaction = data.Interaction;
		if (outcome.ItemLocatorTagGUID == 0L)
		{
			return _errorResult;
		}
		CharacterManager.Instance.TeleportToItemLocator(character, interaction.UsedItem, outcome.ItemLocatorTagGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.ItemLocatorTagGUID == 0L)
		{
			return "Teleport to item locator [...]";
		}
		ItemLocatorTags tagByGUID = Settings.Get<ItemLocators>().GetTagByGUID(outcome.ItemLocatorTagGUID);
		if (tagByGUID == null)
		{
			return "Teleport to item locator [null]";
		}
		return "Teleport to item locator " + tagByGUID.DisplayName;
	}
}
