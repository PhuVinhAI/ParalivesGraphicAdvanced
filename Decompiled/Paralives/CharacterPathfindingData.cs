using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CharacterPathfindingData
{
	public enum LocomotionState
	{
		StartingTurn,
		WalkingNodes,
		FinishWalkAnimation,
		SmallStep,
		WalkWithoutEndAnimation,
		DoLastWalkCycle,
		StraightDisplacementToTarget
	}

	public enum WalkState
	{
		StartTurn,
		Walking,
		EndTurn
	}

	public enum StepSize
	{
		Normal,
		HalfStep,
		GoingUpStairs,
		GoingDownStairs
	}

	public ulong InteractionGUID;

	public List<PathNodesSegment> PathNodesSegments;

	public List<ItemObjectDoor> Doors = new List<ItemObjectDoor>();

	public List<ItemObjectDoor> DoorsToPassThrough = new List<ItemObjectDoor>();

	public List<ItemObjectDoor> DoorsToClose = new List<ItemObjectDoor>();

	public Vector3 PathStartingPosition;

	public bool CanBeCancelled;

	public bool PreGenerated;

	public Quaternion FirstNodeStartingRotation;

	public Quaternion CurrentNodeStartingRotation;

	public float CurrentAngleChange;

	public WalkState CurrentWalkState;

	public StepSize CurrentStepSize;

	public LocomotionState CurrentLocomotionState;

	public int CurrentNodesSegmentIndex = -1;

	public int CurrentPoint = -1;

	public float NodeTime;

	public Vector3 PreviousPoint;

	public float NodeStopDistanceSquared = 0.1f;

	public float MovementSmoothingDuration;

	public PathLink CurrentPathLink;

	public PathLink NextPathLink;

	public float TotalPathDistance;

	public float DEBUG_EndAnimationDistance = -1f;
}
