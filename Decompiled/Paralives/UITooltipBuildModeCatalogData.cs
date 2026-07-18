using Setting;
using UnityEngine;

public struct UITooltipBuildModeCatalogData
{
	public CatalogueItem Item;

	public Surface Surface;

	public FenceData Fence;

	public MoldingElement Molding;

	public Color[] ColorsForThumbnail;

	public Sprite Thumbnail;

	public Terrain3DMeshItem TerrainMeshItem;

	public ulong ItemSkinGUID;

	public int ItemPrice;

	public bool IsSpawnContainer;

	public float RebatePercentage;

	public override bool Equals(object obj)
	{
		UITooltipBuildModeCatalogData uITooltipBuildModeCatalogData = (UITooltipBuildModeCatalogData)obj;
		bool flag = IsNullOrDefaultSwatchForItem() == uITooltipBuildModeCatalogData.IsNullOrDefaultSwatchForItem();
		if (Item == uITooltipBuildModeCatalogData.Item && Surface == uITooltipBuildModeCatalogData.Surface && Fence == uITooltipBuildModeCatalogData.Fence && Molding == uITooltipBuildModeCatalogData.Molding && (ColorsForThumbnail == uITooltipBuildModeCatalogData.ColorsForThumbnail || flag) && TerrainMeshItem == uITooltipBuildModeCatalogData.TerrainMeshItem)
		{
			return ItemSkinGUID == uITooltipBuildModeCatalogData.ItemSkinGUID;
		}
		return false;
	}

	private bool IsNullOrDefaultSwatchForItem()
	{
		if (Item == null)
		{
			return false;
		}
		Swatch swatch = SwatchManager.SwatchSettings.GetSwatchByGUID(Item.DefaultSwatch);
		if (swatch == null && Item.SwatchGroup != 0L)
		{
			swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(Item.SwatchGroup);
		}
		if (ColorsForThumbnail == null)
		{
			return true;
		}
		if (swatch == null && ColorsForThumbnail == SwatchManager.Instance.GetNullColors())
		{
			return true;
		}
		if (swatch != null && swatch.HasSameColors(ColorsForThumbnail))
		{
			return true;
		}
		return false;
	}
}
