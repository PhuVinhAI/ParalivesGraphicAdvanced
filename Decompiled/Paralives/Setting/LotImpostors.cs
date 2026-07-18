using UnityEngine;

namespace Setting;

public class LotImpostors : SettingBase
{
	[Dangerous(false, 0f)]
	public bool UseImpostors = true;

	public ImpostorTexturePriority[] ImpostorTexturePriorities;

	[SettingItemReference(typeof(LotImpostors), "ImpostorTexturePriorities", true)]
	public ulong WallPriority;

	[SettingItemReference(typeof(LotImpostors), "ImpostorTexturePriorities", true)]
	public ulong FloorPriority;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] ItemTagsToSaveInImpostor;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong CatalogueItemForImpostorLot;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	public bool ShowManualOverrideEdit;

	[Tooltip("Black - Inside wall. Green - Outside wall, outside side. Red - Outside wall, inside side")]
	public bool ShowDebugWallSides;

	public bool PrintLoadingBenchmark;

	public bool PrintImpostorTextures;
}
