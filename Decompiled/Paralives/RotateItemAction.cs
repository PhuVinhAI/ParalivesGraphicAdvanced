using UnityEngine;

public class RotateItemAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Quaternion RotationDifference;

	public override void Undo()
	{
		SetRotation(Quaternion.Inverse(RotationDifference));
	}

	public override void Redo()
	{
		SetRotation(RotationDifference);
	}

	private void SetRotation(Quaternion rotationDifference)
	{
		Item.transform.rotation *= rotationDifference;
		NotifyChanges();
	}

	public void NotifyChanges()
	{
		foreach (ItemCubeTransform child in Item.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
		}
		foreach (ItemObjectRoot itemsOnThi in Item.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in Item.ItemsAttachedToThis)
		{
			ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
		}
		foreach (ItemMeshReference child2 in Item.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child2);
		}
		ItemManager.Instance.RefreshFloorsInLotForItemHoles(Item);
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(Item);
	}

	public override string ToString()
	{
		return $"RotateItemAction(Item:{Item.name}, RotationDifference:{RotationDifference.eulerAngles} )";
	}
}
