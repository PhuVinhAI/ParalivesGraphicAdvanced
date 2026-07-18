using Setting;
using UnityEngine;

public class TooltipOpenerBuildModeCatalogItem : TooltipOpenerBase
{
	public RectTransform ContentRectToPlaceTooltipFrom;

	public BuildModeTooltipTypes TooltipType;

	public CatalogueItem Item { get; set; }

	public ulong ItemSkinGUID { get; set; }

	public int ItemPrice { get; set; }

	public Surface Surface { get; set; }

	public FenceData Fence { get; set; }

	public MoldingElement Molding { get; set; }

	public Terrain3DMeshItem TerrainMeshItem { get; set; }

	public Sprite Thumbnail { get; set; }

	public Color[] ColorsForThumbnail { get; set; }

	public void ResetData()
	{
		Item = null;
		Surface = null;
		Fence = null;
		Molding = null;
		TerrainMeshItem = null;
		ItemSkinGUID = 0uL;
		ItemPrice = 0;
	}

	protected override void OnShowTooltip()
	{
		if (Item == null && Surface == null && Fence == null && Molding == null && TerrainMeshItem == null)
		{
			return;
		}
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UITooltipBuildModeCatalogItem uITooltipBuildModeCatalogItem = UI.Get<UITooltipBuildModeCatalogItem>(playerIndex);
			BuildModeTooltipTypes tooltipType = TooltipType;
			if (Fence != null)
			{
				tooltipType = BuildModeTooltipTypes.Fence;
			}
			if (Surface != null)
			{
				tooltipType = BuildModeTooltipTypes.Surface;
			}
			if (Molding != null)
			{
				tooltipType = BuildModeTooltipTypes.Molding;
			}
			if (TerrainMeshItem != null)
			{
				tooltipType = BuildModeTooltipTypes.TerrainMeshItem;
			}
			uITooltipBuildModeCatalogItem.Init(ContentRectToPlaceTooltipFrom, tooltipType, new UITooltipBuildModeCatalogData
			{
				Fence = Fence,
				Item = Item,
				ItemSkinGUID = ItemSkinGUID,
				ItemPrice = ItemPrice,
				Surface = Surface,
				Molding = Molding,
				Thumbnail = Thumbnail,
				ColorsForThumbnail = ColorsForThumbnail,
				TerrainMeshItem = TerrainMeshItem
			});
		}
		else
		{
			Debug.Log("Could not open tooltip with TooltipOpenerSimple because a parent UIWindow could not be found.");
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.GetOrNull<UITooltipBuildModeCatalogItem>(playerIndex)?.Hide();
		}
	}
}
