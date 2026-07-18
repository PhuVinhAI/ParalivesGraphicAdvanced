namespace Setting;

public class DuplicatedMesh
{
	[AssetInspector(AssetType.Mesh)]
	public ulong Mesh;

	public bool FillWholeLength = true;

	[VisibilityBasedOnBoolField("FillWholeLength", false)]
	public int Count;

	public float Spacing;

	public float StartAndEndPadding;
}
