using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class EquipmentDecalSections
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID;

	[AssetInspector(AssetType.Texture)]
	public ulong CategoryIconGUID;

	[AssetInspector(AssetType.Texture)]
	public ulong TextureDiagramGUID;

	[Tooltip("In absolute pixels on the UV map, starting at 0,0 in the lower-left corner")]
	public int2 DefaultPosition;

	[Tooltip("In absolute pixels based on the character UV map, bottom-left corner")]
	public float2 BoundsMin;

	[Tooltip("In absolute pixels based on the character UV map, top-right corner")]
	public float2 BoundsMax;

	[Tooltip("If set, automatically flips decals in this section")]
	public bool2 AutoFlip;
}
