namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class BodyPartDiagram
{
	public string DisplayName;

	public ulong GUID;

	[AssetInspector(AssetType.Texture)]
	public ulong DiagramTexture;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CharacterCreatorTag;

	public DiagramHandle[] Handles;

	[Tooltip("The index for the option to display by default on the classic slider dropdown list. -1 is for the All option")]
	public int DefaultSelectedIndexInDropdown;
}
