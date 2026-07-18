using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SegmentMeshProfile
{
	public ulong GUID;

	public string DisplayName;

	public SegmentMesh[] Meshes;

	[Header("Properties")]
	public float Width = 1f;

	public float Height = 1f;

	public float YOffset;

	public SegmentMesh GetSegmentMeshByGUID(ulong guid)
	{
		SegmentMesh[] meshes = Meshes;
		foreach (SegmentMesh segmentMesh in meshes)
		{
			if (segmentMesh.GUID == guid)
			{
				return segmentMesh;
			}
		}
		return null;
	}
}
