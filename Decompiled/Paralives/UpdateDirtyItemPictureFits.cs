using UnityEngine;

public class UpdateDirtyItemPictureFits : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemObjectPicture dirtyFitPicture in ItemManager.Instance.DirtyFitPictures)
		{
			ItemObjectPictures itemObjectPictures = dirtyFitPicture.Item.Root.ItemPictures[dirtyFitPicture.Item.GUID];
			ItemMeshReference component = dirtyFitPicture.GetComponent<ItemMeshReference>();
			ItemCubeTransform component2 = dirtyFitPicture.GetComponent<ItemCubeTransform>();
			dirtyFitPicture.transform.localScale = Vector3.one;
			component2.LocalScale = Vector3.one;
			if (!itemObjectPictures.IsFitted)
			{
				continue;
			}
			Bounds bounds = component.MeshFilter.mesh.bounds;
			Texture2D texture2D = ((dirtyFitPicture.HoveredPreviewPicture == 0L) ? AssetManager.Instance.GetTexture(itemObjectPictures.AssetPicture) : AssetManager.Instance.GetTexture(dirtyFitPicture.HoveredPreviewPicture));
			if (!(texture2D == null))
			{
				float num = (float)texture2D.width / (float)texture2D.height;
				Vector3 extents = bounds.extents;
				float num2 = extents.x / extents.y;
				float x = 1f;
				float y = 1f;
				if (num2 < num)
				{
					x = 1f;
					y = num2 / num;
				}
				if (num2 > num)
				{
					y = 1f;
					x = num / num2;
				}
				component.transform.localScale = new Vector3(x, y, 1f);
				component2.LocalScale = new Vector3(x, y, 1f);
			}
		}
		ItemManager.Instance.DirtyFitPictures.Clear();
	}
}
