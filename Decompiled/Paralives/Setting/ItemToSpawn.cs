using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemToSpawn
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemGUID;

	[SettingItemReference(typeof(ItemSpawnerGroups), "AllItemSpawnerRarityLevels", true)]
	public ulong Rarity;

	[Header("Read only - Used only to show item names in list")]
	[DisableInspectorEdition]
	public string DisplayName;
}
