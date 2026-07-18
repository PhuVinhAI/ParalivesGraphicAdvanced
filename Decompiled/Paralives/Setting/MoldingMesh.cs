namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class MoldingMesh
{
	[AlwaysHidden]
	public ulong GUID;

	[AssetInspector(AssetType.Mesh)]
	public ulong MeshGUID;

	public MoldingPlacementStrategy PlacementStrategy;

	[VisibilityBasedOnEnumField("PlacementStrategy", new int[] { 0 }, false, false)]
	public bool AdaptUVTiling;

	[VisibilityBasedOnBoolField("AdaptUVTiling", true)]
	[Tooltip("Should be set to 1 most of the time. To make sure the texture on your molding mesh tiles well, when creating the mesh, make it as wide as the length on which you want the texture to tile. So for instance, if the texture should tile every 0.25m, make the molding part 0.25m wide. This way, the texture will tile well and you can leave the TilingX value to 1.")]
	public float TilingX = 1f;

	[VisibilityBasedOnEnumField("PlacementStrategy", new int[] { 1 }, false, false)]
	public float Padding = 0.2f;

	[VisibilityBasedOnEnumField("PlacementStrategy", new int[] { 1 }, false, false)]
	public float Spacing = 0.2f;
}
