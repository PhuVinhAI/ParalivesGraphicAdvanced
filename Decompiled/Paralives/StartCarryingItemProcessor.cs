public class StartCarryingItemProcessor : OutcomeProcessor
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
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		AssetCharacterDataInteraction interaction = data.Interaction;
		if (outcome.MakeTakenItemCreatedItem)
		{
			interaction.ItemCreatedInstanceID = itemRoot.InstanceID;
		}
		if (outcome.InjectSkinFromItemIntoInteraction)
		{
			interaction.OriginalSkinGUID = itemRoot.CurrentSkinGUID;
		}
		if (outcome.MakeItemPlacedOnClickedItem)
		{
			interaction.ItemInstanceID = itemRoot.ItemPlacedOn.InstanceID;
		}
		ItemManager.Instance.DisconnectItem(itemRoot);
		itemRoot.CharacterHoldingGUID = data.CharacterGUID;
		itemRoot.CharacterHoldingBodyLocatorGUID = outcome.BodyLocatorGUID;
		characterByGUID.Data.CarriedItemInstanceID = itemRoot.InstanceID;
		return _normalResult;
	}
}
