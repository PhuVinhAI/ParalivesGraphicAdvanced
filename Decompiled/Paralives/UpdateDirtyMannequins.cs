using UnityEngine;

public class UpdateDirtyMannequins : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemObjectMannequin mannequinItem in ItemManager.Instance.DirtyMannequins)
		{
			if (mannequinItem == null || mannequinItem.CurrentOutfitGUID == 0L)
			{
				continue;
			}
			ItemMannequinCreationManager.Instance.CreateRequest(mannequinItem.CurrentOutfitGUID, mannequinItem.TagsToAccept.ToUlongList(), delegate(Material material, Mesh mesh)
			{
				if (!(mannequinItem.MeshRenderer == null) && !(mannequinItem.MeshFilter == null))
				{
					MeshRenderer meshRenderer = mannequinItem.MeshRenderer;
					if (meshRenderer.material != null)
					{
						Object.Destroy(meshRenderer.material);
					}
					meshRenderer.material = material;
					MeshFilter meshFilter = mannequinItem.MeshFilter;
					if (meshFilter.mesh != null)
					{
						Object.Destroy(meshFilter.mesh);
					}
					meshFilter.mesh = mesh;
				}
			});
		}
		ItemManager.Instance.DirtyMannequins.Clear();
		foreach (ItemObjectMannequin item in ItemManager.Instance.DirtyMannequinsWaitForFrame)
		{
			ItemManager.Instance.DirtyMannequins.AddUnique(item);
		}
		ItemManager.Instance.DirtyMannequinsWaitForFrame.Clear();
	}
}
