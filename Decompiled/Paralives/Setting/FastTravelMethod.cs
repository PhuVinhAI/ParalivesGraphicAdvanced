using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class FastTravelMethod
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioContainer;

	public bool HasHardcodedDestination;

	[VisibilityBasedOnBoolField("HasHardcodedDestination", true)]
	public Vector3 HardcodedDestination;

	public bool NeedsMapSelectionBasedOnItem;

	[VisibilityBasedOnBoolField("NeedsMapSelectionBasedOnItem", true)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public UlongAndGuid[] CatalogueItems;

	[VisibilityBasedOnBoolField("NeedsMapSelectionBasedOnItem", true)]
	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[Tooltip("If true, the icon will have an identifier taken by finding a text component on the item and using the string there")]
	[VisibilityBasedOnBoolField("NeedsMapSelectionBasedOnItem", true)]
	public bool ExtractIDFromTextComponentOnItem;

	public int Cost;
}
