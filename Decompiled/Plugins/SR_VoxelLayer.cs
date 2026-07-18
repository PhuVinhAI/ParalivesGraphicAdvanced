using UnityEngine;

public class SR_VoxelLayer : MonoBehaviour
{
	public struct Voxel
	{
		public int x;

		public int y;

		public int z;
	}

	[Range(1f, 1000f)]
	public int voxelSize = 10;

	public Voxel GetVoxel(Vector3 point)
	{
		return new Voxel
		{
			x = Mathf.RoundToInt(point.x / (float)voxelSize),
			y = Mathf.RoundToInt(point.y / (float)voxelSize),
			z = Mathf.RoundToInt(point.z / (float)voxelSize)
		};
	}
}
