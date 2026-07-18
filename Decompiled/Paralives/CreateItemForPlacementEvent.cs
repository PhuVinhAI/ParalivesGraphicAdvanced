using Setting;
using UnityEngine;

public class CreateItemForPlacementEvent : ParaMessageSystem<MessageCreateItemForPlacement>
{
	public override void UpdateMessage(MessageCreateItemForPlacement message)
	{
		ulong catalogueItemGUID = message.CatalogueItemGUID;
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueItemGUID);
		if (itemByGUID != null)
		{
			Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(message.SwatchGUID);
			Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
			player.SegmentSelected = null;
			player.PlatformSelected = null;
			ItemObjectRoot itemObjectRoot = ItemManager.Instance.SpawnItemForPlacement(catalogueItemGUID, 0uL, message.NeedToConsumeMouseUp, message.PlayerIndex, isDuplicate: false, swatchByGUID.GetColors());
			Vector3[] sizeVariants = ItemManager.Instance.GetSizeVariants(itemByGUID);
			if (sizeVariants != null && message.SizeVariantIndex < sizeVariants.Length)
			{
				itemObjectRoot.CubeTransform.Size = ItemManager.Instance.GetBoundedSizeVariant(itemObjectRoot, sizeVariants[message.SizeVariantIndex]);
			}
			itemObjectRoot.GetComponent<ItemObjectRoot>().SetupSkin(message.SkinGUID);
			itemObjectRoot.transform.rotation = player.LastItemRotation;
			player.InstanceIDOfLastItemPlacedForConnectingItemsWithRopeItems = -1;
			if (message.InventoryItem != null)
			{
				PlayerManager.Instance.Players[message.PlayerIndex].ItemInPlacement.InventoryItem = message.InventoryItem;
			}
			if (itemObjectRoot.IsWallItem)
			{
				SegmentManager.Instance.ToggleDisabledVisibleColliders(visible: false);
				PlayerManager.Instance.SetTempVisibility(itemObjectRoot);
			}
		}
	}
}
