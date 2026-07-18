using Setting;

public class AddPurchasedFoodItemToInventoryProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(itemRoot.CurrentSkinGUID);
		if (skinByGUID == null)
		{
			return _errorResult;
		}
		bool flag = false;
		float timer = 600f;
		SkinProperty[] properties = skinByGUID.GetProperties();
		foreach (SkinProperty skinProperty in properties)
		{
			if (skinProperty.Tag == Settings.Get<Skins>().FoodGroupPropertyTag)
			{
				flag = true;
			}
			if (skinProperty.Tag == Settings.Get<Skins>().SpoilingTimePropertyTag)
			{
				timer = skinProperty.FloatValue;
			}
		}
		ulong num = 0uL;
		num = ((!flag) ? Settings.Get<Items>().SingleFoodGenericItem : Settings.Get<Items>().GroupFoodGenericItem);
		AssetLotDataItem item = new AssetLotDataItem
		{
			InstanceID = InstanceIDManager.Get(),
			CatalogueGUID = num,
			Position = itemRoot.transform.position,
			Rotation = itemRoot.transform.localRotation,
			Size = itemRoot.CubeTransform.Size,
			Scale = itemRoot.CubeTransform.LocalScale,
			Layer = itemRoot.Layer,
			SkinGUID = itemRoot.CurrentSkinGUID,
			Colors = itemRoot.Colors,
			Timer = timer
		};
		InventoryManager.Instance.AddToInventory(item);
		NotificationManager.Instance.ShowNotification(new NotificationData
		{
			NotificationGUID = outcome.Notification,
			CharacterGUIDs = new ulong[1] { data.CharacterGUID },
			SkinGUID = itemRoot.CurrentSkinGUID
		});
		MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.ShopItemPurchased, new MemoryData
		{
			ItemGUID = itemRoot.CatalogueGUID
		});
		return _normalResult;
	}
}
