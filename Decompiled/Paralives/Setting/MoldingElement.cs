using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "CustomModGUID")]
public class MoldingElement
{
	public ulong GUID;

	[AlwaysHidden]
	public ulong CustomModGUID;

	[TranslatedText("Molding_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] Tags;

	public MoldingSide Top;

	public MoldingSide Bottom;

	public float PricePerMeter;

	public MoldingMesh[] Meshes;

	[Tooltip("Set to 0 if the molding is at the bottom of the wall or to 1 if it's at the top.")]
	public float WallHeightPivot = 1f;

	[Header("Shader")]
	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public UlongAndGuid[] Surfaces;

	[AssetInspector(AssetType.Texture)]
	public ulong ColorZoneMap;

	[Header("Swatch")]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	public ulong DefaultSwatch;

	public SwatchColorZoneCount SwatchColorZoneCount;

	public SwatchThumbnailType SwatchThumbnailType = SwatchThumbnailType.OneColor;

	[SettingItemReference(typeof(Swatches), "ColorZoneNames", true)]
	public UlongAndGuid[] ColorZoneNames;

	public string TranslationKey => "Molding_" + DisplayName;
}
