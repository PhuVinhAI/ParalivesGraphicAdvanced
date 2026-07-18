using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public struct GetDeformationPointsJob : IJob
{
	[ReadOnly]
	public NativeArray<Vector3> SourceMeshVertices;

	[ReadOnly]
	public NativeArray<Vector2> SourceMeshUVs;

	[ReadOnly]
	public NativeArray<Vector3> DeformedMeshVertices;

	[ReadOnly]
	public float MinConsideredDeformationMagnitude;

	[ReadOnly]
	public int2 CharacterModelReferenceTextureSize;

	[ReadOnly]
	public int Padding;

	public NativeArray<DeformationPoint> ComputedDeformationPoints;

	public NativeArray<float> DeformationBoundsAndMaxMagnitude;

	public NativeArray<int> TextureDimensions;

	public void Execute()
	{
		bool flag = false;
		do
		{
			bool force = TextureDimensions[0] == CharacterModelReferenceTextureSize.x || TextureDimensions[1] == CharacterModelReferenceTextureSize.y;
			flag = GetPoints(force);
			if (!flag)
			{
				TextureDimensions[0] *= 2;
				TextureDimensions[1] *= 2;
			}
		}
		while (!flag);
		DeformationBoundsAndMaxMagnitude[0] -= Padding;
		DeformationBoundsAndMaxMagnitude[1] -= Padding;
		DeformationBoundsAndMaxMagnitude[2] += Padding;
		DeformationBoundsAndMaxMagnitude[3] += Padding;
	}

	private bool GetPoints(bool force)
	{
		DeformationBoundsAndMaxMagnitude[0] = TextureDimensions[0];
		DeformationBoundsAndMaxMagnitude[1] = TextureDimensions[1];
		DeformationBoundsAndMaxMagnitude[2] = 0f;
		DeformationBoundsAndMaxMagnitude[3] = 0f;
		DeformationBoundsAndMaxMagnitude[4] = 0f;
		Dictionary<int2, Vector3> dictionary = new Dictionary<int2, Vector3>();
		for (int i = 0; i < SourceMeshVertices.Length; i++)
		{
			Vector2 vector = SourceMeshUVs[i];
			int num = (int)(vector.x * (float)TextureDimensions[0]);
			int num2 = (int)(vector.y * (float)TextureDimensions[1]);
			int2 int5 = new int2(num, num2);
			Vector3 vector2 = DeformedMeshVertices[i] - SourceMeshVertices[i];
			float magnitude = vector2.magnitude;
			if (magnitude < 0.0001f)
			{
				vector2 = Vector3.zero;
			}
			if (magnitude >= MinConsideredDeformationMagnitude)
			{
				if ((float)num < DeformationBoundsAndMaxMagnitude[0])
				{
					DeformationBoundsAndMaxMagnitude[0] = num;
				}
				if ((float)num2 < DeformationBoundsAndMaxMagnitude[1])
				{
					DeformationBoundsAndMaxMagnitude[1] = num2;
				}
				if ((float)num > DeformationBoundsAndMaxMagnitude[2])
				{
					DeformationBoundsAndMaxMagnitude[2] = num;
				}
				if ((float)num2 > DeformationBoundsAndMaxMagnitude[3])
				{
					DeformationBoundsAndMaxMagnitude[3] = num2;
				}
				if (magnitude > DeformationBoundsAndMaxMagnitude[4])
				{
					DeformationBoundsAndMaxMagnitude[4] = magnitude;
				}
			}
			if (!force)
			{
				if (dictionary.ContainsKey(int5))
				{
					if (dictionary[int5] != vector2)
					{
						return false;
					}
				}
				else
				{
					dictionary.Add(int5, vector2);
				}
			}
			ComputedDeformationPoints[i] = new DeformationPoint
			{
				HasData = true,
				DeformationDelta = vector2,
				UVCoords = vector,
				TextureCoords = int5
			};
		}
		return true;
	}
}
