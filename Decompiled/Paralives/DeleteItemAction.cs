using UnityEngine;

public class DeleteItemAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Vector3 OriginalPosition;

	public override void Undo()
	{
		Item.CubeTransform.LocalPosition = OriginalPosition;
		ItemManager.Instance.DirtyCubeTransforms.Add(Item.CubeTransform);
		foreach (ItemMeshReference child in Item.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child);
		}
		foreach (ItemObjectRoot itemsOnThi in Item.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnItem.Add(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in Item.ItemsAttachedToThis)
		{
			itemsAttachedToThi.ItemAttachedTo = Item;
			ItemManager.Instance.DirtyItemAttachedToItem.Add(itemsAttachedToThi);
		}
		Item.gameObject.SetActive(value: true);
		Refresh();
	}

	public override void Redo()
	{
		Item.gameObject.SetActive(value: false);
		Refresh();
	}

	private void Refresh()
	{
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(Item);
		ItemManager.Instance.RefreshFloorsInLotForItemHoles(Item);
		if (Item.IsWallItem && Item.WallSectionPlacedOn != null && Item.Hole != null && Item.Hole.WallHole)
		{
			ItemManager.Instance.RefreshWallsInFacadeForItemHoles(Item);
		}
		if (Item.gameObject.activeInHierarchy)
		{
			ItemManager.Instance.RefreshItem(Item);
		}
		ItemManager.Instance.RefreshItemSlots(Item);
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(Item.LotPlacedOnGUID);
	}

	public override string ToString()
	{
		return $"DeleteItemAction(GameFrame:{base.GameFrame}, PlayerID:{base.PlayerIndex}, ActionID:{base.ActionID}, Item:{Item.name}, OriginalPosition:{OriginalPosition} )";
	}
}
