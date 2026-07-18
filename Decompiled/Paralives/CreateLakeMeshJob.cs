using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public struct CreateLakeMeshJob : IJobParallelFor
{
	[ReadOnly]
	public float Spacing;

	[ReadOnly]
	public float Height;

	[ReadOnly]
	public NativeArray<LakeCoordRect> CoordRects;

	[NativeDisableParallelForRestriction]
	public NativeArray<Vector3> Vertices;

	[NativeDisableParallelForRestriction]
	public NativeArray<Vector2> UVs;

	[NativeDisableParallelForRestriction]
	public NativeArray<int> Triangles;

	public void Execute(int index)
	{
		LakeCoordRect lakeCoordRect = CoordRects[index];
		float x = (float)lakeCoordRect.X * Spacing;
		float num = (float)lakeCoordRect.Y * Spacing;
		float x2 = (float)lakeCoordRect.X * Spacing;
		float num2 = (float)(lakeCoordRect.Y + lakeCoordRect.Height) * Spacing;
		float x3 = (float)(lakeCoordRect.X + lakeCoordRect.Width) * Spacing;
		float num3 = (float)(lakeCoordRect.Y + lakeCoordRect.Height) * Spacing;
		float x4 = (float)(lakeCoordRect.X + lakeCoordRect.Width) * Spacing;
		float num4 = (float)lakeCoordRect.Y * Spacing;
		float height = Height;
		int num5 = index * 6;
		Vertices[num5] = new Vector3(x, height, num);
		Vertices[num5 + 1] = new Vector3(x2, height, num2);
		Vertices[num5 + 2] = new Vector3(x4, height, num4);
		UVs[num5] = new Vector2(x, num);
		UVs[num5 + 1] = new Vector2(x2, num2);
		UVs[num5 + 2] = new Vector2(x4, num4);
		Vertices[num5 + 3] = new Vector3(x4, height, num4);
		Vertices[num5 + 4] = new Vector3(x2, height, num2);
		Vertices[num5 + 5] = new Vector3(x3, height, num3);
		UVs[num5 + 3] = new Vector2(x4, num4);
		UVs[num5 + 4] = new Vector2(x2, num2);
		UVs[num5 + 5] = new Vector2(x3, num3);
		Triangles[num5] = num5;
		Triangles[num5 + 1] = num5 + 1;
		Triangles[num5 + 2] = num5 + 2;
		Triangles[num5 + 3] = num5 + 3;
		Triangles[num5 + 4] = num5 + 4;
		Triangles[num5 + 5] = num5 + 5;
	}
}
