using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public static class SocialClusterPositionGenerators
{
	public enum PointGenerationMethod
	{
		Grid,
		Circle,
		None
	}

	public static List<SocialClusterCandidatePosition> Generate(SocialClusterManager.SocialClusterCreationParameter parameters)
	{
		SocialForm socialForm = parameters.SocialForm;
		float radius = parameters.Radius;
		switch (socialForm.FormGenerationMethod)
		{
		case PointGenerationMethod.Grid:
			return GenerateGridPoints(parameters.Environment.SocialTargetPosition, parameters.GridDistanceBetweenPoints, radius, parameters.StandingPostureGUID, parameters.GridPointDistanceVariation);
		case PointGenerationMethod.Circle:
			if (parameters.SocialForm.UseAnimationForRadius)
			{
				radius = parameters.RequiredDistance;
			}
			return GenerateCirclePoints(parameters.Environment.SocialTargetPosition, radius, socialForm.CirclePointAmount, parameters.StandingPostureGUID);
		default:
			return new List<SocialClusterCandidatePosition>();
		}
	}

	public static List<SocialClusterCandidatePosition> GenerateCirclePoints(Vector3 targetPosition, float radius, int amount, ulong postureGUID)
	{
		List<SocialClusterCandidatePosition> list = new List<SocialClusterCandidatePosition>();
		float num = (float)Math.PI * 2f / (float)amount;
		for (int i = 0; i < amount; i++)
		{
			float x = targetPosition.x + radius * Mathf.Cos(num * (float)i);
			float z = targetPosition.z + radius * Mathf.Sin(num * (float)i);
			Vector3 position = new Vector3(x, targetPosition.y, z);
			list.Add(SocialClusterCandidatePosition.CreateFloorPosition(position, targetPosition.y, postureGUID));
		}
		return list;
	}

	public static List<SocialClusterCandidatePosition> GenerateGridPoints(Vector3 targetPosition, float distanceBetweenPositions, float radius, ulong postureGUID, float placementVariation = 0f)
	{
		List<SocialClusterCandidatePosition> list = new List<SocialClusterCandidatePosition>();
		targetPosition = new Vector3(Mathf.Round(targetPosition.x / distanceBetweenPositions) * distanceBetweenPositions, targetPosition.y, Mathf.Round(targetPosition.z / distanceBetweenPositions) * distanceBetweenPositions);
		float num = (float)(int)(radius / distanceBetweenPositions) * distanceBetweenPositions;
		for (float num2 = targetPosition.x - num; num2 <= targetPosition.x + num; num2 += distanceBetweenPositions)
		{
			for (float num3 = targetPosition.z - num; num3 <= targetPosition.z + num; num3 += distanceBetweenPositions)
			{
				Vector3 vector = new Vector3(num2, targetPosition.y, num3);
				if (placementVariation > 0f)
				{
					float num4 = (Mathf.PerlinNoise(vector.x, vector.z) * 2f - 1f) * placementVariation;
					float num5 = (Mathf.PerlinNoise(vector.z, vector.x) * 2f - 1f) * placementVariation;
					vector = new Vector3(num2 + num4, targetPosition.y, num3 + num5);
				}
				if (Vector3.Distance(targetPosition, vector) <= radius)
				{
					list.Add(SocialClusterCandidatePosition.CreateFloorPosition(vector, 0f, postureGUID));
				}
			}
		}
		return list;
	}
}
