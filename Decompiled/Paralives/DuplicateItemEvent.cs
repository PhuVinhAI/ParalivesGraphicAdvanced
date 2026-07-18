using System.Reflection;
using Setting;

public class DuplicateItemEvent : ParaMessageSystem<MessageDuplicateItem>
{
	public override void UpdateMessage(MessageDuplicateItem message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if (itemObjectRoot == null)
		{
			if (message.ItemToDuplicateOverride == null)
			{
				return;
			}
			itemObjectRoot = message.ItemToDuplicateOverride;
		}
		if (player.ItemHovered != null)
		{
			foreach (ItemMeshReference child in player.ItemHovered.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.Add(child);
			}
		}
		UI.Get<UIGenericImageSelection>(message.PlayerIndex).Hide();
		player.ItemAlignmentLines.Clear();
		player.ItemSnapLines.Clear();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemObjectRoot.CatalogueGUID);
		bool needToConsumeMouseUp = message.NeedToConsumeMouseUp;
		if (MoneyManager.Instance.CanPurchase(itemObjectRoot.GetPrice()))
		{
			ItemObject component = itemObjectRoot.GetComponent<ItemObject>();
			ItemObjectRoot root = component.Root;
			ItemObjectRoot itemObjectRoot2 = ItemManager.Instance.SpawnItemForPlacement(itemByGUID.GUID, 0uL, needToConsumeMouseUp, message.PlayerIndex, isDuplicate: true);
			if (itemByGUID.RopeItems != null && itemByGUID.RopeItems.Length != 0)
			{
				player.InstanceIDOfLastItemPlacedForConnectingItemsWithRopeItems = itemObjectRoot.InstanceID;
			}
			if (player.InstanceIDOfLastItemPlacedForConnectingItemsWithRopeItems != -1)
			{
				CatalogueItemRope[] ropeItems = itemByGUID.RopeItems;
				foreach (CatalogueItemRope catalogueItemRope in ropeItems)
				{
					ItemObjectRoot itemObjectRoot3 = ItemManager.Instance.SpawnItemGeneric(catalogueItemRope.RopeItem, root.LotPlacedOnGUID);
					itemObjectRoot3.InstanceID = InstanceIDManager.Get();
					itemObjectRoot3.ItemRopeAInstanceID = player.InstanceIDOfLastItemPlacedForConnectingItemsWithRopeItems;
					itemObjectRoot3.ItemRopeBInstanceID = itemObjectRoot2.InstanceID;
					itemObjectRoot3.ItemRopeGUID = catalogueItemRope.GUID;
				}
			}
			ItemObject component2 = itemObjectRoot2.GetComponent<ItemObject>();
			itemObjectRoot2.CopyFrom(root);
			component2.Root = itemObjectRoot2;
			component2.transform.rotation = component.transform.rotation;
			ItemCubeTransform component3 = component.GetComponent<ItemCubeTransform>();
			FieldInfo[] fields = component3.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				fieldInfo.SetValue(itemObjectRoot2.CubeTransform, fieldInfo.GetValue(component3));
			}
			ItemObjectComponent[] componentsInChildren = component2.GetComponentsInChildren<ItemObjectComponent>(includeInactive: true);
			foreach (ItemObjectComponent obj in componentsInChildren)
			{
				obj.Item = obj.GetComponent<ItemObject>();
				obj.Item.Root = itemObjectRoot2;
			}
			foreach (ItemObjectPicture child2 in itemObjectRoot2.GetChildren<ItemObjectPicture>())
			{
				ItemManager.Instance.DirtyPictures.Add(child2);
			}
			ItemObjectRepeater[] componentsInChildren2 = itemObjectRoot2.GetComponentsInChildren<ItemObjectRepeater>(includeInactive: true);
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].GrabAllLooseRepeatedItems();
			}
			player.ItemSelected = itemObjectRoot2;
			player.ItemHovered = null;
			UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(player.PlayerIndex);
			if (uIBuildModeCatalog != null)
			{
				uIBuildModeCatalog.IsCurrentItemInPlacementFromUIOrDuplicate = true;
			}
			foreach (ItemMeshReference child3 in itemObjectRoot2.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.Add(child3);
			}
			foreach (ItemCubeTransform child4 in itemObjectRoot2.GetChildren<ItemCubeTransform>())
			{
				ItemManager.Instance.DirtyCubeTransforms.AddUnique(child4);
				ItemManager.Instance.DirtySizes.AddUnique(child4);
			}
			itemObjectRoot2.SetupSkin(itemObjectRoot2.CurrentSkinGUID);
			if (message.ItemToDuplicateOverride == null)
			{
				Settings.Get<Audio>().BuildMode.AudioDuplicateItem.Play();
			}
		}
		else
		{
			UI.Get<UIFloatingText>(message.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughMoney"));
		}
	}
}
