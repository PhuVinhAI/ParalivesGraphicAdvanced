using System.Collections.Generic;
using System.Linq;
using Animancer;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class UpdateCharacterLocomotion : ParaSystemBase
{
	public enum WhatToDo
	{
		KeepMoving,
		SwitchToEndStep,
		SwitchToHalfStep,
		SwithToLastWalkCycle,
		KeepMovingOnSameNode
	}

	public override void Update()
	{
		Actions actionSettings = Settings.Get<Actions>();
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsVisualLoaded || assetCharacter.Data.PathfindingData == null)
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			if (!(loadedCharacterVisual == null) && !CharacterManager.Instance.IsCharacterInEdition(loadedCharacterVisual.CharacterGUID))
			{
				var (currentAction, currentInteraction) = FindRunningLocomotionCurrentAction(assetCharacter.Data.CurrentInteractionsInQueue);
				if (currentAction != null)
				{
					DoLocomotionForCharacter(assetCharacter, loadedCharacterVisual, currentInteraction, currentAction, actionSettings);
				}
			}
		}
	}

	public static (CurrentAction, AssetCharacterDataInteraction) FindRunningLocomotionCurrentAction(List<AssetCharacterDataInteraction> interactions)
	{
		for (int i = 0; i < interactions.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = interactions[i];
			if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually && assetCharacterDataInteraction.CurrentActionList != null && assetCharacterDataInteraction.CurrentActionListIndex < assetCharacterDataInteraction.CurrentActionList.Count)
			{
				CurrentAction currentAction = assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex];
				if (currentAction.Data.UpdatesLocomotion)
				{
					return (currentAction, assetCharacterDataInteraction);
				}
			}
		}
		return (null, null);
	}

	private void DoLocomotionForCharacter(AssetCharacter characterAsset, CharacterVisual characterVisual, AssetCharacterDataInteraction currentInteraction, CurrentAction currentAction, Actions actionSettings)
	{
		CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
		if (pathfindingData.PathNodesSegments == null || pathfindingData.PathNodesSegments.Count == 0)
		{
			return;
		}
		if (pathfindingData.CurrentNodesSegmentIndex == -1)
		{
			pathfindingData.CurrentNodesSegmentIndex = 0;
			OnStartFirstPathNodeOfSegment(characterAsset, characterVisual, currentInteraction, currentAction);
		}
		if (currentInteraction.AnimationContainerPlayingData?.CurrentlyPlayingAnimation == null)
		{
			return;
		}
		pathfindingData.NodeTime += Time.deltaTime;
		CheckForDoor(characterAsset);
		if (!DoLocomotionTick(characterAsset, characterVisual, currentInteraction, currentAction))
		{
			return;
		}
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"End of path node {pathfindingData.CurrentPoint} of segment {pathfindingData.CurrentNodesSegmentIndex} for character {characterAsset.Data.FullName} - CurrentLocomotionState:{pathfindingData.CurrentLocomotionState}", "DoLocomotionForCharacter", 82, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		OnEndPathLink(characterAsset, characterVisual, pathfindingData, currentAction);
		OnEndPathNodeTownAutonomyWalkSegment(characterAsset, pathfindingData, pathNodesSegment);
		pathfindingData.CurrentPoint++;
		if (pathfindingData.CurrentPoint >= pathNodesSegment.Nodes.Count)
		{
			pathfindingData.CurrentNodesSegmentIndex++;
			if (pathfindingData.CurrentNodesSegmentIndex >= pathfindingData.PathNodesSegments.Count)
			{
				OnCompletedPathfinding(characterAsset, currentInteraction, currentAction);
				return;
			}
			pathfindingData.CurrentPoint = 0;
			OnStartFirstPathNodeOfSegment(characterAsset, characterVisual, currentInteraction, currentAction);
		}
		else
		{
			OnPathNodeStart(characterAsset, characterVisual, currentInteraction, currentAction);
		}
	}

	private void OnEndPathNodeTownAutonomyWalkSegment(AssetCharacter characterAsset, CharacterPathfindingData pathfindingData, PathNodesSegment currentSegment)
	{
		List<AssetCharacterTownAutonomyWalkPaths> currentTownAutonomyWalkPath = characterAsset.Data.CurrentTownAutonomyWalkPath;
		if (currentTownAutonomyWalkPath == null || currentTownAutonomyWalkPath.Count == 0)
		{
			return;
		}
		PathNode pathNode = currentSegment.Nodes[pathfindingData.CurrentPoint];
		if (pathNode != null && pathNode.IsTownAutonomyPoint)
		{
			currentTownAutonomyWalkPath.RemoveAt(0);
			if (currentTownAutonomyWalkPath.Count == 0)
			{
				AutonomyManager.Instance.SetTownAutonomyWalkDone(characterAsset);
			}
		}
	}

	private void CheckForDoor(AssetCharacter characterAsset)
	{
		CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
		if (pathfindingData == null)
		{
			return;
		}
		for (int num = pathfindingData.DoorsToClose.Count - 1; num >= 0; num--)
		{
			ItemObjectDoor itemObjectDoor = pathfindingData.DoorsToClose[num];
			if (itemObjectDoor == null || itemObjectDoor.transform == null)
			{
				pathfindingData.DoorsToClose.RemoveAt(num);
			}
			else if (characterAsset.Data.Position.DistanceXZ(itemObjectDoor.transform.position) > 1.6f)
			{
				PathfindingManager.Instance.RemoveCharacterAtDoor(characterAsset, itemObjectDoor);
				pathfindingData.DoorsToClose.RemoveAt(num);
			}
		}
		for (int num2 = pathfindingData.DoorsToPassThrough.Count - 1; num2 >= 0; num2--)
		{
			ItemObjectDoor itemObjectDoor2 = pathfindingData.DoorsToPassThrough[num2];
			if (itemObjectDoor2 == null || itemObjectDoor2.transform == null)
			{
				pathfindingData.DoorsToPassThrough.RemoveAt(num2);
			}
			else if (characterAsset.Data.Position.DistanceXZ(itemObjectDoor2.transform.position) < 0.8f)
			{
				pathfindingData.DoorsToPassThrough.RemoveAt(num2);
				pathfindingData.DoorsToClose.Add(itemObjectDoor2);
			}
		}
		for (int num3 = pathfindingData.Doors.Count - 1; num3 >= 0; num3--)
		{
			ItemObjectDoor itemObjectDoor3 = pathfindingData.Doors[num3];
			if (itemObjectDoor3 == null || itemObjectDoor3.transform == null)
			{
				pathfindingData.Doors.RemoveAt(num3);
			}
			else
			{
				float num4 = characterAsset.Data.Position.DistanceXZ(itemObjectDoor3.transform.position);
				float num5 = itemObjectDoor3.CubeTransform.LocalPosition.y;
				if (itemObjectDoor3.Item.Root.IsWallItem)
				{
					num5 -= itemObjectDoor3.CubeTransform.Size.y / 2f;
				}
				float num6 = Mathf.Abs(characterAsset.Data.Position.y - num5);
				if (num4 < 1.5f && num6 < 0.5f)
				{
					PathfindingManager.Instance.AddCharacterAtDoor(characterAsset, itemObjectDoor3);
					pathfindingData.Doors.RemoveAt(num3);
					pathfindingData.DoorsToPassThrough.Add(itemObjectDoor3);
				}
			}
		}
	}

	private static void OnStartFirstPathNodeOfSegment(AssetCharacter characterAsset, CharacterVisual characterVisual, AssetCharacterDataInteraction currentInteraction, CurrentAction currentAction)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(currentAction.ActionSettingGUID);
		CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		pathfindingData.DEBUG_EndAnimationDistance = 0f;
		pathfindingData.CanBeCancelled = true;
		pathfindingData.CurrentPoint = 0;
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"{actionByGUID.DisplayName} - UseGroundMovement:{pathNodesSegment.UseGroundMovement}, SegmentUseStartStep:{pathNodesSegment.CanUseStartStep}, SegmentUseStopStep:{pathNodesSegment.CanUseStopStep}, SegmentEndsExactlyOnNode:{pathNodesSegment.EndsExactlyOnNode}", "OnStartFirstPathNodeOfSegment", 200, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		if (pathNodesSegment.UseGroundMovement)
		{
			pathfindingData.CurrentNodeStartingRotation = characterAsset.Data.Rotation;
			pathfindingData.FirstNodeStartingRotation = characterAsset.Data.Rotation;
			pathfindingData.CurrentStepSize = CharacterPathfindingData.StepSize.Normal;
			OnPathNodeStart(characterAsset, characterVisual, currentInteraction, currentAction);
			Vector3 vector = pathNodesSegment.Nodes[0].Position - characterAsset.Data.Position;
			Vector3 normalized = vector.normalized;
			if (vector.magnitude < characterLocomotion.MinimumDistanceToUseStartTurnAnimations)
			{
				_ = vector.magnitude;
				Vector3 aproximatePositionOnPathOfDistance = PathfindingManager.GetAproximatePositionOnPathOfDistance(characterAsset.Data.Position, pathNodesSegment.Nodes, 0.5f);
				Debug.DrawLine(characterAsset.Data.Position, aproximatePositionOnPathOfDistance, new Color(1f, 0.9f, 0f));
				vector = aproximatePositionOnPathOfDistance - characterAsset.Data.Position;
				normalized = vector.normalized;
			}
			quaternion quaternion2 = quaternion.LookRotationSafe(math.normalize(new float3(normalized.x, 0f, normalized.z)), new float3(0f, 1f, 0f));
			float num = pathfindingData.CurrentNodeStartingRotation.SignedAngle(quaternion2, Vector3.right);
			if (pathfindingData.CurrentAngleChange != num)
			{
				pathfindingData.CurrentAngleChange = num;
			}
			float magnitude = vector.magnitude;
			pathNodesSegment.UseStartStep = pathNodesSegment.CanUseStartStep && magnitude >= characterLocomotion.MinimumDistanceToUseStartTurnAnimations;
			pathNodesSegment.UseStopStep = pathNodesSegment.CanUseStopStep && magnitude >= characterLocomotion.MinimumDistanceToUseEndTurnAnimations;
			bool useStartStep = pathNodesSegment.UseStartStep;
			bool useStopStep = pathNodesSegment.UseStopStep;
			if (useStartStep)
			{
				if (useStopStep)
				{
					pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.StartTurn;
					pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.StartingTurn;
				}
				else
				{
					pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.StartTurn;
					pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.StartingTurn;
				}
			}
			else if (useStopStep)
			{
				currentAction.Data.AnimationWasInited = false;
				pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
				pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.WalkingNodes;
			}
			else
			{
				currentAction.Data.AnimationWasInited = false;
				pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
				pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.WalkWithoutEndAnimation;
			}
		}
		else
		{
			pathNodesSegment.UseStartStep = false;
			pathNodesSegment.UseStopStep = false;
			pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.StraightDisplacementToTarget;
			OnPathNodeStart(characterAsset, characterVisual, currentInteraction, currentAction);
		}
	}

	private static bool DoLocomotionTick(AssetCharacter characterAsset, CharacterVisual characterVisual, AssetCharacterDataInteraction currentInteraction, CurrentAction currentAction)
	{
		CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
		AnimancerState animancerState = characterVisual.CharacterAnimator.GetAnimancerState(currentInteraction.AnimationContainerPlayingData.UniqueContainerGUID);
		bool flag = pathfindingData.CurrentLocomotionState != CharacterPathfindingData.LocomotionState.FinishWalkAnimation;
		if (animancerState == null)
		{
			if (!(characterVisual.CharacterAnimator.PreviousWalkState != null && flag))
			{
				Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"animationState == null for {currentInteraction.AnimationContainerPlayingData.UniqueContainerGUID}", "DoLocomotionTick", 292, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
				if (pathfindingData.CurrentLocomotionState == CharacterPathfindingData.LocomotionState.FinishWalkAnimation)
				{
					return true;
				}
				return false;
			}
			animancerState = characterVisual.CharacterAnimator.PreviousWalkState;
			characterVisual.CharacterAnimator.PreviousWalkState = null;
		}
		else if (flag)
		{
			characterVisual.CharacterAnimator.PreviousWalkState = animancerState;
		}
		AnimationLocomotion animationLocomotionDataByGUID = Settings.Get<Animations>().GetAnimationLocomotionDataByGUID(currentInteraction.AnimationContainerPlayingData.CurrentlyPlayingAnimation.AnimationLocomotion);
		if (animationLocomotionDataByGUID == null)
		{
			return false;
		}
		float num = animancerState.Time / animationLocomotionDataByGUID.Reference1FullCycleDuration % 1f;
		int walkCycleCount = Mathf.FloorToInt(animancerState.Duration / animationLocomotionDataByGUID.Reference1FullCycleDuration);
		return pathfindingData.CurrentLocomotionState switch
		{
			CharacterPathfindingData.LocomotionState.StartingTurn => DoStartingTurn(characterAsset, currentAction, pathfindingData, currentInteraction.AnimationContainerPlayingData, num), 
			CharacterPathfindingData.LocomotionState.WalkingNodes => DoWalkingNodes(characterAsset, currentAction, pathfindingData, currentInteraction.AnimationContainerPlayingData, animancerState, num, walkCycleCount), 
			CharacterPathfindingData.LocomotionState.WalkWithoutEndAnimation => DoWalkingWithoutEndAnimation(characterAsset, currentAction, pathfindingData, currentInteraction.AnimationContainerPlayingData, animancerState), 
			CharacterPathfindingData.LocomotionState.DoLastWalkCycle => DoLastWalkCycle(characterAsset, currentAction, pathfindingData, currentInteraction.AnimationContainerPlayingData, num, walkCycleCount), 
			CharacterPathfindingData.LocomotionState.FinishWalkAnimation => DoFinishWalkAnimation(characterAsset, currentAction, pathfindingData, currentInteraction.AnimationContainerPlayingData, num), 
			CharacterPathfindingData.LocomotionState.StraightDisplacementToTarget => DoStraightDisplacementToTarget(characterAsset, currentAction, pathfindingData, currentInteraction.AnimationContainerPlayingData, animancerState, num), 
			_ => false, 
		};
	}

	private static void OnPathNodeStart(AssetCharacter characterAsset, CharacterVisual characterVisual, AssetCharacterDataInteraction currentInteraction, CurrentAction currentAction)
	{
		CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		PathNode pathNode = pathNodesSegment.Nodes[pathfindingData.CurrentPoint];
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion(string.Format("at path point index {0} with state {1} at position ({2},{3},{4}) and TargetRotation:{5}", pathfindingData.CurrentPoint, pathfindingData.CurrentLocomotionState, pathNode.Position.x, pathNode.Position.y, pathNode.Position.z, pathNode.TargetRotation.IsSome(out var value) ? value.ToString() : "None"), "OnPathNodeStart", 342, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		if (pathfindingData.CurrentPoint >= pathNodesSegment.Nodes.Count - 1 && pathNodesSegment.EndsExactlyOnNode)
		{
			pathfindingData.NodeStopDistanceSquared = 0f;
		}
		else
		{
			pathfindingData.NodeStopDistanceSquared = characterLocomotion.DistanceToNextPoint * characterLocomotion.DistanceToNextPoint;
		}
		Vector3 position = pathNode.Position;
		float num = Vector3.SqrMagnitude(characterAsset.Data.Position - position);
		pathfindingData.MovementSmoothingDuration = characterLocomotion.SmoothDuration;
		float num2 = characterLocomotion.DistanceToSmooth * characterLocomotion.DistanceToSmooth;
		float num3 = num - pathfindingData.NodeStopDistanceSquared;
		if (num3 < num2)
		{
			pathfindingData.MovementSmoothingDuration = Mathf.Lerp(0f, pathfindingData.MovementSmoothingDuration, num3 / num2);
		}
		pathfindingData.NodeTime = 0f;
		pathfindingData.CurrentNodeStartingRotation = characterAsset.Data.Rotation;
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"target:({position.x},{position.y},{position.z}) distance:{num} - NodeStopDistanceSquared:{pathfindingData.NodeStopDistanceSquared}, MovementSmoothingDuration:{pathfindingData.MovementSmoothingDuration}", "OnPathNodeStart", 361, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		if (pathfindingData.CurrentPoint == 0)
		{
			pathfindingData.PreviousPoint = characterAsset.Data.Position;
		}
		else
		{
			pathfindingData.PreviousPoint = pathNodesSegment.Nodes[pathfindingData.CurrentPoint - 1].Position;
		}
		switch (pathNode.Link.NavMeshLinkType)
		{
		case NavMeshLinkType.Stairs:
			pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
			if (pathfindingData.PreviousPoint.y > position.y)
			{
				pathfindingData.CurrentStepSize = CharacterPathfindingData.StepSize.GoingDownStairs;
			}
			else
			{
				pathfindingData.CurrentStepSize = CharacterPathfindingData.StepSize.GoingUpStairs;
			}
			currentAction.Data.AnimationWasInited = false;
			pathfindingData.CanBeCancelled = false;
			break;
		case NavMeshLinkType.Door:
			pathfindingData.CanBeCancelled = false;
			break;
		case NavMeshLinkType.WalkSpecial:
			pathfindingData.CanBeCancelled = false;
			break;
		}
		pathfindingData.CurrentPathLink = pathNode.Link;
		if (pathfindingData.CurrentPoint >= pathNodesSegment.Nodes.Count - 1)
		{
			if (pathfindingData.CurrentNodesSegmentIndex + 1 < pathfindingData.PathNodesSegments.Count)
			{
				pathfindingData.NextPathLink = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex + 1].Nodes[0].Link;
			}
			else
			{
				pathfindingData.NextPathLink = null;
			}
		}
		else
		{
			pathfindingData.NextPathLink = pathNodesSegment.Nodes[pathfindingData.CurrentPoint + 1].Link;
		}
		if (pathNode.ForceUncancellable)
		{
			pathfindingData.CanBeCancelled = false;
		}
		if (pathNode.ForceUseLastAnimationT)
		{
			AnimancerState animancerState = characterVisual.CharacterAnimator.GetAnimancerState(currentInteraction.AnimationContainerPlayingData.UniqueContainerGUID);
			if (animancerState != null)
			{
				currentAction.Data.NextAnimationForcedStartTime = animancerState.NormalizedTime;
			}
			currentAction.Data.AnimationWasInited = false;
		}
	}

	private static bool DoStartingTurn(AssetCharacter characterAsset, CurrentAction currentAction, CharacterPathfindingData pathfindingData, AnimationContainerPlayingData animationContainerPlayingData, float animationTime)
	{
		AnimationUnit currentlyPlayingAnimation = animationContainerPlayingData.CurrentlyPlayingAnimation;
		AnimationLocomotion animationLocomotionDataByGUID = Settings.Get<Animations>().GetAnimationLocomotionDataByGUID(currentlyPlayingAnimation.AnimationLocomotion);
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		Vector3 position = pathNodesSegment.Nodes[pathfindingData.CurrentPoint].Position;
		if (animationLocomotionDataByGUID == null)
		{
			return false;
		}
		bool flag = false;
		if (animationTime < animationLocomotionDataByGUID.TranslationStartTime)
		{
			Debug.DrawLine(characterAsset.Data.Position, characterAsset.Data.Position + Vector3.up, Color.red);
		}
		else
		{
			float num = Mathf.Min(0.04f, animationLocomotionDataByGUID.BeginLocomotionRotationDuration - animationLocomotionDataByGUID.TranslationStartTime);
			if (animationTime < animationLocomotionDataByGUID.TranslationStartTime + num)
			{
				Debug.DrawLine(characterAsset.Data.Position, characterAsset.Data.Position + Vector3.up, Color.yellow);
				float t = (animationTime - animationLocomotionDataByGUID.TranslationStartTime) / num;
				Vector3 groundMovement = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, position);
				groundMovement = Vector3.Lerp(Vector3.zero, groundMovement, Mathf.SmoothStep(0f, 1f, t));
				flag = TryMoveCharacterOnGround(characterAsset, groundMovement, position, pathfindingData.NodeStopDistanceSquared);
			}
			else
			{
				Debug.DrawLine(characterAsset.Data.Position, characterAsset.Data.Position + Vector3.up, Color.green);
				Vector3 groundMovement2 = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, position);
				flag = TryMoveCharacterOnGround(characterAsset, groundMovement2, position, pathfindingData.NodeStopDistanceSquared);
			}
		}
		if (animationLocomotionDataByGUID.RotationStartTime == 0f)
		{
			currentAction.Data.AnimationWasInited = false;
			currentAction.Data.NextAnimationForcedStartTime = 0f;
			pathfindingData.CurrentAngleChange = 0f;
			pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
			if (pathNodesSegment.UseStopStep)
			{
				pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.WalkingNodes;
			}
			else
			{
				pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.WalkWithoutEndAnimation;
			}
		}
		else if (!(animationTime < animationLocomotionDataByGUID.RotationStartTime))
		{
			Quaternion targetRotation = GetTargetRotation(characterAsset, position);
			if (pathfindingData.CurrentPoint == 0)
			{
				float t2 = (animationTime - animationLocomotionDataByGUID.RotationStartTime) / (animationLocomotionDataByGUID.RotationEndTime - animationLocomotionDataByGUID.RotationStartTime);
				RotateCharacterOnT(characterAsset, pathfindingData.FirstNodeStartingRotation, t2, targetRotation);
			}
			else
			{
				float maxDegreesDelta = Time.deltaTime * currentlyPlayingAnimation.TranslationSpeed * 180f;
				TryRotateCharacterToward(characterAsset, maxDegreesDelta, targetRotation);
			}
		}
		bool flag2 = animationTime > animationLocomotionDataByGUID.BeginLocomotionRotationDuration || IsGoingFast();
		if (flag2)
		{
			if (pathfindingData.CurrentAngleChange != 0f)
			{
				currentAction.Data.AnimationWasInited = false;
				currentAction.Data.NextAnimationForcedStartTime = ((pathfindingData.CurrentAngleChange > 0f) ? 0.5f : 0f);
				pathfindingData.CurrentAngleChange = 0f;
			}
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"Ending StartingTurn - pathfindingData.CurrentSegmentUseStopStep:{pathNodesSegment.UseStopStep} ", "DoStartingTurn", 500, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			if (pathNodesSegment.UseStopStep)
			{
				pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.WalkingNodes;
			}
			else
			{
				pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.WalkWithoutEndAnimation;
			}
			pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
			pathfindingData.CurrentStepSize = CharacterPathfindingData.StepSize.Normal;
			pathfindingData.MovementSmoothingDuration = 0f;
		}
		if (pathfindingData.CurrentPoint == pathNodesSegment.Nodes.Count - 1)
		{
			return flag2 && flag;
		}
		return flag;
	}

	private static bool DoWalkingNodes(AssetCharacter characterAsset, CurrentAction currentAction, CharacterPathfindingData pathfindingData, AnimationContainerPlayingData animationContainerPlayingData, AnimancerState animationState, float normalizedAnimationTime, int walkCycleCount)
	{
		AnimationUnit currentlyPlayingAnimation = animationContainerPlayingData.CurrentlyPlayingAnimation;
		if (currentAction.Data.AnimationWasInited)
		{
			currentAction.Data.NextAnimationForcedStartTime = 0f;
		}
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		PathNode pathNode = pathNodesSegment.Nodes[pathfindingData.CurrentPoint];
		float num = 1f;
		if (pathfindingData.MovementSmoothingDuration > 0f)
		{
			num = pathfindingData.NodeTime / pathfindingData.MovementSmoothingDuration;
		}
		Vector3 vector = pathNode.Position;
		if (num < 1f)
		{
			vector = Vector3.Lerp(pathfindingData.PreviousPoint, vector, num);
		}
		Quaternion targetRotation = GetTargetRotation(characterAsset, pathNode.Position);
		RotateCharacterOnT(characterAsset, pathfindingData.CurrentNodeStartingRotation, num, targetRotation);
		Vector3 position = pathNodesSegment.Nodes[pathNodesSegment.Nodes.Count - 1].Position;
		float distanceToTarget = Vector3.Distance(position, characterAsset.Data.Position);
		float endingTurnAngle = GetEndingTurnAngle(pathNodesSegment);
		AnimationUnit animationByGUID = Settings.Get<Animations>().GetAnimationByGUID(animationContainerPlayingData.RootAnimationUnitGUID);
		AnimationUnit animationUnit = AnimationManager.Instance.NavigateLocomotionAnimationLeaf(animationByGUID, characterAsset.GUID, endingTurnAngle, 2, 0);
		AnimationLocomotion animationLocomotionDataByGUID = Settings.Get<Animations>().GetAnimationLocomotionDataByGUID(animationUnit.AnimationLocomotion);
		AnimationClip animation = AssetManager.Instance.GetAnimation(animationUnit.AnimationAsset);
		float num2 = animationLocomotionDataByGUID.TranslationEndTime * animationUnit.TranslationSpeed * animation.length;
		bool endsOnRightFeet = endingTurnAngle >= 0f;
		pathfindingData.DEBUG_EndAnimationDistance = num2;
		WhatToDo nextWalkingStep = GetNextWalkingStep(num2, currentlyPlayingAnimation.TranslationSpeed, normalizedAnimationTime, distanceToTarget, 14f / 15f, endsOnRightFeet, animationState.EffectiveSpeed, Time.deltaTime, animationLocomotionDataByGUID.FirstStepDownTime);
		switch (nextWalkingStep)
		{
		case WhatToDo.KeepMoving:
		{
			Vector3 groundMovement2 = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, vector);
			return TryMoveCharacterOnGround(characterAsset, groundMovement2, pathNode.Position, pathfindingData.NodeStopDistanceSquared);
		}
		case WhatToDo.KeepMovingOnSameNode:
		{
			Vector3 groundMovement = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, position);
			TryMoveCharacterOnGround(characterAsset, groundMovement, pathNode.Position, pathfindingData.NodeStopDistanceSquared);
			return false;
		}
		case WhatToDo.SwitchToEndStep:
		{
			float startTime = WalkAnimationTimeToEndWalkTime(normalizedAnimationTime, animationLocomotionDataByGUID.FirstStepDownTime, endsOnRightFeet, walkCycleCount, animationLocomotionDataByGUID.FirstStepDownTime);
			ChangeState(nextWalkingStep, characterAsset, pathfindingData, currentAction, endingTurnAngle, startTime);
			return false;
		}
		case WhatToDo.SwithToLastWalkCycle:
			ChangeState(nextWalkingStep, characterAsset, pathfindingData, currentAction, endingTurnAngle, normalizedAnimationTime);
			return false;
		default:
			ChangeState(WhatToDo.SwitchToHalfStep, characterAsset, pathfindingData, currentAction, endingTurnAngle, normalizedAnimationTime);
			return false;
		}
	}

	private static bool RotateCharacterOnT(AssetCharacter characterAsset, Quaternion startRotation, float t, Quaternion targetRotation)
	{
		if (t < 1f)
		{
			characterAsset.Data.Rotation = Quaternion.Lerp(startRotation, targetRotation, t);
			return false;
		}
		characterAsset.Data.Rotation = targetRotation;
		return true;
	}

	private static bool TryRotateCharacterToward(AssetCharacter characterAsset, float maxDegreesDelta, Quaternion targetRotation)
	{
		float num = Quaternion.Angle(characterAsset.Data.Rotation, targetRotation);
		if (num == 0f)
		{
			return true;
		}
		float num2 = Mathf.Min(1f, maxDegreesDelta / num);
		characterAsset.Data.Rotation = Quaternion.SlerpUnclamped(characterAsset.Data.Rotation, targetRotation, num2);
		return num2 >= 1f;
	}

	public static float GetEndingTurnAngle(PathNodesSegment pathNodesSegment)
	{
		if (pathNodesSegment.Nodes.Count == 0)
		{
			return 0f;
		}
		Vector3 vector = pathNodesSegment.StartPosition;
		if (pathNodesSegment.Nodes.Count > 1)
		{
			vector = pathNodesSegment.Nodes[pathNodesSegment.Nodes.Count - 2].Position;
		}
		PathNode pathNode = pathNodesSegment.Nodes[pathNodesSegment.Nodes.Count - 1];
		if (!pathNode.TargetRotation.IsSome(out var value))
		{
			return 0f;
		}
		Vector3 normalized = (pathNode.Position - vector).normalized;
		Vector3 to = Quaternion.Euler(0f, value, 0f) * Vector3.forward;
		return Vector3.SignedAngle(normalized, to, Vector3.up);
	}

	private static bool DoLastWalkCycle(AssetCharacter characterAsset, CurrentAction currentAction, CharacterPathfindingData pathfindingData, AnimationContainerPlayingData animationContainerPlayingData, float normalizedAnimationTime, int walkCycleCount)
	{
		currentAction.Data.NextAnimationForcedStartTime = 0f;
		AnimationUnit currentlyPlayingAnimation = animationContainerPlayingData.CurrentlyPlayingAnimation;
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		PathNode pathNode = pathNodesSegment.Nodes[pathfindingData.CurrentPoint];
		float num = 1f;
		if (pathfindingData.MovementSmoothingDuration > 0f)
		{
			num = pathfindingData.NodeTime / pathfindingData.MovementSmoothingDuration;
		}
		Vector3 vector = pathNode.Position;
		if (num < 1f)
		{
			vector = Vector3.Lerp(pathfindingData.PreviousPoint, vector, num);
		}
		Quaternion targetRotation = GetTargetRotation(characterAsset, pathNode.Position);
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"<color=#77aa99> - Translation</color> -  smoothingT:{num}, MovementSmoothingDuration:{pathfindingData.MovementSmoothingDuration}, ", "DoLastWalkCycle", 652, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		RotateCharacterOnT(characterAsset, pathfindingData.CurrentNodeStartingRotation, num, targetRotation);
		Vector3 position = pathNodesSegment.Nodes[pathNodesSegment.Nodes.Count - 1].Position;
		float num2 = Vector3.Distance(position, characterAsset.Data.Position);
		float endingTurnAngle = GetEndingTurnAngle(pathNodesSegment);
		AnimationUnit animationByGUID = Settings.Get<Animations>().GetAnimationByGUID(animationContainerPlayingData.RootAnimationUnitGUID);
		AnimationUnit animationUnit = AnimationManager.Instance.NavigateLocomotionAnimationLeaf(animationByGUID, characterAsset.GUID, endingTurnAngle, 2, (int)pathfindingData.CurrentStepSize);
		AnimationLocomotion animationLocomotionDataByGUID = Settings.Get<Animations>().GetAnimationLocomotionDataByGUID(animationUnit.AnimationLocomotion);
		AnimationClip animation = AssetManager.Instance.GetAnimation(animationUnit.AnimationAsset);
		float num3 = animationLocomotionDataByGUID.TranslationEndTime * currentlyPlayingAnimation.TranslationSpeed * animation.length;
		bool flag = endingTurnAngle >= 0f;
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"Distance : {num2} <= {num3}? EndingOnRightFeet:{flag}, animationTime:{normalizedAnimationTime}", "DoLastWalkCycle", 670, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		if (ShouldChangeToEndAnimation(normalizedAnimationTime, num2, num3, flag, animationLocomotionDataByGUID.FirstStepDownTime))
		{
			Vector3 groundMovement = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, position);
			TryMoveCharacterOnGround(characterAsset, groundMovement, position, pathfindingData.NodeStopDistanceSquared);
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"Last because we are changing to EndAnimation - {groundMovement.x} (speed : {currentlyPlayingAnimation.TranslationSpeed})", "DoLastWalkCycle", 676, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			float startTime = WalkAnimationTimeToEndWalkTime(normalizedAnimationTime, animationLocomotionDataByGUID.FirstStepDownTime, flag, walkCycleCount, animationLocomotionDataByGUID.FirstStepDownTime);
			ChangeState(WhatToDo.SwitchToEndStep, characterAsset, pathfindingData, currentAction, endingTurnAngle, startTime);
			return false;
		}
		Vector3 groundMovement2 = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, vector);
		Vector3 position2 = pathNode.Position;
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"Keep doing it - {groundMovement2.x} (speed : {currentlyPlayingAnimation.TranslationSpeed})", "DoLastWalkCycle", 684, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		return TryMoveCharacterOnGround(characterAsset, groundMovement2, position2, pathfindingData.NodeStopDistanceSquared);
	}

	public static bool ShouldChangeToEndAnimation(float animationTime, float distanceToTarget, float endAnimationDistanceWalk, bool endsOnRightFeet, float feetDownNormalizedTime)
	{
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"animationTime:{animationTime}, distanceToTarget:{distanceToTarget}, endAnimationDistanceWalk:{endAnimationDistanceWalk}", "ShouldChangeToEndAnimation", 692, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		if (distanceToTarget > endAnimationDistanceWalk)
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion("False We are further than endAnimationDistance required!", "ShouldChangeToEndAnimation", 695, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return false;
		}
		if (FeetIsBeforeLanding(animationTime, endsOnRightFeet, feetDownNormalizedTime))
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion("True! Perfect! We are when the foot is going !", "ShouldChangeToEndAnimation", 700, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return true;
		}
		if (distanceToTarget < endAnimationDistanceWalk / 2f)
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion("True - There is sooo little left! Just finish it!", "ShouldChangeToEndAnimation", 705, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return true;
		}
		return false;
	}

	private static float WalkAnimationTimeToEndWalkTime(float currentWalkNormalizedTime, float firstFeetDownNormalizedTime, bool endsOnRightFeet, int walkCycleCount, float feetDownNormalizedTime)
	{
		if (!endsOnRightFeet)
		{
			currentWalkNormalizedTime -= 0.5f;
		}
		if (currentWalkNormalizedTime >= 0f && currentWalkNormalizedTime < 5f / 28f)
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"Ending On feet at perfect time - currentWalkNormalizedTime: {currentWalkNormalizedTime}, firstFeetDownNormalizedTime:{firstFeetDownNormalizedTime}, t: {currentWalkNormalizedTime / feetDownNormalizedTime}", "WalkAnimationTimeToEndWalkTime", 726, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return Mathf.Lerp(0f, firstFeetDownNormalizedTime, currentWalkNormalizedTime / (5f / 28f)) / (float)walkCycleCount;
		}
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"!!!!!!!!!!!!!!!!!!WalkAnimationTimeToEndWalkTime middle to left foot forwardTodo do at {currentWalkNormalizedTime}", "WalkAnimationTimeToEndWalkTime", 731, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		return 0f;
	}

	private static bool FeetIsBeforeLanding(float walkAnimationNormalizedTime, bool endsOnRightFeet, float feetDownNormalizedTime)
	{
		if (!endsOnRightFeet)
		{
			walkAnimationNormalizedTime -= 0.5f;
		}
		if (walkAnimationNormalizedTime >= 0f)
		{
			return walkAnimationNormalizedTime < 5f / 28f;
		}
		return false;
	}

	private static void ChangeState(WhatToDo output, AssetCharacter character, CharacterPathfindingData pathfindingData, CurrentAction currentAction, float angleChange, float startTime)
	{
		switch (output)
		{
		case WhatToDo.SwitchToEndStep:
			pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.FinishWalkAnimation;
			pathfindingData.CurrentNodeStartingRotation = character.Data.Rotation;
			currentAction.Data.AnimationWasInited = false;
			currentAction.Data.NextAnimationForcedStartTime = startTime;
			currentAction.Data.NextAnimationForcedBlendTime = 0.05f;
			pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.EndTurn;
			pathfindingData.CurrentAngleChange = angleChange;
			break;
		case WhatToDo.SwitchToHalfStep:
			pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.DoLastWalkCycle;
			pathfindingData.CurrentNodeStartingRotation = character.Data.Rotation;
			currentAction.Data.AnimationWasInited = false;
			currentAction.Data.NextAnimationForcedStartTime = startTime;
			pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
			pathfindingData.CurrentStepSize = CharacterPathfindingData.StepSize.HalfStep;
			pathfindingData.CurrentAngleChange = angleChange;
			break;
		case WhatToDo.SwithToLastWalkCycle:
			pathfindingData.CurrentLocomotionState = CharacterPathfindingData.LocomotionState.DoLastWalkCycle;
			pathfindingData.CurrentNodeStartingRotation = character.Data.Rotation;
			currentAction.Data.AnimationWasInited = false;
			currentAction.Data.NextAnimationForcedStartTime = startTime;
			pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
			pathfindingData.CurrentStepSize = CharacterPathfindingData.StepSize.Normal;
			pathfindingData.CurrentAngleChange = angleChange;
			break;
		}
	}

	public static float GetCycleAtAnimationEnd(float distanceToWalk, float currentWalkNormalizedTime, float distanceByWalk, float walkDuration)
	{
		if (distanceToWalk < 0f)
		{
			return currentWalkNormalizedTime;
		}
		float num = (distanceToWalk / distanceByWalk / walkDuration + currentWalkNormalizedTime + 1f) % 1f;
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"distanceToWalk:{distanceToWalk}, currentWalkNormalizedTime:{currentWalkNormalizedTime}, distanceByWalk:{distanceByWalk}, walkDuration:{walkDuration}, => cycleAtAnimationEnd:{num}", "GetCycleAtAnimationEnd", 795, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		return num;
	}

	public static WhatToDo GetNextWalkingStep(float distanceRequiredForEndAnimation, float distanceByWalk, float currentWalkNormalizedTime, float distanceToTarget, float walkDuration, bool endsOnRightFeet, float currentWalkAnimationSpeed, float deltaTime, float feetDownNormalizedTime)
	{
		float num = distanceByWalk / 2f;
		float num2 = 0.1f;
		float num3 = distanceToTarget - distanceRequiredForEndAnimation;
		if (num3 >= distanceByWalk)
		{
			return WhatToDo.KeepMoving;
		}
		float cycleAtAnimationEnd = GetCycleAtAnimationEnd(num3, currentWalkNormalizedTime, distanceByWalk, walkDuration);
		float num4 = 2f * deltaTime;
		if (FeetIsBeforeLanding(cycleAtAnimationEnd, endsOnRightFeet, feetDownNormalizedTime))
		{
			return WhatToDo.SwithToLastWalkCycle;
		}
		float num5 = distanceToTarget - distanceRequiredForEndAnimation / 2f;
		float cycleAtAnimationEnd2 = GetCycleAtAnimationEnd(num5, currentWalkNormalizedTime, num, walkDuration);
		float cycleAtAnimationEnd3 = GetCycleAtAnimationEnd(num5 - num4 * distanceByWalk, currentWalkNormalizedTime + num4 * currentWalkAnimationSpeed, num, walkDuration);
		string text = (endsOnRightFeet ? "Right" : "Left");
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"Waiting for perfect half step on {text} feet - cycleAtAnimationEndHalfStep: {cycleAtAnimationEnd2}, nextFrameCycle:{cycleAtAnimationEnd3} distance:{num5}/{num}", "GetNextWalkingStep", 830, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		if (num5 > num + 0.1f)
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"We are further than a halfwalk - distanceBeforeEndHalfWalkAnimation:{num5}, distanceByHalfWalk:{num}", "GetNextWalkingStep", 833, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return WhatToDo.KeepMoving;
		}
		if (num3 <= (0f - num2) / 2f)
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"We are too close, let's just finish it - distanceBeforeEndAnimation:{num3}, feetLandingDistance:{num2}\t", "GetNextWalkingStep", 838, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return WhatToDo.SwitchToHalfStep;
		}
		if (FeetIsBeforeLanding(cycleAtAnimationEnd2, endsOnRightFeet, feetDownNormalizedTime) && !FeetIsBeforeLanding(cycleAtAnimationEnd3, endsOnRightFeet, feetDownNormalizedTime))
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion("Next frame is going to not be landing anymore. Perfect Frame !", "GetNextWalkingStep", 845, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return WhatToDo.SwitchToHalfStep;
		}
		return WhatToDo.KeepMoving;
	}

	private static bool DoWalkingWithoutEndAnimation(AssetCharacter characterAsset, CurrentAction currentAction, CharacterPathfindingData pathfindingData, AnimationContainerPlayingData animationContainerPlayingData, AnimancerState animationState)
	{
		AnimationUnit currentlyPlayingAnimation = animationContainerPlayingData.CurrentlyPlayingAnimation;
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		PathNode pathNode = pathNodesSegment.Nodes[pathfindingData.CurrentPoint];
		Vector3 position = pathNode.Position;
		Vector3 vector = position;
		if (currentAction.Data.AnimationWasInited)
		{
			currentAction.Data.NextAnimationForcedStartTime = 0f;
		}
		if (pathfindingData.MovementSmoothingDuration > 0f)
		{
			pathfindingData.MovementSmoothingDuration -= Time.deltaTime * currentlyPlayingAnimation.TranslationSpeed;
			vector = Vector3.Lerp(pathfindingData.PreviousPoint, position, 1f - pathfindingData.MovementSmoothingDuration);
		}
		Debug.DrawLine(characterAsset.Data.Position + Vector3.up, vector, Color.yellow);
		Vector3 groundMovement = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, vector);
		bool flag = TryMoveCharacterOnGround(characterAsset, groundMovement, position, pathfindingData.NodeStopDistanceSquared);
		bool num = pathfindingData.CurrentPoint == pathNodesSegment.Nodes.Count - 1;
		float num2 = Vector3.Distance(characterAsset.Data.Position, pathNodesSegment.Nodes[pathNodesSegment.Nodes.Count - 1].Position);
		float value;
		Quaternion targetRotation = ((!num || !pathNode.TargetRotation.IsSome(out value) || !(num2 < 0.25f)) ? GetTargetRotation(characterAsset, vector) : Quaternion.Euler(0f, value, 0f));
		float maxDegreesDelta = Time.deltaTime * currentlyPlayingAnimation.TranslationSpeed * 180f;
		bool flag2 = TryRotateCharacterToward(characterAsset, maxDegreesDelta, targetRotation);
		if (num)
		{
			return flag2 && flag;
		}
		return flag;
	}

	private static bool DoFinishWalkAnimation(AssetCharacter characterAsset, CurrentAction currentAction, CharacterPathfindingData pathfindingData, AnimationContainerPlayingData animationContainerPlayingData, float animationTime)
	{
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"<color=#aa77aa>AnimationTime:{animationTime}</color>", "DoFinishWalkAnimation", 899, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		if (float.IsNaN(animationTime))
		{
			animationTime = 1f;
		}
		PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
		PathNode pathNode = pathNodesSegment.Nodes[pathfindingData.CurrentPoint];
		AnimationUnit currentlyPlayingAnimation = animationContainerPlayingData.CurrentlyPlayingAnimation;
		AnimationLocomotion animationLocomotionDataByGUID = Settings.Get<Animations>().GetAnimationLocomotionDataByGUID(currentlyPlayingAnimation.AnimationLocomotion);
		currentAction.Data.NextAnimationForcedBlendTime = -1f;
		if (pathNode.TargetRotation.IsSome(out var value))
		{
			float num = (animationTime - animationLocomotionDataByGUID.RotationStartTime) / (animationLocomotionDataByGUID.RotationEndTime - animationLocomotionDataByGUID.RotationStartTime);
			if (float.IsNaN(num))
			{
				num = 1f;
			}
			float num2 = value;
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"<color=#77aa99> - Rotation - </color> rotationT:{num}, rotationY {pathfindingData.CurrentNodeStartingRotation.eulerAngles.y}angle => {num2}angle, currentCharacter:{characterAsset.Data.Rotation.eulerAngles.y}", "DoFinishWalkAnimation", 919, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			if (num < 1f)
			{
				Quaternion rotation = Quaternion.Euler(0f, Mathf.LerpAngle(pathfindingData.CurrentNodeStartingRotation.eulerAngles.y, num2, num), 0f);
				characterAsset.Data.Rotation = rotation;
			}
			else
			{
				characterAsset.Data.Rotation = Quaternion.Euler(0f, num2, 0f);
			}
		}
		else
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion("<color=#77aa99> - Rotation - </color> No Target Rotation", "DoFinishWalkAnimation", 937, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		}
		bool flag = false;
		Vector3 position = pathNode.Position;
		if (animationTime <= animationLocomotionDataByGUID.TranslationEndTime)
		{
			Vector3 groundMovement = GetGroundMovement(characterAsset, currentlyPlayingAnimation.TranslationSpeed, position);
			flag = TryMoveCharacterOnGround(characterAsset, groundMovement, position, pathfindingData.NodeStopDistanceSquared);
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"<color=#77aa99> - Translation - </color> {groundMovement} {flag} {characterAsset.Data.Position}", "DoFinishWalkAnimation", 947, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		}
		else
		{
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"<color=#77aa99> - Translation - </color> Vector3.Lerp({characterAsset.Data.Position}, {position},{animationTime})", "DoFinishWalkAnimation", 951, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			characterAsset.Data.Position = Vector3.Lerp(characterAsset.Data.Position, position, animationTime);
			flag = true;
		}
		if (pathfindingData.CurrentPoint == pathNodesSegment.Nodes.Count - 1)
		{
			return animationTime >= 1f && flag;
		}
		return flag;
	}

	private static bool DoStraightDisplacementToTarget(AssetCharacter characterAsset, CurrentAction currentAction, CharacterPathfindingData pathfindingData, AnimationContainerPlayingData animationContainerPlayingData, AnimancerState animationState, float animationTime)
	{
		AnimationUnit currentlyPlayingAnimation = animationContainerPlayingData.CurrentlyPlayingAnimation;
		PathNode pathNode = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex].Nodes[pathfindingData.CurrentPoint];
		Vector3 position = pathNode.Position;
		float value;
		Quaternion rotation = ((!pathNode.TargetRotation.IsSome(out value)) ? GetTargetRotation(characterAsset, position) : Quaternion.Euler(0f, value, 0f));
		characterAsset.Data.Rotation = rotation;
		Vector3 vector = (position - characterAsset.Data.Position).normalized * Time.deltaTime * currentlyPlayingAnimation.TranslationSpeed;
		if (IsGoingFast() && PassedTargetOnXZ(characterAsset.Data.Position, vector, position, pathfindingData.NodeStopDistanceSquared))
		{
			characterAsset.Data.Position = position;
			characterAsset.Data.Rotation = rotation;
			return true;
		}
		if (PassedTargetOnXYZ(characterAsset.Data.Position, position, vector, pathfindingData.NodeStopDistanceSquared))
		{
			characterAsset.Data.Position = position;
			characterAsset.Data.Rotation = rotation;
			return true;
		}
		characterAsset.Data.Position += vector;
		return false;
	}

	private void OnEndPathLink(AssetCharacter characterAsset, CharacterVisual characterVisual, CharacterPathfindingData pathfindingData, CurrentAction currentAction)
	{
		PathNode pathNode = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex].Nodes[pathfindingData.CurrentPoint];
		pathfindingData.CanBeCancelled = true;
		pathfindingData.CurrentPathLink = null;
		switch (pathNode.Link.NavMeshLinkType)
		{
		case NavMeshLinkType.Stairs:
			pathfindingData.CurrentWalkState = CharacterPathfindingData.WalkState.Walking;
			pathfindingData.CurrentStepSize = CharacterPathfindingData.StepSize.Normal;
			currentAction.Data.AnimationWasInited = false;
			break;
		case NavMeshLinkType.Walk:
		case NavMeshLinkType.Door:
		case NavMeshLinkType.Ladder:
			break;
		}
	}

	private void OnCompletedPathfinding(AssetCharacter characterAsset, AssetCharacterDataInteraction currentInteraction, CurrentAction currentAction)
	{
		PathNodesSegment pathNodesSegment = characterAsset.Data.PathfindingData.PathNodesSegments.Last();
		if (pathNodesSegment != null && pathNodesSegment.Nodes.Count > 0)
		{
			PathNode pathNode = pathNodesSegment.Nodes.Last();
			characterAsset.Data.Position = pathNode.Position;
			if (pathNode.TargetRotation.IsSome(out var value))
			{
				characterAsset.Data.Rotation = Quaternion.Euler(0f, value, 0f);
			}
		}
		currentInteraction.IsLocomotionRunning = false;
		PathfindingManager.Instance.SetCharacterPathfindingDataToNull(characterAsset);
		currentAction.Data.UpdateAnimationBasedOnCurrentAction = false;
	}

	private static Vector3 GetGroundMovement(AssetCharacter characterAsset, float characterMoveSpeed, Vector3 target)
	{
		Vector3 position = characterAsset.Data.Position;
		if (characterAsset.Data.IsOnTerrain)
		{
			float y = characterAsset.Data.Position.y;
			Vector3 vector = position + (target - position).normalized * characterMoveSpeed * Time.deltaTime;
			if (NavMesh.SamplePosition(vector, out var hit, 0.2f, -1))
			{
				vector.y = hit.position.y;
			}
			else
			{
				vector.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
			}
			if (Mathf.Approximately(y, vector.y))
			{
				Vector3 vector2 = target - position;
				vector2.y = 0f;
				Vector3 result = vector2.normalized * Time.deltaTime * characterMoveSpeed;
				result.y = y - position.y;
				return result;
			}
			return (vector - position).normalized * Time.deltaTime * characterMoveSpeed;
		}
		return (target - position).normalized * Time.deltaTime * characterMoveSpeed;
	}

	private static bool TryMoveCharacterOnGround(AssetCharacter characterAsset, Vector3 movement, Vector3 targetPosition, float stopDistanceSquared)
	{
		if (PassedTargetOnXZ(characterAsset.Data.Position, movement, targetPosition, stopDistanceSquared))
		{
			if (stopDistanceSquared == 0f)
			{
				characterAsset.Data.Position = targetPosition;
			}
			else if (Time.deltaTime > 0.1f)
			{
				characterAsset.Data.Position = targetPosition;
			}
			else
			{
				characterAsset.Data.Position += movement;
			}
			return true;
		}
		characterAsset.Data.Position += movement;
		return false;
	}

	private static Quaternion GetTargetRotation(AssetCharacter characterAsset, Vector3 target)
	{
		Vector3 vector = target - characterAsset.Data.Position;
		Quaternion result = characterAsset.Data.Rotation;
		if (vector.x != 0f && vector.z != 0f)
		{
			result = quaternion.LookRotationSafe(math.normalize(new float3(vector.x, 0f, vector.z)), new float3(0f, 1f, 0f));
		}
		return result;
	}

	public static bool PassedTargetOnXZ(Vector3 position, Vector3 movement, Vector3 target, float nodeStopDistanceSquared)
	{
		position.y = 0f;
		target.y = 0f;
		movement.y = 0f;
		Vector3 vector = position + movement - target;
		if (nodeStopDistanceSquared == 0f)
		{
			Vector3 vector2 = target - position;
			if ((vector2.x == 0f && vector2.z == 0f) || vector2.sqrMagnitude < 0.005f)
			{
				return true;
			}
			float num = Vector3.Dot(vector2.normalized, vector.normalized);
			if (num > 0f)
			{
				return true;
			}
			if ((vector.x == 0f && vector.z == 0f) || vector.sqrMagnitude <= 0.001f)
			{
				return true;
			}
			return num >= 0f;
		}
		if (vector.sqrMagnitude <= nodeStopDistanceSquared)
		{
			return true;
		}
		return Vector3.Dot((target - position).normalized, vector.normalized) >= 0f;
	}

	public static bool PassedTargetOnXYZ(Vector3 position, Vector3 nodeTarget, Vector3 movement, float nodeStopDistanceSquared)
	{
		Vector3 vector = position + movement - nodeTarget;
		if (nodeStopDistanceSquared == 0f)
		{
			Vector3 vector2 = nodeTarget - position;
			if ((vector2.x == 0f && vector2.y == 0f && vector2.z == 0f) || vector2.sqrMagnitude < 0.001f)
			{
				Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion("with 0 stop distance - positionToTarget is almost 0", "PassedTargetOnXYZ", 1165, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
				return true;
			}
			float num = Vector3.Dot(vector2.normalized, vector.normalized);
			if (num > 0f)
			{
				Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"with 0 stop distance - both vector are same direction (dot {num}) - positionToTarget:({vector2.x},{vector2.z}), targetToNewPosition:({vector.x},{vector.z}), magnitude :{vector.sqrMagnitude}", "PassedTargetOnXYZ", 1172, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
				return true;
			}
			if ((vector.x == 0f && vector.y == 0f && vector.z == 0f) || vector.sqrMagnitude <= 0.001f)
			{
				Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"with 0 stop distance - targetToNewPosition is almost 0 (dot {num}) - positionToTarget:({vector2.x},{vector2.z}), targetToNewPosition:({vector.x},{vector.z}), magnitude :{vector.sqrMagnitude}", "PassedTargetOnXYZ", 1177, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
				return true;
			}
			Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"with 0 stop distance - Else (dot {num}) - positionToTarget:({vector2.x},{vector2.z}), targetToNewPosition:({vector.x},{vector.z}), magnitude :{vector.sqrMagnitude}", "PassedTargetOnXYZ", 1182, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
			return num >= 0f;
		}
		Logger<UpdateCharacterLocomotion>.GetLogger()?.LogLocomotion($"nodeStopDistanceSquared:{nodeStopDistanceSquared}, {vector.sqrMagnitude} < {nodeStopDistanceSquared}", "PassedTargetOnXYZ", 1188, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterLocomotion.cs");
		return vector.sqrMagnitude <= nodeStopDistanceSquared;
	}

	private static bool IsGoingFast()
	{
		return Time.timeScale >= 10f;
	}
}
