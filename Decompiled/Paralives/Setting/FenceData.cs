using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "CustomModGUID")]
public class FenceData
{
	public ulong GUID;

	[AlwaysHidden]
	public ulong CustomModGUID;

	[TranslatedText("Fence_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong BuildModeCatalogTag;

	[AssetInspector(AssetType.Mesh)]
	public ulong MainMesh;

	[AssetInspector(AssetType.Mesh)]
	public ulong TopMesh;

	[AssetInspector(AssetType.Mesh)]
	public ulong ExtremityMesh;

	[Tooltip("If a value is set here, an extra padding will be added on both side of the fence in order for it not to clip into the posts, it basically reduces the length of the fence by (padding *2)")]
	public float ExtremityPadding;

	public float HeightOffset;

	[Tooltip("If set true, this fence uses the height of the wall section, if not, it'll use its default height")]
	public bool FenceUsesHeight;

	[Tooltip("If set true, the fence post uses the height of the wall section, if not, it'll use its default height")]
	public bool FencePostUsesHeight;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public UlongAndGuid[] Surfaces;

	[Header("Swatches")]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	public ulong DefaultSwatch;

	public SwatchColorZoneCount SwatchColorZoneCount;

	public SwatchThumbnailType SwatchThumbnailType = SwatchThumbnailType.OneColor;

	[SettingItemReference(typeof(Swatches), "ColorZoneNames", true)]
	public UlongAndGuid[] ColorZoneNames;

	public int CostPerMeter;

	public string TranslationKey => "Fence_" + DisplayName;
}
