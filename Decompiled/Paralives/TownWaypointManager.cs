using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class TownWaypointManager : MonoBehaviour
{
	public enum GeneratePathfindingDataFromCachedPathResult
	{
		Success,
		FailedToFindPath,
		FailedStartIsVector3Zero,
		FailedEndIsVector3Zero,
		FailedNoCachedPath,
		FailedNoValidPositionOnNavmeshStart,
		FailedNoValidPositionOnNavmeshEnd,
		FailedCalculatePath
	}

	private struct PathResult
	{
		public Vector3[] Corners;

		public float TotalDistance;

		public bool HasNavmeshLink;

		public bool IsValid
		{
			get
			{
				if (Corners != null)
				{
					return Corners.Length != 0;
				}
				return false;
			}
		}

		public static PathResult Empty => new PathResult
		{
			Corners = new Vector3[0],
			TotalDistance = 0f,
			HasNavmeshLink = false
		};
	}

	[Serializable]
	public class PathfindingPathBetweenTownWaypoint
	{
		public ulong StartWaypoint;

		public ulong EndWaypoint;

		public Vector3[] PathCorners;

		public float TotalDistance;

		public bool HasNavmeshLink;
	}

	private Dictionary<ulong, TownWaypoint> _waypoints = new Dictionary<ulong, TownWaypoint>();

	private TownWaypointLoop[] _loops;

	private List<TownWaypoint> _entryPoints;

	public List<PathfindingPathBetweenTownWaypoint> CachedPaths = new List<PathfindingPathBetweenTownWaypoint>();

	public bool ValidateAllWaypoints;

	public static TownWaypointManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
		TownWaypoint[] componentsInChildren = base.gameObject.GetComponentsInChildren<TownWaypoint>();
		foreach (TownWaypoint townWaypoint in componentsInChildren)
		{
			_waypoints.Add(townWaypoint.GUID, townWaypoint);
		}
		_loops = base.gameObject.GetComponentsInChildren<TownWaypointLoop>();
	}

	private void Update()
	{
		if (!ValidateAllWaypoints)
		{
			return;
		}
		ValidateAllWaypoints = false;
		bool flag = true;
		_ = UnityLayersManager.Instance.GameObjects;
		_ = UnityLayersManager.Instance.GameObjects;
		_ = UnityLayersManager.Instance.GameObjects;
		_ = UnityLayersManager.Instance.GameObjects;
		TownWaypoint[] componentsInChildren = base.gameObject.GetComponentsInChildren<TownWaypoint>();
		TownWaypoint[] array = componentsInChildren;
		foreach (TownWaypoint townWaypoint in array)
		{
			if (townWaypoint.GUID == 0L)
			{
				townWaypoint.GUID = (ulong)Guid.NewGuid().GetHashCode();
				flag = false;
				Debug.Log($"Waypoint {townWaypoint.name} had no GUID, so it was assigned a new one: {townWaypoint.GUID}", townWaypoint);
			}
			foreach (TownWaypoint connectedWaypoint in townWaypoint.ConnectedWaypoints)
			{
				if (!connectedWaypoint.ConnectedWaypoints.Contains(townWaypoint))
				{
					connectedWaypoint.ConnectedWaypoints.Add(townWaypoint);
					flag = false;
					Debug.Log("Waypoint " + townWaypoint.name + " was connected to " + connectedWaypoint.name + ", but not the other way around, so it was fixed.", townWaypoint);
				}
			}
			TownWaypoint[] array2 = componentsInChildren;
			foreach (TownWaypoint townWaypoint2 in array2)
			{
				if (townWaypoint2 != townWaypoint && townWaypoint2.GUID == townWaypoint.GUID)
				{
					townWaypoint.GUID = (ulong)Guid.NewGuid().GetHashCode();
					flag = false;
					Debug.Log($"Waypoint {townWaypoint.name} had the same GUID as {townWaypoint2.name}, so it was assigned a new GUID: {townWaypoint.GUID}", townWaypoint);
				}
			}
		}
		TownWaypointLoop[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<TownWaypointLoop>();
		foreach (TownWaypointLoop townWaypointLoop in componentsInChildren2)
		{
			for (int k = 0; k < townWaypointLoop.LoopWaypoints.Count; k++)
			{
				TownWaypoint townWaypoint3 = townWaypointLoop.LoopWaypoints[k];
				TownWaypoint townWaypoint4 = townWaypointLoop.LoopWaypoints[(k + 1) % townWaypointLoop.LoopWaypoints.Count];
				if (!townWaypoint3.ConnectedWaypoints.Contains(townWaypoint4))
				{
					Debug.Log("Waypoint " + townWaypoint3.name + " was in a loop " + townWaypointLoop.transform.name + " with " + townWaypoint4.name + ", but not connected to it.", townWaypoint3);
					flag = false;
				}
				if (!townWaypoint4.ConnectedWaypoints.Contains(townWaypoint3))
				{
					Debug.Log("Waypoint " + townWaypoint4.name + " was in a loop " + townWaypointLoop.transform.name + " with " + townWaypoint3.name + ", but not connected to it.", townWaypoint3);
					flag = false;
				}
			}
		}
		if (flag)
		{
			Debug.Log("All waypoints validated successfully!", this);
		}
		else
		{
			Debug.Log("Some waypoints were invalid and have been fixed. Please re-validate to ensure all issues are resolved.", this);
		}
	}

	public TownWaypoint GetWaypointByGUID(ulong guid)
	{
		if (_waypoints.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public TownWaypoint GetClosestWaypointToPosition(Vector3 position)
	{
		float num = float.MaxValue;
		TownWaypoint result = null;
		foreach (KeyValuePair<ulong, TownWaypoint> waypoint in _waypoints)
		{
			float num2 = Vector3.Distance(position, waypoint.Value.transform.position);
			if (num2 < num)
			{
				num = num2;
				result = waypoint.Value;
			}
		}
		return result;
	}

	public List<TownWaypoint> FindPath(Vector3 startPosition, Vector3 endPosition)
	{
		List<TownWaypoint> list = new List<TownWaypoint>();
		TownWaypoint startWaypoint = GetClosestWaypointToPosition(startPosition);
		TownWaypoint endWaypoint = GetClosestWaypointToPosition(endPosition);
		if (startWaypoint == null || endWaypoint == null)
		{
			Debug.LogError($"Could not find a closest waypoint for the given positions. Start position: {startPosition}, End position: {endPosition}, Start waypoint found: {startWaypoint != null}, End waypoint found: {endWaypoint != null}");
			return list;
		}
		if (startWaypoint == endWaypoint || startWaypoint.ConnectedWaypoints.Contains(endWaypoint))
		{
			if (startWaypoint != null)
			{
				list.Add(startWaypoint);
			}
			if (endWaypoint != null)
			{
				list.Add(endWaypoint);
			}
			return list;
		}
		List<TownWaypoint> unvisitedNodes = new List<TownWaypoint>();
		foreach (KeyValuePair<ulong, TownWaypoint> waypoint in _waypoints)
		{
			unvisitedNodes.Add(waypoint.Value);
		}
		foreach (KeyValuePair<ulong, TownWaypoint> waypoint2 in _waypoints)
		{
			waypoint2.Value.DijkstraWasVisited = false;
			waypoint2.Value.DijkstraTentativeDistance = ((waypoint2.Value == startWaypoint) ? 0f : float.MaxValue);
		}
		while (unvisitedNodes.Count > 0)
		{
			TownWaypoint townWaypoint = FindSmallestTentativeDistance();
			unvisitedNodes.Remove(townWaypoint);
			townWaypoint.DijkstraWasVisited = true;
			if (endWaypoint.DijkstraWasVisited)
			{
				return TraceSmallestPath();
			}
			foreach (TownWaypoint connectedWaypoint in townWaypoint.ConnectedWaypoints)
			{
				if (connectedWaypoint != null && !connectedWaypoint.DijkstraWasVisited)
				{
					float num = townWaypoint.DijkstraTentativeDistance + Vector3.Distance(townWaypoint.transform.position, connectedWaypoint.transform.position);
					if (connectedWaypoint.DijkstraTentativeDistance > num)
					{
						connectedWaypoint.DijkstraTentativeDistance = num;
						connectedWaypoint.DijkstraParentNode = townWaypoint;
					}
				}
			}
		}
		return list;
		TownWaypoint FindSmallestTentativeDistance()
		{
			TownWaypoint townWaypoint2 = null;
			float num2 = float.MaxValue;
			foreach (TownWaypoint item in unvisitedNodes)
			{
				if (townWaypoint2 == null || item.DijkstraTentativeDistance < num2)
				{
					townWaypoint2 = item;
					num2 = item.DijkstraTentativeDistance;
				}
			}
			return townWaypoint2;
		}
		List<TownWaypoint> TraceSmallestPath()
		{
			TownWaypoint townWaypoint2 = endWaypoint;
			int num2 = 0;
			List<TownWaypoint> list2 = new List<TownWaypoint>();
			while (townWaypoint2 != startWaypoint && num2 < 1000)
			{
				list2.Insert(0, townWaypoint2.DijkstraParentNode);
				townWaypoint2 = townWaypoint2.DijkstraParentNode;
				num2++;
			}
			list2.Add(endWaypoint);
			return list2;
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		foreach (PathfindingPathBetweenTownWaypoint cachedPath in CachedPaths)
		{
			TownWaypoint waypointByGUID = GetWaypointByGUID(cachedPath.StartWaypoint);
			if (!(waypointByGUID == null))
			{
				Gizmos.color = (cachedPath.HasNavmeshLink ? new Color(1f, 0.25f, 0f) : Color.yellow);
				Vector3 vector = (cachedPath.HasNavmeshLink ? new Vector3(0f, 0.2f, 0f) : new Vector3(0f, 0.1f, 0f));
				Vector3 vector2 = waypointByGUID.transform.position;
				Vector3[] pathCorners = cachedPath.PathCorners;
				foreach (Vector3 vector3 in pathCorners)
				{
					Gizmos.DrawLine(vector2 + vector, vector3 + vector);
					vector2 = vector3;
				}
			}
		}
	}

	private int GetClosestWaypointIndexToPositionInLoop(Vector3 position, TownWaypointLoop loop)
	{
		float num = float.MaxValue;
		int result = -1;
		for (int i = 0; i < loop.LoopWaypoints.Count; i++)
		{
			TownWaypoint townWaypoint = loop.LoopWaypoints[i];
			float num2 = Vector3.Distance(position, townWaypoint.transform.position);
			if (num2 < num)
			{
				result = i;
				num = num2;
			}
		}
		return result;
	}

	public List<TownWaypoint> GetWalkPathInClosestLoop(Vector3 startPosition)
	{
		List<TownWaypoint> list = new List<TownWaypoint>();
		if (_loops.Length == 0)
		{
			return list;
		}
		float num = float.MaxValue;
		TownWaypointLoop townWaypointLoop = null;
		TownWaypointLoop[] loops = _loops;
		foreach (TownWaypointLoop townWaypointLoop2 in loops)
		{
			foreach (TownWaypoint loopWaypoint in townWaypointLoop2.LoopWaypoints)
			{
				float num2 = Vector3.Distance(startPosition, loopWaypoint.transform.position);
				if (num2 < num)
				{
					townWaypointLoop = townWaypointLoop2;
					num = num2;
				}
			}
		}
		int closestWaypointIndexToPositionInLoop = GetClosestWaypointIndexToPositionInLoop(startPosition, townWaypointLoop);
		for (int j = 0; j < townWaypointLoop.LoopWaypoints.Count; j++)
		{
			list.Add(townWaypointLoop.LoopWaypoints[(j + closestWaypointIndexToPositionInLoop) % townWaypointLoop.LoopWaypoints.Count]);
		}
		list.Add(townWaypointLoop.LoopWaypoints[closestWaypointIndexToPositionInLoop % townWaypointLoop.LoopWaypoints.Count]);
		return list;
	}

	public TownWaypoint GetRandomEntryPoint()
	{
		if (_entryPoints == null)
		{
			_entryPoints = new List<TownWaypoint>();
			foreach (KeyValuePair<ulong, TownWaypoint> waypoint in _waypoints)
			{
				if (waypoint.Value.IsTownEntryPoint)
				{
					_entryPoints.Add(waypoint.Value);
				}
			}
		}
		if (_entryPoints == null || _entryPoints.Count == 0)
		{
			return null;
		}
		return _entryPoints[UnityEngine.Random.Range(0, _entryPoints.Count)];
	}

	public void RegeneratePathfindingCache()
	{
		CachedPaths.Clear();
		HashSet<TownWaypoint> hashSet = new HashSet<TownWaypoint>();
		NavMeshPath navMeshPath = new NavMeshPath();
		PathfindingManager instance = PathfindingManager.Instance;
		int genericNavmeshAreaMaskUsable = PathfindingManager.GetGenericNavmeshAreaMaskUsable();
		foreach (KeyValuePair<ulong, TownWaypoint> waypoint in _waypoints)
		{
			TownWaypoint value = waypoint.Value;
			hashSet.Add(value);
			if (!TryGetValidPosition(genericNavmeshAreaMaskUsable, value.transform.position, out var result))
			{
				continue;
			}
			foreach (TownWaypoint connectedWaypoint in value.ConnectedWaypoints)
			{
				if (hashSet.Contains(connectedWaypoint))
				{
					continue;
				}
				NavMesh.CalculatePath(result, connectedWaypoint.transform.position, genericNavmeshAreaMaskUsable, navMeshPath);
				if (navMeshPath.status != NavMeshPathStatus.PathComplete)
				{
					continue;
				}
				List<Vector3> list = new List<Vector3>();
				float num = 0f;
				bool flag = false;
				Vector3 vector = result;
				for (int i = 1; i < navMeshPath.corners.Length; i++)
				{
					Vector3 vector2 = navMeshPath.corners[i];
					num += Vector3.Distance(vector, vector2);
					bool flag2 = instance.NavMeshLinkList.FindLink(vector, vector2).PathLink.Link != null;
					list.Add(vector2);
					flag = flag || flag2;
					vector = vector2;
				}
				PathfindingPathBetweenTownWaypoint item = new PathfindingPathBetweenTownWaypoint
				{
					StartWaypoint = value.GUID,
					EndWaypoint = connectedWaypoint.GUID,
					PathCorners = list.ToArray(),
					TotalDistance = num,
					HasNavmeshLink = flag
				};
				CachedPaths.Add(item);
				if (!flag)
				{
					continue;
				}
				NavMesh.CalculatePath(connectedWaypoint.transform.position, result, genericNavmeshAreaMaskUsable, navMeshPath);
				if (navMeshPath.status == NavMeshPathStatus.PathComplete)
				{
					list = new List<Vector3>();
					num = 0f;
					vector = connectedWaypoint.transform.position;
					for (int j = 1; j < navMeshPath.corners.Length; j++)
					{
						Vector3 vector3 = navMeshPath.corners[j];
						num += Vector3.Distance(vector, vector3);
						bool flag3 = instance.NavMeshLinkList.FindLink(vector, vector3).PathLink.Link != null;
						list.Add(vector3);
						flag = flag || flag3;
						vector = vector3;
					}
					item = new PathfindingPathBetweenTownWaypoint
					{
						StartWaypoint = connectedWaypoint.GUID,
						EndWaypoint = value.GUID,
						PathCorners = list.ToArray(),
						TotalDistance = num,
						HasNavmeshLink = flag
					};
					CachedPaths.Add(item);
				}
			}
		}
	}

	public static bool TryGetValidPosition(int navmeshMask, Vector3 startPosition, out Vector3 result)
	{
		result = startPosition;
		(RaycastHit, ColliderType, GameObject) tuple = RaycastSystem.Cast(startPosition + Vector3.up, Vector3.down, 10f);
		if (tuple.Item1.collider == null)
		{
			return false;
		}
		result = tuple.Item1.point;
		if (!NavMesh.SamplePosition(result, out var hit, 1f, navmeshMask))
		{
			return false;
		}
		result = hit.position;
		return true;
	}

	public void DrawCharacternAutonomyWalkPaths(AssetCharacter characterAsset)
	{
		if (characterAsset.Data.CurrentTownAutonomyWalkPath == null || characterAsset.Data.CurrentTownAutonomyWalkPath.Count == 0)
		{
			return;
		}
		Vector3 start = characterAsset.Data.Position;
		foreach (AssetCharacterTownAutonomyWalkPaths item in characterAsset.Data.CurrentTownAutonomyWalkPath)
		{
			LineRenderer lineRenderer = GizmosManager.Instance.DrawLineAndReturn(start, item.To, Color.green);
			UpdateCharacterTownAutonomyWalk._tempGizmos.Add(lineRenderer.gameObject);
			start = item.To;
		}
	}

	public void PrintListAssetCharacterTownAutonomyWalkPaths(List<AssetCharacterTownAutonomyWalkPaths> walkPaths)
	{
		foreach (AssetCharacterTownAutonomyWalkPaths walkPath in walkPaths)
		{
			GizmosManager.Instance.DrawLine(walkPath.From, walkPath.To, 0f, Color.blue);
		}
	}

	public (GeneratePathfindingDataFromCachedPathResult result, string errorText) GeneratePathfindingDataFromCachedPathForCharacter(AssetCharacter characterAsset, ulong currentInteractionGUID, List<AssetCharacterTownAutonomyWalkPaths> walkPaths, Option<float> endTargetRotation)
	{
		Vector3 position = characterAsset.Data.Position;
		int currentPoint = -1;
		bool flag = false;
		if (flag)
		{
			PrintListAssetCharacterTownAutonomyWalkPaths(walkPaths);
		}
		if (walkPaths.Count == 0)
		{
			return (result: GeneratePathfindingDataFromCachedPathResult.FailedNoCachedPath, errorText: "No cached path available.");
		}
		if (walkPaths[0].From == Vector3.zero)
		{
			return (result: GeneratePathfindingDataFromCachedPathResult.FailedStartIsVector3Zero, errorText: "Start position is Vector3.zero.");
		}
		if (walkPaths[walkPaths.Count - 1].To == Vector3.zero)
		{
			return (result: GeneratePathfindingDataFromCachedPathResult.FailedEndIsVector3Zero, errorText: "End position is Vector3.zero.");
		}
		PathResult[] array = new PathResult[walkPaths.Count];
		Vector3[] array2 = new Vector3[walkPaths.Count];
		bool[] array3 = new bool[walkPaths.Count];
		for (int i = 0; i < walkPaths.Count; i++)
		{
			array2[i] = walkPaths[i].From;
			if (walkPaths[i].Progress > 0f)
			{
				var (pathResult, generatePathfindingDataFromCachedPathResult) = GetPathCornersFor(characterAsset, walkPaths[i]);
				if (generatePathfindingDataFromCachedPathResult != GeneratePathfindingDataFromCachedPathResult.Success)
				{
					return (result: generatePathfindingDataFromCachedPathResult, errorText: $"Failed to get path corners for walk path {i} from {walkPaths[i].From} to {walkPaths[i].To}.");
				}
				array[i] = pathResult;
				array2[i] = GetPositionAtProgress(walkPaths[i].From, pathResult, walkPaths[i].Progress);
				if (flag)
				{
					GizmosManager.Instance.DrawRay(array2[i], Vector3.up, 1f, 5f, Color.white);
				}
				array3[i] = true;
			}
		}
		CharacterPathfindingData characterPathfindingData = new CharacterPathfindingData
		{
			InteractionGUID = currentInteractionGUID,
			PathNodesSegments = new List<PathNodesSegment>(),
			PathStartingPosition = position,
			PreGenerated = true,
			CurrentPoint = currentPoint
		};
		PathNodesSegment currentPathNodesSegment = new PathNodesSegment
		{
			StartPosition = array2[0],
			Nodes = new List<PathNode>()
		};
		Vector3 lastPosition = array2[0];
		for (int j = 0; j < walkPaths.Count; j++)
		{
			AssetCharacterTownAutonomyWalkPaths assetCharacterTownAutonomyWalkPaths = walkPaths[j];
			Vector3 vector = assetCharacterTownAutonomyWalkPaths.From;
			Vector3 vector2 = assetCharacterTownAutonomyWalkPaths.To;
			bool canUseCache = true;
			if (j < walkPaths.Count - 1)
			{
				if (array3[j + 1])
				{
					vector2 = array2[j + 1];
					canUseCache = false;
				}
				if (array3[j])
				{
					vector = array2[j];
					canUseCache = false;
				}
			}
			if (flag)
			{
				GizmosManager.Instance.DrawLine(vector, vector2, 5f, Color.magenta);
			}
			var (pathResult2, generatePathfindingDataFromCachedPathResult2) = GetPathCornersFor(characterAsset, vector, vector2, assetCharacterTownAutonomyWalkPaths.FromWaypoint, assetCharacterTownAutonomyWalkPaths.ToWaypoint, canUseCache);
			if (generatePathfindingDataFromCachedPathResult2 != GeneratePathfindingDataFromCachedPathResult.Success)
			{
				if (j == 0)
				{
					return (result: generatePathfindingDataFromCachedPathResult2, errorText: "Failed to find path at start.");
				}
				if (j == walkPaths.Count - 1)
				{
					return (result: generatePathfindingDataFromCachedPathResult2, errorText: "Failed to find path at end.");
				}
				return (result: generatePathfindingDataFromCachedPathResult2, errorText: $"Failed to find path at index {j}, from {vector} to {vector2}.");
			}
			walkPaths[j].TotalPathfindingPathDistance = pathResult2.TotalDistance;
			Vector3[] corners = pathResult2.Corners;
			foreach (Vector3 vector3 in corners)
			{
				PathfindingManager.AddCornerToPath(characterPathfindingData, ref currentPathNodesSegment, lastPosition, vector3, characterAsset.Visual.Data.CharacterHeight, characterGoingDownStairsBackward: false);
				lastPosition = vector3;
			}
			currentPathNodesSegment.Nodes[currentPathNodesSegment.Nodes.Count - 1].TownWaypoint = walkPaths[j].ToWaypoint;
			currentPathNodesSegment.Nodes[currentPathNodesSegment.Nodes.Count - 1].IsTownAutonomyPoint = true;
			if (currentPathNodesSegment.Nodes[currentPathNodesSegment.Nodes.Count - 1].Position == Vector3.zero)
			{
				Debug.LogError($"Generated a path node with position Vector3.zero for character {characterAsset.Data.FullName} on walk path {j} from {walkPaths[j].From} to {walkPaths[j].To}");
			}
			if (j == walkPaths.Count - 1)
			{
				currentPathNodesSegment.Nodes[currentPathNodesSegment.Nodes.Count - 1].TargetRotation = endTargetRotation;
			}
		}
		if (currentPathNodesSegment.Nodes.Count > 0)
		{
			characterPathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
		}
		characterAsset.Data.PathfindingData = characterPathfindingData;
		return (result: GeneratePathfindingDataFromCachedPathResult.Success, errorText: string.Empty);
	}

	private Vector3 GetPositionAtProgress(Vector3 startPosition, PathResult pathResult, float progress)
	{
		if (pathResult.Corners.Length == 0)
		{
			return Vector3.zero;
		}
		float num = pathResult.TotalDistance * progress;
		float num2 = 0f;
		Vector3 a = startPosition;
		for (int i = 0; i < pathResult.Corners.Length; i++)
		{
			float num3 = Vector3.Distance(a, pathResult.Corners[i]);
			if (num2 + num3 >= num)
			{
				float t = (num - num2) / num3;
				return Vector3.Lerp(a, pathResult.Corners[i], t);
			}
			a = pathResult.Corners[i];
			num2 += num3;
		}
		return pathResult.Corners[pathResult.Corners.Length - 1];
	}

	private (PathResult result, GeneratePathfindingDataFromCachedPathResult resultCode) GetPathCornersFor(AssetCharacter characterAsset, Vector3 from, Vector3 to, ulong fromWaypoint, ulong toWaypoint, bool canUseCache)
	{
		if (canUseCache && fromWaypoint != 0 && toWaypoint != 0)
		{
			PathfindingPathBetweenTownWaypoint pathfindingPathBetweenTownWaypoint = CachedPaths.Find((PathfindingPathBetweenTownWaypoint p) => p.StartWaypoint == fromWaypoint && p.EndWaypoint == toWaypoint);
			if (pathfindingPathBetweenTownWaypoint != null)
			{
				return (result: new PathResult
				{
					Corners = pathfindingPathBetweenTownWaypoint.PathCorners,
					TotalDistance = pathfindingPathBetweenTownWaypoint.TotalDistance,
					HasNavmeshLink = pathfindingPathBetweenTownWaypoint.HasNavmeshLink
				}, resultCode: GeneratePathfindingDataFromCachedPathResult.Success);
			}
		}
		int genericNavmeshAreaMaskUsable = PathfindingManager.GetGenericNavmeshAreaMaskUsable();
		if (!TryGetValidPosition(genericNavmeshAreaMaskUsable, from, out var result))
		{
			return (result: PathResult.Empty, resultCode: GeneratePathfindingDataFromCachedPathResult.FailedNoValidPositionOnNavmeshStart);
		}
		if (!TryGetValidPosition(genericNavmeshAreaMaskUsable, to, out var result2))
		{
			return (result: PathResult.Empty, resultCode: GeneratePathfindingDataFromCachedPathResult.FailedNoValidPositionOnNavmeshEnd);
		}
		NavMeshPath characterPath = PathfindingManager.Instance.GetCharacterPath(characterAsset, result, result2);
		if (characterPath.status != NavMeshPathStatus.PathComplete)
		{
			return (result: PathResult.Empty, resultCode: GeneratePathfindingDataFromCachedPathResult.FailedCalculatePath);
		}
		float num = 0f;
		for (int num2 = 0; num2 < characterPath.corners.Length - 1; num2++)
		{
			num += Vector3.Distance(characterPath.corners[num2], characterPath.corners[num2 + 1]);
		}
		return (result: new PathResult
		{
			Corners = characterPath.corners,
			TotalDistance = num
		}, resultCode: GeneratePathfindingDataFromCachedPathResult.Success);
	}

	private (PathResult result, GeneratePathfindingDataFromCachedPathResult resultCode) GetPathCornersFor(AssetCharacter characterAsset, AssetCharacterTownAutonomyWalkPaths walkPath)
	{
		if (walkPath.FromWaypoint != 0 && walkPath.ToWaypoint != 0)
		{
			PathfindingPathBetweenTownWaypoint pathfindingPathBetweenTownWaypoint = CachedPaths.Find((PathfindingPathBetweenTownWaypoint p) => p.StartWaypoint == walkPath.FromWaypoint && p.EndWaypoint == walkPath.ToWaypoint);
			if (pathfindingPathBetweenTownWaypoint != null)
			{
				return (result: new PathResult
				{
					Corners = pathfindingPathBetweenTownWaypoint.PathCorners,
					TotalDistance = pathfindingPathBetweenTownWaypoint.TotalDistance
				}, resultCode: GeneratePathfindingDataFromCachedPathResult.Success);
			}
			GetWaypointByGUID(walkPath.FromWaypoint);
			GetWaypointByGUID(walkPath.ToWaypoint);
		}
		int genericNavmeshAreaMaskUsable = PathfindingManager.GetGenericNavmeshAreaMaskUsable();
		if (!TryGetValidPosition(genericNavmeshAreaMaskUsable, walkPath.From, out var result))
		{
			return (result: new PathResult
			{
				Corners = new Vector3[1] { walkPath.To },
				TotalDistance = Vector3.Distance(walkPath.From, walkPath.To)
			}, resultCode: GeneratePathfindingDataFromCachedPathResult.FailedNoValidPositionOnNavmeshStart);
		}
		if (!TryGetValidPosition(genericNavmeshAreaMaskUsable, walkPath.To, out var result2))
		{
			return (result: new PathResult
			{
				Corners = new Vector3[1] { walkPath.To },
				TotalDistance = Vector3.Distance(walkPath.From, walkPath.To)
			}, resultCode: GeneratePathfindingDataFromCachedPathResult.FailedNoValidPositionOnNavmeshEnd);
		}
		NavMeshPath characterPath = PathfindingManager.Instance.GetCharacterPath(characterAsset, result, result2);
		if (characterPath.status != NavMeshPathStatus.PathComplete)
		{
			return (result: new PathResult
			{
				Corners = new Vector3[1] { walkPath.To },
				TotalDistance = Vector3.Distance(walkPath.From, walkPath.To)
			}, resultCode: GeneratePathfindingDataFromCachedPathResult.FailedCalculatePath);
		}
		float num = 0f;
		for (int num2 = 0; num2 < characterPath.corners.Length - 1; num2++)
		{
			num += Vector3.Distance(characterPath.corners[num2], characterPath.corners[num2 + 1]);
		}
		return (result: new PathResult
		{
			Corners = characterPath.corners,
			TotalDistance = num
		}, resultCode: GeneratePathfindingDataFromCachedPathResult.Success);
	}
}
