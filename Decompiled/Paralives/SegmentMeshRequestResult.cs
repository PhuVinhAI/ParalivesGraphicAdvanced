using Unity.Mathematics;
using UnityEngine;

public class SegmentMeshRequestResult
{
	public ulong SegmentMeshGUID;

	public ulong MoldingSettingGUID;

	public bool IsOnSideA;

	public float3 Position;

	public float3 Rotation;

	public float3 Scale = new float3(1f, 1f, 1f);

	public ulong MeshGUID;

	public Mesh CustomMesh;

	public bool HasCustomMesh
	{
		get
		{
			if (MeshGUID == 0L)
			{
				return CustomMesh != null;
			}
			return false;
		}
	}
}
