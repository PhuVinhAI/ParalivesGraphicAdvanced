using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

[BurstCompile]
public struct BedDeformationJob : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<VerticeData> OriginalVertices;

	[ReadOnly]
	public NativeArray<Vector3> BodyLocators;

	[ReadOnly]
	public Matrix4x4 ObjectWorldToLocalMatrix;

	[ReadOnly]
	public Matrix4x4 ObjectLocalToWorldMatrix;

	[ReadOnly]
	public float XZRadius;

	[ReadOnly]
	public float XZInnerRadius;

	[ReadOnly]
	public float YPadding;

	[ReadOnly]
	public float BedUnmadeDistance;

	[ReadOnly]
	public float InfluenceCurvePadding;

	[ReadOnly]
	public Vector3 MaximumVector;

	[ReadOnly]
	public Vector3 MinimumVector;

	[ReadOnly]
	public int NumberOfLocators;

	[ReadOnly]
	public float RightValue;

	[ReadOnly]
	public float LeftValue;

	[ReadOnly]
	public float RightHeightFactor;

	[ReadOnly]
	public float LeftHeightFactor;

	public NativeArray<VerticeData> DeformedVertices;

	private const float _minZPadding = 0.001f;

	private const float _maxZPadding = 0.03f;

	private const float _maxXPadding = 0.045f;

	public void Execute(int index)
	{
		VerticeData verticeData = OriginalVertices[index];
		Vector3 vector = verticeData.Position;
		Vector3 normal = verticeData.Normal;
		float num = 0.1f + vector.x / (MaximumVector.x / 2f);
		float num2 = 0.1f + vector.x / (MinimumVector.x / 2f);
		if (vector.z - BedUnmadeDistance <= MinimumVector.z && vector.x >= 0f)
		{
			vector.z = Mathf.SmoothStep(vector.z, MinimumVector.z + BedUnmadeDistance, RightValue * num);
		}
		if (vector.z - BedUnmadeDistance <= MinimumVector.z && vector.x <= 0f)
		{
			vector.z = Mathf.SmoothStep(vector.z, MinimumVector.z + BedUnmadeDistance, LeftValue * num2);
		}
		if (NumberOfLocators > 0)
		{
			Vector3 vector2 = ObjectLocalToWorldMatrix.MultiplyPoint3x4(vector);
			float highestPoint = GetHighestPoint(vector2.x, vector2.z, vector2.y, vector, num2, num);
			vector = ObjectWorldToLocalMatrix.MultiplyPoint3x4(new Vector3(vector2.x, highestPoint, vector2.z));
		}
		DeformedVertices[index] = new VerticeData
		{
			Position = vector,
			Normal = normal,
			Color = verticeData.Color,
			TextureCoords = verticeData.TextureCoords
		};
	}

	private float GetHighestPoint(float x1, float z1, float height, Vector3 localPos, float leftInfluence, float rightInfluence)
	{
		if (localPos.z - 0.001f <= MinimumVector.z || localPos.x <= MinimumVector.x || localPos.z + 0.03f >= MaximumVector.z || localPos.x + 0.045f >= MaximumVector.x)
		{
			return height;
		}
		float num = 1f;
		num = ((!(localPos.x >= 0f)) ? LeftHeightFactor : RightHeightFactor);
		for (int i = 0; i < NumberOfLocators; i++)
		{
			Vector3 vector = BodyLocators[i];
			float num2 = (vector.y + YPadding) * num;
			if (num2 <= height)
			{
				continue;
			}
			float num3 = x1 - vector.x;
			float num4 = z1 - vector.z;
			float num5 = Mathf.Sqrt(num3 * num3 + num4 * num4);
			if (num5 < XZRadius)
			{
				float num6 = ((num5 < XZInnerRadius) ? num2 : (num2 - num5 * num5 / XZRadius));
				if (num6 > height)
				{
					height = num6;
				}
			}
		}
		return height;
	}
}
