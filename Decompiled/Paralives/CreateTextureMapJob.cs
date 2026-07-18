using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

[BurstCompile(CompileSynchronously = true)]
public struct CreateTextureMapJob : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<Color> ContraintColors;

	[ReadOnly]
	public NativeArray<DeformationPoint> ComputedDeformationPoints;

	[ReadOnly]
	public Rect TextureRect;

	[ReadOnly]
	public float MinConsideredDeformationMagnitude;

	[ReadOnly]
	public float2 Ratio;

	public NativeArray<float3> ComputedTextureMap;

	public void Execute(int index)
	{
		int x = index % (int)TextureRect.width;
		int y = (int)math.floor((float)index / TextureRect.width);
		ComputedTextureMap[index] = GetDeformationAtTextureCoords(x, y);
	}

	public Vector3 GetDeformationAtTextureCoords(int x, int y)
	{
		Color other = Color.clear;
		bool flag = false;
		int num = (int)((float)x * Ratio.x) + (int)((float)y * Ratio.y) * (int)(TextureRect.width * Ratio.x);
		if (ContraintColors.Length > num)
		{
			other = ContraintColors[num];
			flag = true;
		}
		float num2 = float.MaxValue;
		float3 float5 = float3.zero;
		int2 int5 = new int2(x, y);
		int num3 = -1;
		int length = ContraintColors.Length;
		for (int i = 0; i < ComputedDeformationPoints.Length; i++)
		{
			DeformationPoint deformationPoint = ComputedDeformationPoints[i];
			if (!deformationPoint.HasData)
			{
				continue;
			}
			if (deformationPoint.TextureCoords.x == x && deformationPoint.TextureCoords.y == y)
			{
				return deformationPoint.DeformationDelta;
			}
			bool flag2 = true;
			int num4 = (int)((float)deformationPoint.TextureCoords.x * Ratio.x) + (int)((float)deformationPoint.TextureCoords.y * Ratio.y) * (int)(TextureRect.width * Ratio.x);
			if (flag && length > num4 && !ContraintColors[num4].Equals(other))
			{
				flag2 = false;
			}
			if (flag2)
			{
				int num5 = deformationPoint.TextureCoords.x + deformationPoint.TextureCoords.y;
				float num6 = math.distancesq(int5, deformationPoint.TextureCoords);
				if (num6 < num2 || (num6 == num2 && num5 > num3))
				{
					num3 = num5;
					num2 = num6;
					float5 = deformationPoint.DeformationDelta;
				}
			}
		}
		float3 float6 = float5;
		if (math.length(float6) < MinConsideredDeformationMagnitude)
		{
			float6 = float3.zero;
		}
		return float6;
	}
}
