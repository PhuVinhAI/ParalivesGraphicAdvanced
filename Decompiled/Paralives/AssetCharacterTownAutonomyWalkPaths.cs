using System;
using UnityEngine;

[Serializable]
public class AssetCharacterTownAutonomyWalkPaths
{
	public Vector3 From;

	public ulong FromWaypoint;

	public Vector3 To;

	public ulong ToWaypoint;

	public float Progress;

	public float ProgressStart;

	public float ProgressTarget = 1f;

	public float TotalPathfindingPathDistance;
}
