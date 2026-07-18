using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;
using UnityEngine.AI;

public sealed class SocialClusterManager
{
	public struct SocialClusterCreationParameter
	{
		public SocialClustersUnit SocialClusterUnit;

		public float RequiredDistance;

		public Func<Vector3, bool> IsPositionOnNavmesh;

		public Func<(Vector3 origine, float maxDistanceXZ), (bool IsPathable, Vector3 NearestPathablePosition)> GetNearestPathablePosition;

		public Func<(Vector3 position, Vector3 socialTarget, int navmehArea), bool> CanFindPath;

		public Func<(Vector3 position, Vector3 socialTarget, int navmehArea, bool useLongPath), Option<float>> PathfindingDistanceFromTo;

		public SocialForm SocialForm;

		public SocialClusterCreationEnvironment Environment;

		public List<SocialClusterCharacter> Characters;

		public PostureScorings PostureScorings;

		public float GridDistanceBetweenPoints;

		public float GridPointDistanceVariation;

		public ulong StandingPostureGUID;

		public GaussianParameters PlacementProximityMalus;

		public float InsideOfRoomPolygonScoreBonus;

		public float RoomBlobScore;

		public SocialPlacement PreviousSocialPlacement;

		public float CanLookAtSocialTargetScore;

		public readonly float Radius => SocialForm.Radius + SocialForm.RadiusIncreasePerGroupMember * (float)Environment.GroupSize;
	}

	public struct CreationParameters(ulong[] characterGUIDs, ulong socialClusterRulesGUID, SocialClusterCreationEnvironment environment, float requiredDistance = -1f, SocialPlacement previousSocialPlacement = null)
	{
		public ulong[] CharacterGUIDs = characterGUIDs;

		public ulong SocialClusterRulesGUID = socialClusterRulesGUID;

		public SocialClusterCreationEnvironment Environment = environment;

		public float RequiredDistance = requiredDistance;

		public SocialPlacement PreviousSocialPlacement = previousSocialPlacement;
	}

	public struct SocialClusterOutput(List<SocialClusterPositionScores> candidateScored, SocialClusterCreationEnvironment environment, SocialClusterCreationParameter parameters, SocialPlacement socialPlacement)
	{
		public List<SocialClusterPositionScores> CandidateScored = candidateScored;

		public SocialClusterCreationEnvironment Environment = environment;

		public SocialClusterCreationParameter Parameters = parameters;

		public SocialPlacement SocialPlacement = socialPlacement;
	}

	private static DebugStopWatch _stopWatch = new DebugStopWatch();

	private static List<LineRenderer> _raycastLineRenderers = new List<LineRenderer>();

	public static SocialClusterOutput CreateClusterPositions(CreationParameters parameters)
	{
		List<SocialClusterCharacter> list = new List<SocialClusterCharacter>();
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		ulong[] characterGUIDs = parameters.CharacterGUIDs;
		foreach (ulong characterGuid in characterGUIDs)
		{
			AssetCharacter assetCharacter = characters.First((AssetCharacter x) => x.GUID == characterGuid);
			List<ItemIDAndSlot> characterCurrentUsedItemSlots = ItemSlotManager.Instance.GetCharacterCurrentUsedItemSlots(assetCharacter);
			list.Add(new SocialClusterCharacter
			{
				CharacterGUID = assetCharacter.GUID,
				Position = assetCharacter.Data.Position,
				LookingAngleDegree = assetCharacter.Data.Rotation.eulerAngles.y,
				IsStanding = true,
				CurrentUsedItemSlots = characterCurrentUsedItemSlots,
				CurrentPostureGUID = assetCharacter.Data.CurrentPosture,
				CarryingCharacterGUID = assetCharacter.Data.CarryingCharacterGUID,
				CarriedByCharacterGUID = assetCharacter.Data.CarriedByCharacterGUID
			});
		}
		SocialClusters socialClusters = Settings.Get<SocialClusters>();
		SocialClustersUnit socialClustersUnitByGUID = socialClusters.GetSocialClustersUnitByGUID(parameters.SocialClusterRulesGUID);
		SocialForm socialFormByGUID = socialClusters.GetSocialFormByGUID(socialClustersUnitByGUID.SocialForm);
		PostureScorings postureScorings = socialClusters.GetPostureScoringsByGUID(socialClustersUnitByGUID.PostureScorings);
		if (socialClustersUnitByGUID == null)
		{
			Debug.LogError("SocialClusterManager.GetClusterPositions : No SocialCluster found for GUID " + parameters.SocialClusterRulesGUID);
			return default(SocialClusterOutput);
		}
		if (socialFormByGUID == null)
		{
			Debug.LogError("SocialClusterManager.GetClusterPositions : No SocialForm found for GUID " + socialClustersUnitByGUID.SocialForm);
			return default(SocialClusterOutput);
		}
		if (postureScorings == null)
		{
			postureScorings = new PostureScorings();
		}
		Settings.Get<CharacterLocomotion>();
		parameters.Environment.RoomPolygonRaycastCount = socialClusters.RoomPolygonRaycastCount;
		parameters.Environment.RoomPolygonRaycastDistance = socialClusters.RoomPolygonRaycastDistance;
		return CreateClusterPositions(new SocialClusterCreationParameter
		{
			SocialClusterUnit = socialClustersUnitByGUID,
			SocialForm = socialFormByGUID,
			Characters = list,
			Environment = parameters.Environment,
			RequiredDistance = parameters.RequiredDistance,
			IsPositionOnNavmesh = PathfindingManager.IsPositionOnNavmesh,
			CanFindPath = PathfindingManager.CanFindPath,
			GetNearestPathablePosition = PathfindingManager.GetNearestPathablePositionByNavMesh,
			PathfindingDistanceFromTo = PathfindingManager.GetNavmeshDistanceFromTo,
			PostureScorings = postureScorings,
			GridDistanceBetweenPoints = socialClusters.GridDistanceBetweenPoints,
			GridPointDistanceVariation = socialClusters.GridPointDistanceVariation,
			StandingPostureGUID = socialClusters.StandingPosture,
			PlacementProximityMalus = socialClustersUnitByGUID.PlacementProximityMalus,
			InsideOfRoomPolygonScoreBonus = socialClustersUnitByGUID.InsideOfRoomPolygonScoreBonus,
			RoomBlobScore = socialClustersUnitByGUID.RoomBlobScore,
			CanLookAtSocialTargetScore = socialClustersUnitByGUID.CanLookAtSocialTargetScore,
			PreviousSocialPlacement = parameters.PreviousSocialPlacement
		});
	}

	public static Vector2[] CreateRayCastedRoom(Vector3 position, float rayDistance, int raycastCount, ulong lotGUID)
	{
		SegmentManager instance = SegmentManager.Instance;
		int layerMask = (1 << UnityLayersManager.Instance.GameObjects.Wall) | (1 << UnityLayersManager.Instance.GameObjects.WallInvisible);
		instance.GetWallColliderStates(0uL);
		instance.ToggleWallColliders(fullCollider: true, lotGUID);
		List<(float, Vector3)> list = new List<(float, Vector3)>();
		PathfindingManager.GroundCastResult groundCastResult = PathfindingManager.GroundCastAtWorldPositionByRaycast(position, 2f);
		if (groundCastResult.Hit && groundCastResult.ZoneObject != null)
		{
			foreach (ZoneSegment segment in groundCastResult.ZoneObject.Segments)
			{
				Vector3 vector = (segment.FromAToB ? segment.Segment.SegmentPoints[0] : segment.Segment.SegmentPoints[1]);
				vector.y = position.y;
				Ray ray = new Ray(position, vector - position);
				if (Physics.Raycast(ray, out var hitInfo, rayDistance, layerMask))
				{
					float num = Mathf.Atan2(ray.direction.x, ray.direction.z) * 57.29578f;
					if (num < 0f)
					{
						num += 360f;
					}
					list.Add((num, hitInfo.point));
				}
			}
		}
		for (int i = 0; i < raycastCount; i++)
		{
			int num2 = i * 360 / raycastCount;
			Vector3 direction = Quaternion.Euler(0f, num2, 0f) * Vector3.forward;
			Ray ray2 = new Ray(position, direction);
			if (Physics.Raycast(ray2, out var hitInfo2, rayDistance, layerMask))
			{
				list.Add((num2, hitInfo2.point));
			}
			else
			{
				list.Add((num2, ray2.GetPoint(rayDistance)));
			}
		}
		List<Vector3> list2 = (from x in list
			orderby x.Item1
			select x.Item2).ToList();
		list2.Add(list2[0]);
		instance.RevertWallColliders(0uL);
		return list2.Select((Vector3 x) => new Vector2(x.x, x.z)).ToArray();
	}

	public static SocialClusterOutput CreateClusterPositions(SocialClusterCreationParameter parameters)
	{
		LogStringBuilder logStringBuilder = null;
		if (Settings.Get<Loggers>().LogSocialClusterManager)
		{
			logStringBuilder = new LogStringBuilder();
		}
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg("Starting social cluster creation", 169, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		AddSocialClusterCreationParameterToLog(parameters, logStringBuilder?.ForSubFunction());
		_stopWatch = new DebugStopWatch();
		_stopWatch.Start("GetClusterPositions", "CreateClusterPositions", 173, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		_stopWatch.Start("Step 0.A - Move Social Target to the ground", "CreateClusterPositions", 175, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg("Step 0.A - Move Social Target to the ground", 176, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		parameters.Environment.SocialTargetPosition = GetSocialTargetToTheGround(parameters, logStringBuilder?.ForSubFunction());
		_stopWatch.StopOneLevel();
		_stopWatch.Start("Step 0.B - Create Room Polygon", "CreateClusterPositions", 180, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		Vector2[] roomPolygon = CreateRayCastedRoom(parameters.Environment.SocialTargetPosition, parameters.Environment.RoomPolygonRaycastDistance, parameters.Environment.RoomPolygonRaycastCount, parameters.Environment.TargetLotGUID);
		parameters.Environment.RoomPolygon = roomPolygon;
		_stopWatch.StopOneLevel();
		_stopWatch.Start("Step 1.A - Generate Points ", "CreateClusterPositions", 185, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		List<SocialClusterCandidatePosition> list = SocialClusterPositionGenerators.Generate(parameters);
		_stopWatch.StopOneLevel();
		AddCandidateToLog(list, "Generated Points", logStringBuilder);
		_stopWatch.Start("Step 1.B - Get all postured Item Slots", "CreateClusterPositions", 190, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		List<SocialClusterCandidatePosition> posturedItemSlots = GetPosturedItemSlots(parameters.Environment.SocialTargetPosition, parameters.SocialForm.Radius, parameters.PostureScorings);
		_stopWatch.StopOneLevel();
		AddCandidateToLog(posturedItemSlots, "Postured Points", logStringBuilder);
		_stopWatch.Start("Step 1.C - Get Item slots of targeted item.", "CreateClusterPositions", 195, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		List<SocialClusterCandidatePosition> targetedItemItemSlots = GetTargetedItemItemSlots(parameters.Environment.TargetedItemId, parameters.Environment.ActionItemLocatorToLocomotionTo, parameters.Environment.ActionSlotTypeGuid);
		posturedItemSlots.AddRange(targetedItemItemSlots);
		_stopWatch.StopOneLevel();
		AddCandidateToLog(targetedItemItemSlots, "Targeted item Item Slots Points", logStringBuilder);
		_stopWatch.Start("Step 1.D - Remove postured Item Slots are are used by other characters", "CreateClusterPositions", 201, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		RemovePosturedItemSlotsUsedByOtherCharacters(posturedItemSlots, parameters.Characters);
		_stopWatch.StopOneLevel();
		AddCandidateToLog(posturedItemSlots, "Postured Points after removing used ones", logStringBuilder);
		_stopWatch.Start("Step 1.E - Ajust Points On Navmesh And Terrain ", "CreateClusterPositions", 206, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		int count = list.Count;
		list = AjustPointsOnNavmeshAndTerrain(list, parameters);
		_stopWatch.StopOneLevel();
		AddCandidateToLog(list, $"Generated Points adjusted for Navmesh and Terrain (from {count} to {list.Count})", logStringBuilder);
		list.AddRange(posturedItemSlots);
		_stopWatch.Start("Step 2.A - Create a list of SocialClusterPositionScores", "CreateClusterPositions", 215, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		List<SocialClusterPositionScores> list2 = list.Select((SocialClusterCandidatePosition x) => new SocialClusterPositionScores(x)).ToList();
		_stopWatch.StopOneLevel();
		_stopWatch.Start("Step 2.B - Group Candidates in room blobs", "CreateClusterPositions", 219, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		List<SocialClusterRoomBlob> roomBlobsAndAddCanditates = GetRoomBlobsAndAddCanditates(list2);
		parameters.Environment.RoomBlobs = roomBlobsAndAddCanditates;
		_stopWatch.StopOneLevel();
		AddRoomBlobsToLog(list2, null);
		_stopWatch.Start("Step 2.C - Calculate social room blob distance", "CreateClusterPositions", 225, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		float roomBlobMaxDistance = CalculateRoomBlobDistanceToSocialTarget(roomBlobsAndAddCanditates, parameters);
		parameters.Environment.RoomBlobMaxDistance = roomBlobMaxDistance;
		_stopWatch.StopOneLevel();
		_stopWatch.Start("Step 2.D - Mark all positions in room polygon", "CreateClusterPositions", 230, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		MarkAllPositionsInRoomPolygon(list2, parameters);
		_stopWatch.StopOneLevel();
		_stopWatch.Start("Step 2.E - Score each position", "CreateClusterPositions", 234, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		SocialClusterPositionScoringFonctions.ScorePositions(list2, parameters);
		_stopWatch.StopOneLevel();
		_stopWatch.Start("Step 2.F - Score each candidate position for each characters", "CreateClusterPositions", 238, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		CharacterPositionScoringFunctions.Score(list2, parameters);
		_stopWatch.StopOneLevel();
		if (Settings.Get<Loggers>().LogSocialClusterManager)
		{
			Logger<SocialClusterManager>.GetLogger()?.LogMsg("== PreSocialPlacementCreation ==\n" + logStringBuilder.ToString(), "CreateClusterPositions", 245, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
			logStringBuilder = new LogStringBuilder();
		}
		_stopWatch.Start("Step 3 - Create the social placement", "CreateClusterPositions", 249, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		SocialPlacement socialPlacement = SocialPlacementCreator.Create(list2, parameters.Characters, parameters.Environment, parameters.StandingPostureGUID, parameters.PlacementProximityMalus, logStringBuilder);
		_stopWatch.StopOneLevel();
		_stopWatch.StopOneLevel();
		if (Settings.Get<Loggers>().LogSocialClusterManager)
		{
			Logger<SocialClusterManager>.GetLogger()?.LogMsg("== PostSocialPlacementCreation ==\n" + logStringBuilder.ToString(), "CreateClusterPositions", 256, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
			Logger<SocialClusterManager>.GetLogger()?.LogMsg("== Result ==\n" + socialPlacement.ToString(), "CreateClusterPositions", 257, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs");
		}
		return new SocialClusterOutput(list2, parameters.Environment, parameters, socialPlacement);
	}

	private static void MarkAllPositionsInRoomPolygon(List<SocialClusterPositionScores> candidateScored, SocialClusterCreationParameter parameters)
	{
		Vector2[] roomPolygon = parameters.Environment.RoomPolygon;
		if (roomPolygon == null)
		{
			return;
		}
		foreach (SocialClusterPositionScores item in candidateScored)
		{
			Vector2 point = new Vector2(item.CandidatePosition.Position.x, item.CandidatePosition.Position.z);
			item.CandidatePosition.IsInSocialRoomPolygon = MathService.PointCollectionContainsPoint(roomPolygon, point);
		}
	}

	private static Vector3 GetSocialTargetToTheGround(SocialClusterCreationParameter parameters, LogStringBuilder logStringBuilder)
	{
		Vector3 socialTargetPosition = parameters.Environment.SocialTargetPosition;
		bool flag;
		Vector3 vector;
		(flag, vector) = parameters.GetNearestPathablePosition((socialTargetPosition, 1f));
		if (!flag)
		{
			logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsgError("Coun't find a nearest pathable position, using original instead.", 285, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
			return socialTargetPosition;
		}
		vector = new Vector3(socialTargetPosition.x, vector.y, socialTargetPosition.z);
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"Moved social target from {parameters.Environment.SocialTargetPosition} to {vector}.", 291, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		return vector;
	}

	private static void AddRoomBlobsToLog(List<SocialClusterPositionScores> candidateScored, LogStringBuilder logStringBuilder)
	{
		List<SocialClusterRoomBlob> list = candidateScored.Select((SocialClusterPositionScores x) => x.CandidatePosition.SocialRoomBlob).Distinct().ToList();
		logStringBuilder?.AppendLine($"\nRoomBlobs - Count : {list.Count}");
	}

	private static List<SocialClusterCandidatePosition> AjustPointsOnNavmeshAndTerrain(List<SocialClusterCandidatePosition> candidates, SocialClusterCreationParameter parameters)
	{
		List<SocialClusterCandidatePosition> list = new List<SocialClusterCandidatePosition>();
		for (int i = 0; i < candidates.Count; i++)
		{
			SocialClusterCandidatePosition item = candidates[i];
			var (flag, position) = parameters.GetNearestPathablePosition((item.Position, 0.1f));
			if (flag)
			{
				item.Position = position;
				list.Add(item);
			}
		}
		return list;
	}

	private static List<SocialClusterRoomBlob> GetRoomBlobsAndAddCanditates(List<SocialClusterPositionScores> candidates)
	{
		List<SocialClusterRoomBlob> list = new List<SocialClusterRoomBlob>();
		bool[] array = new bool[candidates.Count];
		int num = candidates.Count;
		int num2 = 0;
		foreach (LineRenderer raycastLineRenderer in _raycastLineRenderers)
		{
			UnityEngine.Object.Destroy(raycastLineRenderer.gameObject);
		}
		_raycastLineRenderers.Clear();
		while (num > 0)
		{
			for (int i = num2; i < candidates.Count; i++)
			{
				if (!array[i])
				{
					num2 = i;
					break;
				}
			}
			SocialClusterPositionScores socialClusterPositionScores = candidates[num2];
			array[num2] = true;
			num--;
			SocialClusterRoomBlob socialClusterRoomBlob = new SocialClusterRoomBlob
			{
				Id = list.Count,
				CreationPosition = socialClusterPositionScores.CandidatePosition.Position
			};
			socialClusterPositionScores.CandidatePosition.SocialRoomBlob = socialClusterRoomBlob;
			list.Add(socialClusterRoomBlob);
			List<Vector3> list2 = new List<Vector3>();
			for (int j = 0; j < 12; j++)
			{
				Vector3 vector = socialClusterRoomBlob.CreationPosition + Quaternion.Euler(0f, (float)j * 30f, 0f) * Vector3.forward * 5f;
				if (NavMesh.Raycast(socialClusterRoomBlob.CreationPosition, vector, out var hit, -1))
				{
					list2.Add(hit.position);
				}
				else
				{
					list2.Add(vector);
				}
			}
			list2.Add(list2.First());
			Vector2[] area = list2.Select((Vector3 x) => new Vector2(x.x, x.z)).ToArray();
			for (int num3 = num2; num3 < candidates.Count; num3++)
			{
				if (!array[num3])
				{
					SocialClusterPositionScores socialClusterPositionScores2 = candidates[num3];
					if (MathService.PointCollectionContainsPoint(area, new Vector2(socialClusterPositionScores2.CandidatePosition.Position.x, socialClusterPositionScores2.CandidatePosition.Position.z)))
					{
						num--;
						array[num3] = true;
						socialClusterPositionScores2.CandidatePosition.SocialRoomBlob = socialClusterRoomBlob;
					}
				}
			}
			Vector3 vector2 = new Vector3(float.MaxValue, 0f, float.MaxValue);
			Vector3 vector3 = new Vector3(float.MinValue, 0f, float.MinValue);
			foreach (Vector3 item in list2)
			{
				vector2 = Vector3.Min(vector2, item);
				vector3 = Vector3.Max(vector3, item);
			}
			socialClusterRoomBlob.Bounds = new Bounds((vector2 + vector3) / 2f, vector3 - vector2);
		}
		return list;
	}

	private static float CalculateRoomBlobDistanceToSocialTarget(List<SocialClusterRoomBlob> roomBlobs, SocialClusterCreationParameter parameters)
	{
		float num = 0f;
		foreach (SocialClusterRoomBlob roomBlob in roomBlobs)
		{
			Option<float> distanceToSocialTarget = parameters.PathfindingDistanceFromTo((roomBlob.Bounds.center, parameters.Environment.SocialTargetPosition, -1, true));
			if (distanceToSocialTarget.IsSome(out var value))
			{
				roomBlob.DistanceToSocialTarget = distanceToSocialTarget;
				num = Math.Max(num, value);
			}
		}
		return num;
	}

	private static void RemovePosturedItemSlotsUsedByOtherCharacters(List<SocialClusterCandidatePosition> posturedPositions, List<SocialClusterCharacter> characters)
	{
		ItemSlotManager instance = ItemSlotManager.Instance;
		List<ulong> list = characters.Select((SocialClusterCharacter x) => x.CharacterGUID).ToList();
		List<SocialClusterCandidatePosition> list2 = new List<SocialClusterCandidatePosition>();
		foreach (SocialClusterCandidatePosition posturedPosition in posturedPositions)
		{
			if (posturedPosition.ItemSlotGUID != 0)
			{
				ulong characterAtSlot = instance.GetCharacterAtSlot(posturedPosition.ItemSlotGUID, posturedPosition.ItemInstanceID);
				if (characterAtSlot != 0L && !list.Contains(characterAtSlot))
				{
					list2.Add(posturedPosition);
				}
			}
		}
		foreach (SocialClusterCandidatePosition item in list2)
		{
			posturedPositions.Remove(item);
		}
	}

	public static List<SocialClusterCandidatePosition> GetPathablePosition(List<SocialClusterCandidatePosition> points, Func<Vector3, bool> isPathableValid)
	{
		List<SocialClusterCandidatePosition> list = new List<SocialClusterCandidatePosition>();
		foreach (SocialClusterCandidatePosition point in points)
		{
			if (isPathableValid(point.Position))
			{
				list.Add(point);
			}
		}
		return list;
	}

	private static List<SocialClusterCandidatePosition> GetPosturedItemSlots(Vector3 socialTargetPosition, float radius, PostureScorings postureScorings)
	{
		List<SocialClusterCandidatePosition> list = new List<SocialClusterCandidatePosition>();
		List<ItemObjectRoot> allItems = ItemManager.Instance.AllItems;
		Items items = Settings.Get<Items>();
		SocialClusters socialClusters = Settings.Get<SocialClusters>();
		Interactions interactions = Settings.Get<Interactions>();
		Actions actions = Settings.Get<Actions>();
		Settings.Get<ItemLocators>();
		ItemSlotManager instance = ItemSlotManager.Instance;
		Settings.Get<ItemSlots>();
		foreach (ItemObjectRoot item in allItems)
		{
			if (item == null || Vector3.Distance(item.transform.position, socialTargetPosition) > radius || items.GetItemByGUID(item.CatalogueGUID) == null)
			{
				continue;
			}
			List<ulong> list2 = new List<ulong>();
			InteractionGroup itemInteractionGroup = InteractionManager.Instance.GetItemInteractionGroup(item);
			if (itemInteractionGroup == null)
			{
				continue;
			}
			interactions.GetAllChildrenInteractionsOfGroup(list2, itemInteractionGroup.GUID);
			if (list2.Count == 0)
			{
				continue;
			}
			List<(InteractionUnit, ActionUnit)> list3 = new List<(InteractionUnit, ActionUnit)>();
			foreach (ulong item2 in list2)
			{
				InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item2);
				if (interactionByGUID != null)
				{
					ActionUnit interactionAction = actions.GetActionByGUID(interactionByGUID.ActionGUID);
					if (interactionAction != null && postureScorings.Scorings.Where((PostureScoring x) => x.Posture == interactionAction.EnforcedPosture).ToList().Count > 0)
					{
						list3.Add((interactionByGUID, interactionAction));
					}
				}
			}
			if (list3.Count == 0)
			{
				continue;
			}
			List<ItemObjectSlot> activeItemObjectSlots = instance.GetActiveItemObjectSlots(item.InstanceID);
			if (activeItemObjectSlots == null || activeItemObjectSlots.Count == 0)
			{
				continue;
			}
			foreach (ItemObjectSlot item3 in activeItemObjectSlots)
			{
				float num = 0f;
				ulong postureGUID = 0uL;
				ulong interactionGUIDToPerformOnItemSlot = 0uL;
				Vector3 position = Vector3.zero;
				foreach (var item4 in list3)
				{
					ActionUnit action = item4.Item2;
					var (interactionUnit, _) = item4;
					if (action.RequiredSlotType != item3.SlotType)
					{
						continue;
					}
					PostureScoring postureScoring = postureScorings.Scorings.FirstOrDefault((PostureScoring x) => x.Posture == action.EnforcedPosture);
					if (postureScoring != null)
					{
						List<LocatorData> itemLocatorsByGUID = ItemLocatorManager.Instance.GetItemLocatorsByGUID(item.InstanceID, action.ItemLocatorToLocomotionTo, 0f, 0uL, item3.GUID);
						if (itemLocatorsByGUID.Count != 0 && postureScoring.Score > num)
						{
							num = postureScoring.Score;
							postureGUID = postureScoring.Posture;
							interactionGUIDToPerformOnItemSlot = interactionUnit.GUID;
							position = itemLocatorsByGUID.First().Position;
						}
					}
				}
				if (num != 0f)
				{
					_ = item3.transform.position;
					float y = item3.transform.rotation.eulerAngles.y;
					list.Add(SocialClusterCandidatePosition.CreatePosturePosition(position, y, socialClusters.SittingLookingAngleFreedomDegree, item3.GUID, item.InstanceID, postureGUID, interactionGUIDToPerformOnItemSlot));
				}
			}
		}
		return list;
	}

	private static List<SocialClusterCandidatePosition> GetTargetedItemItemSlots(int targetedItemId, ulong actionItemLocatorToLocomotionTo, ulong actionSlotTypeGuid)
	{
		List<LocatorData> itemLocatorsByTag = ItemLocatorManager.Instance.GetItemLocatorsByTag(targetedItemId, actionItemLocatorToLocomotionTo, 0f, 0uL, actionSlotTypeGuid);
		List<SocialClusterCandidatePosition> list = new List<SocialClusterCandidatePosition>();
		if (itemLocatorsByTag == null)
		{
			return list;
		}
		foreach (LocatorData item in itemLocatorsByTag)
		{
			list.Add(SocialClusterCandidatePosition.CreateItemSlot(item.Position, item.Rotation.eulerAngles.y, item.SlotGUID, targetedItemId));
		}
		return list;
	}

	private static void AddCandidateToLog(List<SocialClusterCandidatePosition> candidates, string title, LogStringBuilder logStringBuilder)
	{
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"{title} - Count : {candidates.Count}", 604, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
	}

	private static void AddSocialClusterCreationParameterToLog(SocialClusterCreationParameter parameters, LogStringBuilder logStringBuilder)
	{
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg("SocialClusterUnit : " + parameters.SocialClusterUnit.DisplayName, 609, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"RequiredDistance: {parameters.RequiredDistance}", 610, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg("SocialForm: " + parameters.SocialForm.DisplayName, 611, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"Environment: {parameters.Environment}", 612, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg("Characters:", 613, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		foreach (SocialClusterCharacter character in parameters.Characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character.CharacterGUID);
			logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"\t-{characterByGUID.Data.FullName} at {character.Position}", 617, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		}
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"PostureScorings: {parameters.PostureScorings}", 619, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"GridDistanceBetweenPoints: {parameters.GridDistanceBetweenPoints}", 620, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"GridPointDistanceVariation: {parameters.GridPointDistanceVariation}", 621, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"InsideOfRoomPolygonScoreBonus: {parameters.InsideOfRoomPolygonScoreBonus}", 622, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
		logStringBuilder?.AppendLine(Logger<SocialClusterManager>.GetUrledMsg($"StandingPostureGUID: {parameters.StandingPostureGUID}", 623, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialClusterManager.cs"));
	}

	public static SocialPlacement GetPositionsForCharactersByRuleAroundPoint(ulong[] CharactersInGroup, Vector3 point, ulong lotGUID, ulong socialClusterRuleGUID)
	{
		return CreateClusterPositions(new CreationParameters(CharactersInGroup, socialClusterRuleGUID, new SocialClusterCreationEnvironment
		{
			TargetLotGUID = lotGUID,
			SocialTargetPosition = point,
			GroupSize = CharactersInGroup.Length,
			MinimumDistanceBetweenCharacters = 0.5f
		}, 0f)).SocialPlacement;
	}
}
