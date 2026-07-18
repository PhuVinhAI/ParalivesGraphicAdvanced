namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ThoughtBubble
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Sprite;
}
