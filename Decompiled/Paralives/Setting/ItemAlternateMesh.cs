namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemAlternateMesh
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Mesh)]
	public ulong MeshGUID;
}
