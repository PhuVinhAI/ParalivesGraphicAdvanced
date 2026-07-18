using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

[BurstCompile]
public struct MeshDeformerJob : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<float3> DeformationPoints;

	[ReadOnly]
	public NativeArray<Vector2> LocatorUVs;

	[ReadOnly]
	public int TestLoopCount;

	[ReadOnly]
	public NativeArray<Vector2> UVs;

	[ReadOnly]
	public NativeArray<DeformationMapData> DeformationData;

	[ReadOnly]
	public NativeArray<DeformationMapData> AlternateDeformationData;

	[ReadOnly]
	public NativeArray<Color> Colors;

	[ReadOnly]
	public NativeArray<bool> UsesAlternateDeformations;

	public NativeArray<Vector3> Vertices;

	public NativeArray<Vector3> DeformedLocators;

	public void Execute(int index)
	{
		Color color = Color.black;
		if (Colors.Length > index)
		{
			color = Colors[index];
			if (color == Color.white)
			{
				color = Color.black;
			}
		}
		Vector2 uv = UVs[index];
		Vector3 vertex = Vertices[index];
		Vertices[index] = DeformVertex(vertex, uv, color);
		if (index < LocatorUVs.Length)
		{
			DeformedLocators[index] = DeformVertex(Vector3.zero, LocatorUVs[index], color);
		}
	}

	private Vector3 DeformVertex(Vector3 vertex, Vector2 uv, Color color)
	{
		Vector3 b = Vector3.zero;
		for (int i = 0; i < DeformationData.Length; i++)
		{
			bool flag = UsesAlternateDeformations[i];
			DeformationMapData data = DeformationData[i];
			DeformationMapData data2 = AlternateDeformationData[i];
			Vector3 deformationOffset = GetDeformationOffset(uv, data, data.StartingIndex);
			if (flag && color.r > 0f)
			{
				b = GetDeformationOffset(uv, data2, data2.StartingIndex);
			}
			deformationOffset = Vector3.Lerp(deformationOffset, b, flag ? color.r : 0f);
			Vector3 vector = data.SliderValue * deformationOffset * data.DeformationMultiplier;
			vertex += vector;
		}
		return vertex;
	}

	private Vector3 GetDeformationOffset(Vector2 uvCoord, DeformationMapData data, int index = 0)
	{
		Vector3 result = Vector3.zero;
		int num = (int)(uvCoord.x * (float)data.Width);
		int num2 = (int)(uvCoord.y * (float)data.Height);
		if (num >= data.MinX && num2 >= data.MinY && num < data.MaxX && num2 < data.MaxY)
		{
			int num3 = num - data.MinX;
			int num4 = num2 - data.MinY;
			result = DeformationPoints[num4 * data.CroppedWidth + num3 + index];
		}
		return result;
	}
}
