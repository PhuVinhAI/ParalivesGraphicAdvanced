using Setting;

public class PurchaseOutfitProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (!itemByInstanceID.TryGetComponent<ItemObjectMannequin>(out var component) || component.CurrentOutfitGUID == 0L)
		{
			return _errorResult;
		}
		AssetOutfit premadeOutfitByGUID = OutfitManager.Instance.GetPremadeOutfitByGUID(component.CurrentOutfitGUID);
		if (premadeOutfitByGUID == null)
		{
			return _errorResult;
		}
		int sellPrice = premadeOutfitByGUID.SellPrice;
		if (MoneyManager.Instance.CanPurchase(sellPrice))
		{
			MoneyManager.Instance.ChangeMoney(-sellPrice, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 7074);
			OutfitManager.Instance.EquipPremadeOutfit(character, component.CurrentOutfitGUID);
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.ShopItemPurchased, new MemoryData
			{
				OutfitGUID = premadeOutfitByGUID.GUID
			});
			return _normalResult;
		}
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughMoney"));
		return _errorResult;
	}
}
