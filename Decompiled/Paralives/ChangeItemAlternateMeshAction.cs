public class ChangeItemAlternateMeshAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public int Index;

	public ulong PreviousMeshGUID;

	public ulong NewMeshGUID;

	public override void Undo()
	{
		SetMesh(PreviousMeshGUID);
	}

	public override void Redo()
	{
		SetMesh(NewMeshGUID);
	}

	private void SetMesh(ulong meshGUID)
	{
		foreach (ItemMeshReference child in Item.GetChildren<ItemMeshReference>())
		{
			if (child.MeshIndex == Index)
			{
				Item.MeshReferences[child.Item.GUID].AssetMesh = meshGUID;
				ItemManager.Instance.DirtyMeshes.AddUnique(child);
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
				ItemManager.Instance.DirtySizes.AddUnique(child.Item.CubeTransform);
			}
		}
	}
}
