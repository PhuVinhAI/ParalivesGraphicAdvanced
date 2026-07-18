public class UpdateDirtyItemMeshes : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemMeshReference dirtyMesh in ItemManager.Instance.DirtyMeshes)
		{
			ItemMeshReferences itemMeshReferences = dirtyMesh.Item.Root.MeshReferences[dirtyMesh.Item.GUID];
			if (itemMeshReferences.PreviewMesh != 0L)
			{
				dirtyMesh.SetMesh(itemMeshReferences.PreviewMesh);
			}
			else
			{
				dirtyMesh.SetMesh(itemMeshReferences.AssetMesh);
			}
		}
		ItemManager.Instance.DirtyMeshes.Clear();
	}
}
