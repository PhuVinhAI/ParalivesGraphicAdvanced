using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("CharacterCreatorMainTag", "")]
public class CharacterHighlightZoneColorDefinition
{
	public ulong GUID;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CharacterCreatorMainTag;

	[SettingItemReference(typeof(CharacterCreatorTags), "AllZoomRanges", true)]
	public ulong ZoomRangeGUID;

	public Color ColorMask;
}
