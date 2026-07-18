using Setting;

public class ChangeItemAlternateMeshEvent : ParaMessageSystem<MessageChangeAlternateMesh>
{
	public override void UpdateMessage(MessageChangeAlternateMesh message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (itemSelected == null)
		{
			return;
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemSelected.CatalogueGUID);
		ItemAlternateMeshGroups itemAlternateMeshGroups = Settings.Get<ItemAlternateMeshGroups>();
		int actionID = (message.RegisterForUndoRedo ? UndoRedoManager.Instance.GenerateID(message.PlayerIndex) : 0);
		foreach (ItemMeshReference child in itemSelected.GetChildren<ItemMeshReference>())
		{
			ulong assetMesh = itemSelected.MeshReferences[child.Item.GUID].AssetMesh;
			if (child.MeshIndex == message.MeshIndex)
			{
				if (message.RegisterForUndoRedo)
				{
					itemSelected.MeshReferences[child.Item.GUID].AssetMesh = message.MeshAssetGUID;
					itemSelected.MeshReferences[child.Item.GUID].PreviewMesh = 0uL;
				}
				else
				{
					itemSelected.MeshReferences[child.Item.GUID].PreviewMesh = message.MeshAssetGUID;
				}
				ItemManager.Instance.DirtyMeshes.AddUnique(child);
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
				ItemManager.Instance.DirtySizes.AddUnique(child.Item.CubeTransform);
				if (message.RegisterForUndoRedo && message.MeshAssetGUID != assetMesh)
				{
					UndoRedoManager.Instance.AddAction(new ChangeItemAlternateMeshAction
					{
						ActionID = actionID,
						Index = child.MeshIndex,
						Item = itemSelected,
						NewMeshGUID = message.MeshAssetGUID,
						PreviousMeshGUID = assetMesh
					}, player.PlayerIndex);
				}
				continue;
			}
			CatalogueItemMeshPart partForIndex = itemByGUID.GetPartForIndex(child.MeshIndex);
			if (partForIndex == null || !partForIndex.UsesIndexOfAnotherMeshGroup || partForIndex.IndexOfAnotherMeshGroup != message.MeshIndex)
			{
				continue;
			}
			AlternateMeshGroup groupByGUID = itemAlternateMeshGroups.GetGroupByGUID(partForIndex.AlternateMeshGroup);
			if (groupByGUID == null)
			{
				continue;
			}
			CatalogueItemMeshPart partForIndex2 = itemByGUID.GetPartForIndex(partForIndex.IndexOfAnotherMeshGroup);
			AlternateMeshGroup groupByGUID2 = itemAlternateMeshGroups.GetGroupByGUID(partForIndex2.AlternateMeshGroup);
			int num = 0;
			for (int i = 0; i < groupByGUID2.AlternateMeshes.Length; i++)
			{
				if (groupByGUID2.AlternateMeshes[i].MeshGUID == message.MeshAssetGUID)
				{
					num = i;
				}
			}
			itemSelected.MeshReferences[child.Item.GUID].AssetMesh = groupByGUID.AlternateMeshes[num].MeshGUID;
			ItemManager.Instance.DirtyMeshes.AddUnique(child);
			ItemManager.Instance.DirtyMaterials.AddUnique(child);
			ItemManager.Instance.DirtySizes.AddUnique(child.Item.CubeTransform);
			if (message.RegisterForUndoRedo)
			{
				UndoRedoManager.Instance.AddAction(new ChangeItemAlternateMeshAction
				{
					ActionID = actionID,
					Index = child.MeshIndex,
					Item = itemSelected,
					NewMeshGUID = groupByGUID.AlternateMeshes[num].MeshGUID,
					PreviousMeshGUID = assetMesh
				}, player.PlayerIndex);
			}
		}
	}
}
