namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CharacterHighlightZone
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public UlongAndGuid[] CharacterModels;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CharacterCreatorMainTag;

	[SettingItemReference(typeof(CharacterCreatorTags), "AllZoomRanges", true)]
	public ulong ZoomRangeGUID;

	public float MaskValue;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] CharacterCreatorTags;
}
