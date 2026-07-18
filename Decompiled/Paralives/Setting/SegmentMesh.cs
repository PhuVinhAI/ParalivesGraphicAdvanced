namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SegmentMesh
{
	public ulong GUID;

	public string DisplayName;

	public SegmentMeshType SegmentMeshType;

	[VisibilityBasedOnEnumField("SegmentMeshType", 0, false, false)]
	public FlatSurfaceWithJoint FlatSurfaceWithJoint;

	[VisibilityBasedOnEnumField("SegmentMeshType", 1, false, false)]
	public WallMesh WallMesh;

	[VisibilityBasedOnEnumField("SegmentMeshType", 2, false, false)]
	public ExtrudedShape ExtrudedShape;

	[VisibilityBasedOnEnumField("SegmentMeshType", 3, false, false)]
	public DuplicatedMesh DuplicatedMesh;

	public bool CombineWithPreviousSegmentMesh = true;
}
