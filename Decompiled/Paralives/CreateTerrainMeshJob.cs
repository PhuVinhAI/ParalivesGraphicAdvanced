using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public struct CreateTerrainMeshJob : IJobParallelFor
{
	[ReadOnly]
	public float Spacing;

	[ReadOnly]
	public int SizeX;

	[ReadOnly]
	public int SizeY;

	[ReadOnly]
	public int UVSizeX;

	[ReadOnly]
	public int UVSizeY;

	[ReadOnly]
	public NativeArray<float> Heights;

	public NativeArray<Vector3> Vertices;

	public NativeArray<Vector2> UVs;

	[NativeDisableParallelForRestriction]
	public NativeArray<int> Triangles;

	public void Execute(int index)
	{
		float y = Heights[index];
		int num = index % SizeX;
		float num2 = math.floor(index / SizeX);
		Vertices[index] = new Vector3((float)num * Spacing, y, num2 * Spacing);
		UVs[index] = new Vector2((float)num / (float)UVSizeX, num2 / (float)UVSizeY);
		if (index != Vertices.Length - 1)
		{
			return;
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		while (num5 < SizeY - 1)
		{
			int num6 = 0;
			while (num6 < SizeX - 1)
			{
				Triangles[num3] = num4;
				Triangles[num3 + 1] = num4 + (SizeX - 1) + 1;
				Triangles[num3 + 2] = num4 + 1;
				Triangles[num3 + 3] = num4 + 1;
				Triangles[num3 + 4] = num4 + (SizeX - 1) + 1;
				Triangles[num3 + 5] = num4 + (SizeX - 1) + 2;
				num6++;
				num3 += 6;
				num4++;
			}
			num5++;
			num4++;
		}
	}
}
