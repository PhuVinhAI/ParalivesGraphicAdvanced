using UnityEngine;

public class ChangeItemPaddingAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Vector3 OldPadding;

	public Vector3 NewPadding;

	public ulong MeshGUID;

	public override void Undo()
	{
		SetPadding(OldPadding);
	}

	public override void Redo()
	{
		SetPadding(NewPadding);
	}

	private void SetPadding(Vector3 padding)
	{
		Item.MeshReferences[MeshGUID].CurrentPadding = padding;
		foreach (ItemMeshReference child in Item.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtySizes.AddUnique(child.Item.CubeTransform);
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child.Item.CubeTransform);
		}
		foreach (ItemObjectPicture child2 in Item.GetChildren<ItemObjectPicture>())
		{
			ItemManager.Instance.DirtyFitPictures.AddUnique(child2);
		}
	}
}
