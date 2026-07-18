using Setting;
using UnityEngine;

public class AddFoodItemFromInteractionToInventoryProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(data.Interaction.SkinGUID);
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
		AssetLotDataItem assetLotDataItem = new AssetLotDataItem();
		assetLotDataItem.InstanceID = InstanceIDManager.Get();
		assetLotDataItem.CatalogueGUID = num;
		assetLotDataItem.SkinGUID = data.Interaction.SkinGUID;
		assetLotDataItem.Colors = new Color[0];
		assetLotDataItem.Timer = timer;
		AssetLotDataItem item = assetLotDataItem;
		InventoryManager.Instance.AddToInventory(item);
		NotificationManager.Instance.ShowNotification(new NotificationData
		{
			NotificationGUID = outcome.Notification,
			CharacterGUIDs = new ulong[1] { data.CharacterGUID },
			SkinGUID = data.Interaction.SkinGUID
		});
		return _normalResult;
	}
}
