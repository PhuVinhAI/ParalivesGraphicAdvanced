using UnityEngine;

namespace Setting;

public class BuildModeThumbnails : SettingBase
{
	[Header("General settings")]
	public int ThumbnailWidth;

	public int ThumbnailHeight;

	public int SurfaceThumbnailWidth;

	public int SurfaceThumbnailHeight;

	public int SkinThumbnailWidth;

	public int SkinThumbnailHeight;

	public Color DirectionalLightColor = Color.white;

	[Header("Items capture settings")]
	public ItemThumbnailCameraSettings DefaultItemThumbnailSettings;

	public ItemThumbnailOverrideCameraSettings[] OverrideItemThumbnailSettings;

	public ItemThumbnailCameraSettings SkinItemThumbnailSettings;

	[Header("Fences capture settings")]
	public ItemThumbnailCameraSettings FenceThumbnailSettings;

	[Header("Surfaces capture settings")]
	public SurfaceThumbnailSettings FloorThumbnailSettings;

	public SurfaceThumbnailSettings WallThumbnailSettings;

	public SurfaceThumbnailSettings CeilingThumbnailSettings;

	[Header("Lot capture settings")]
	public PremadeLotThumbnailCameraSettings LotThumbnailSettings;

	public Color LotDirectionalLightColor = Color.white;

	public Color LotAmbientLightColor = Color.white;

	public int LotThumbnailWidth;

	public int LotThumbnailHeight;
}
