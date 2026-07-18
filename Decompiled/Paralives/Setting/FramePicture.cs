namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class FramePicture
{
	public ulong GUID;

	[AssetInspector(AssetType.Texture)]
	public ulong TextureGUID;

	public string DisplayName;

	public string AuthorName;

	public string AuthorLink;
}
