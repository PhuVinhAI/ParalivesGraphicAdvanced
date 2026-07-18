using Setting;

public class SellItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		ItemManager.Instance.RemoveAnimationItem(data.CharacterGUID, itemRoot.InstanceID);
		MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.LotItemSold, new MemoryData
		{
			ItemGUID = itemRoot.CatalogueGUID,
			ItemInstanceID = itemRoot.InstanceID,
			ItemSkinGUID = itemRoot.CurrentSkinGUID,
			Value = itemRoot.GetPrice()
		});
		SystemManager.Instance.RegisterMessage(new MessageDeleteItem
		{
			ItemToDelete = itemRoot,
			PlayerIndex = data.PlayerIndex,
			GiveMoney = outcome.GiveMoney,
			GenerateUndoRedo = false,
			WriteMemory = false
		});
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Sell item";
	}
}
