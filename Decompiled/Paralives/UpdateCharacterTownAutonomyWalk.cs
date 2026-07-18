using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterTownAutonomyWalk : ParaSystemBase
{
	public static List<GameObject> _tempGizmos = new List<GameObject>();

	public override void Update()
	{
		Autonomy autonomySetting = Settings.Get<Autonomy>();
		if (ParaTime.IsPaused || CharacterManager.Instance.Characters.Count == 0 || !autonomySetting.EnableTownAutonomy || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro || !SavedGameManager.Instance.IsGameLoaded || PathfindingManager.Instance.CurrentNavMeshState != PathfindingManager.NavMeshState.Idle || PathfindingManager.Instance.IsDirty)
		{
			return;
		}
		foreach (AssetCharacter allNPC in CharacterManager.Instance.GetAllNPCs())
		{
			AssetCharacter character = allNPC;
			AssetCharacterData characterData = character.Data;
			if (characterData.IsDeadOrTakenAway || character.IsDummy || character.DoNotLoadVisual || characterData.CurrentTownAutonomyRule == 0L || characterData.CurrentTownAutonomyWalkPath.Count == 0)
			{
				continue;
			}
			SocialGroup socialGroup = character.SocialGroup;
			if (socialGroup != null && socialGroup.CharactersInGroup.Count > 1)
			{
				continue;
			}
			if (LoggerData.CharacterFilter.Contains(character.Data.FullName))
			{
				foreach (GameObject tempGizmo in _tempGizmos)
				{
					Object.Destroy(tempGizmo);
				}
				_tempGizmos.Clear();
				TownWaypointManager.Instance.DrawCharacternAutonomyWalkPaths(character);
			}
			float num = autonomySetting.TownAutonomyWalkSpeed;
			TownAutonomyRule ruleData = autonomySetting.GetTownAutonomyRuleByGUID(characterData.CurrentTownAutonomyRule);
			if (ruleData != null && ruleData.MakesNPCGoFast)
			{
				num *= autonomySetting.TownAutonomyWalkSpeedFastMultiplier;
			}
			AssetCharacterTownAutonomyWalkPaths currentSegment = characterData.CurrentTownAutonomyWalkPath[0];
			if (characterData.WasLoadedLastFrame != character.IsVisualLoaded)
			{
				characterData.WasLoadedLastFrame = character.IsVisualLoaded;
				if (!character.IsVisualLoaded)
				{
					Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, $"Character visual unloaded during Town Autonomy Walk, setting position at progress {currentSegment.Progress} between {currentSegment.FromWaypoint} and {currentSegment.ToWaypoint}", "Update", 103, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
					characterData.Position = Vector3.Lerp(currentSegment.From, currentSegment.To, currentSegment.Progress);
				}
				else
				{
					Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, "Character visual loaded during Town Autonomy Walk, injecting pathfinding", "Update", 108, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
					InjectPathfinding();
				}
			}
			bool flag = false;
			if (character.IsVisualLoaded)
			{
				CalculateProgressOnPathFindingData(character);
				if (characterData.CurrentInteractionsInQueue.Count == 0)
				{
					Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, "Character lost pathfinding during Town Autonomy Walk, re-injecting pathfinding", "Update", 121, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
					InjectPathfinding();
				}
			}
			else
			{
				Vector3 vector = Vector3.Lerp(currentSegment.From, currentSegment.To, currentSegment.ProgressTarget);
				characterData.Position.y = vector.y;
				if (characterData.CurrentTownAutonomyWalkPath.Count == 1 && ruleData.SlowAtLastWaypoint)
				{
					num *= autonomySetting.TownAutonomyWalkSpeedSlowMultiplier;
				}
				if (Vector3.Distance(characterData.Position, vector) <= 0.1f)
				{
					characterData.Position = vector;
					characterData.CurrentTownAutonomyWalkPath.RemoveAt(0);
					if (characterData.CurrentTownAutonomyWalkPath.Count == 0)
					{
						flag = true;
					}
				}
				else
				{
					Vector3 vector2 = (currentSegment.To - currentSegment.From).normalized * Time.deltaTime * num;
					float num2 = Vector3.Distance(characterData.Position + vector2, currentSegment.From) / Vector3.Distance(currentSegment.From, currentSegment.To);
					bool flag2 = num2 >= currentSegment.ProgressTarget;
					Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, $"From: {currentSegment.From} -> To: {currentSegment.To} moving towards waypoint: {currentSegment.ToWaypoint} - from:{currentSegment.FromWaypoint} - currentPos:{characterData.Position} - targetPos:{vector} - progress: {currentSegment.Progress} to {num2} (target:{currentSegment.ProgressTarget}) - movement:{vector2} - isStepDone:{flag2}", "Update", 146, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
					if (float.IsNaN(characterData.Position.x) || float.IsNaN(characterData.Position.y) || float.IsNaN(character.Data.Position.z))
					{
						characterData.Position = currentSegment.From;
					}
					if (flag2)
					{
						characterData.Position = vector;
						characterData.CurrentTownAutonomyWalkPath.RemoveAt(0);
						if (characterData.CurrentTownAutonomyWalkPath.Count == 0)
						{
							flag = true;
						}
					}
					else
					{
						characterData.Position += vector2;
						currentSegment.Progress = num2;
					}
				}
			}
			if (flag)
			{
				AutonomyManager.Instance.SetTownAutonomyWalkDone(character);
			}
			CheckIfImpostorStatusOfTargetLotChanged();
			void CheckIfImpostorStatusOfTargetLotChanged()
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(characterData.CurrentTownAutonomyTargetLot);
				if (lotByGUID != null)
				{
					bool flag3 = lotByGUID.ImpostorObject != null;
					if (flag3 != characterData.CurrentTownAutonomyTargetsAnImpostor)
					{
						characterData.CurrentTownAutonomyTargetsAnImpostor = flag3;
						Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, "Target lot impostor status changed, resetting pathfinding", "Update", 180, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
						Vector3 pointToPathfindToForLot = AutonomyManager.Instance.GetPointToPathfindToForLot(character, characterData.CurrentTownAutonomyTargetLot, ruleData.TargetLotFrontSegment);
						List<TownWaypoint> waypoints = TownWaypointManager.Instance.FindPath(characterData.Position, pointToPathfindToForLot);
						characterData.CurrentTownAutonomyWalkPath = AutonomyManager.Instance.GetPath(waypoints, characterData.Position, pointToPathfindToForLot);
						InjectPathfinding();
					}
				}
			}
			void InjectPathfinding()
			{
				TownWaypoint waypointByGUID = TownWaypointManager.Instance.GetWaypointByGUID(currentSegment.FromWaypoint);
				TownWaypoint waypointByGUID2 = TownWaypointManager.Instance.GetWaypointByGUID(currentSegment.ToWaypoint);
				Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, "Injecting Town Autonomy Walk Pathfinding from waypoint " + (waypointByGUID?.name ?? currentSegment.From.ToString()) + " to " + (waypointByGUID2?.name ?? currentSegment.To.ToString()), "Update", 58, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
				if (character.Data.TownAutonomyWalkStuckTries > 2)
				{
					character.Data.Position = TownWaypointManager.Instance.GetClosestWaypointToPosition(character.Data.Position).transform.position;
					CharacterManager.Instance.ResetTownAutonomy(character);
					Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, "Stuck for more than 2 tries, warping to nearest waypoint and resetting town autonomy...", "Update", 64, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
					character.Data.TownAutonomyWalkStuckTries = 0;
				}
				else
				{
					PathfindingManager.Instance.Unstuck(character);
					InteractionManager.Instance.InjectInteraction(character, new InteractionToInject
					{
						InjectedInteraction = autonomySetting.TownAutonomyWalkInteraction,
						InjectToFirstCharacterOnly = true,
						Priority = InjectionPriority.CancelAllActions
					}, null, isIdleAutonomous: false, isForcedAutonomous: false, 0uL, 0uL);
					ulong currentInteractionGUID = 0uL;
					foreach (AssetCharacterDataInteraction item in characterData.CurrentInteractionsInQueue)
					{
						currentInteractionGUID = item.GUID;
					}
					(TownWaypointManager.GeneratePathfindingDataFromCachedPathResult, string) tuple = TownWaypointManager.Instance.GeneratePathfindingDataFromCachedPathForCharacter(character, currentInteractionGUID, characterData.CurrentTownAutonomyWalkPath, Option<float>.None);
					if (tuple.Item1 != TownWaypointManager.GeneratePathfindingDataFromCachedPathResult.Success)
					{
						Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, $"Generate path failed because {tuple.Item1} - {tuple.Item2} (Was stuck for {character.Data.TownAutonomyWalkStuckTries} tries)", "Update", 85, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
						ulong characterHouseholdGUID = character.Household?.GUID ?? 0;
						AutonomyManager.Instance.InjectTownAutonomyToCharacter(character, ruleData.GUID, character.Data.CurrentTownAutonomyTargetLot, characterHouseholdGUID, onlyDoInjection: false, forceUseFrontSegment: true);
						character.Data.TownAutonomyWalkStuckTries++;
					}
					else
					{
						character.Data.TownAutonomyWalkStuckTries = 0;
					}
				}
			}
		}
	}

	private void CalculateProgressOnPathFindingData(AssetCharacter character)
	{
		CharacterPathfindingData pathfindingData = character.Data.PathfindingData;
		if (pathfindingData != null && pathfindingData.PathNodesSegments != null && pathfindingData.CurrentNodesSegmentIndex != -1 && pathfindingData.CurrentNodesSegmentIndex < pathfindingData.PathNodesSegments.Count && character.Data.CurrentTownAutonomyWalkPath.Count != 0)
		{
			bool flag = LoggerData.CharacterFilter.Contains(character.Data.FullName);
			float num = 0f;
			PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.CurrentNodesSegmentIndex];
			Vector3 vector = pathNodesSegment.StartPosition;
			if (flag)
			{
				LineRenderer lineRenderer = GizmosManager.Instance.DrawLineFromPointToVectorUp(pathNodesSegment.StartPosition, Color.yellow);
				_tempGizmos.Add(lineRenderer.gameObject);
			}
			AssetCharacterTownAutonomyWalkPaths assetCharacterTownAutonomyWalkPaths = character.Data.CurrentTownAutonomyWalkPath[0];
			for (int i = 0; i < pathfindingData.CurrentPoint; i++)
			{
				Vector3 position = pathNodesSegment.Nodes[i].Position;
				float num2 = Vector3.Distance(vector, position);
				num += num2;
				vector = position;
			}
			if (flag)
			{
				LineRenderer lineRenderer2 = GizmosManager.Instance.DrawLineFromPointToVectorUp(vector, Color.red);
				_tempGizmos.Add(lineRenderer2.gameObject);
			}
			num += Vector3.Distance(character.Data.Position, vector);
			float num3 = num / assetCharacterTownAutonomyWalkPaths.TotalPathfindingPathDistance;
			assetCharacterTownAutonomyWalkPaths.Progress = Mathf.Max(0f, num3 - assetCharacterTownAutonomyWalkPaths.ProgressStart);
			if (float.IsNaN(assetCharacterTownAutonomyWalkPaths.Progress))
			{
				assetCharacterTownAutonomyWalkPaths.Progress = assetCharacterTownAutonomyWalkPaths.ProgressTarget;
			}
			string text = ((assetCharacterTownAutonomyWalkPaths.FromWaypoint != 0L) ? ("WayPoint " + TownWaypointManager.Instance.GetWaypointByGUID(assetCharacterTownAutonomyWalkPaths.FromWaypoint)?.name) : assetCharacterTownAutonomyWalkPaths.To.ToString());
			string text2 = ((assetCharacterTownAutonomyWalkPaths.ToWaypoint != 0L) ? ("WayPoint " + TownWaypointManager.Instance.GetWaypointByGUID(assetCharacterTownAutonomyWalkPaths.ToWaypoint)?.name) : assetCharacterTownAutonomyWalkPaths.To.ToString());
			Logger<UpdateCharacterTownAutonomyWalk>.GetLogger()?.LogCharacter(character, $"Town Autonomy Walk progress from {text} and {text2} : {assetCharacterTownAutonomyWalkPaths.Progress} / {assetCharacterTownAutonomyWalkPaths.ProgressTarget}.", "CalculateProgressOnPathFindingData", 262, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterTownAutonomyWalk.cs");
		}
	}
}
