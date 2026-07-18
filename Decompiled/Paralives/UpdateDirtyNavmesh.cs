using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Setting;
using UnityEngine;
using UnityEngine.AI;

public class UpdateDirtyNavmesh : ParaSystemBase
{
	private LineRenderer _raycastLineRenderer;

	public override void Update()
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		if (!PathfindingManager.Instance.CanUpdateNavmesh || SavedGameManager.Instance.CurrentSavedGame == null)
		{
			return;
		}
		PathfindingManager instance = PathfindingManager.Instance;
		if (PlayerManager.Instance.HybridPlayer1.Player.State != GameStates.LiveMode && characterLocomotion.UpdateNavmeshOnlyWhenInLiveMode)
		{
			return;
		}
		if (instance.NavMeshUpdateEnumerable != null)
		{
			if (instance.NavMeshUpdateEnumerable.MoveNext())
			{
				return;
			}
			instance.NavMeshUpdateEnumerable = null;
		}
		if (instance.PauseUpdateNavmesh)
		{
			return;
		}
		switch (instance.CurrentNavMeshState)
		{
		case PathfindingManager.NavMeshState.NotInitialized:
			instance.NavMeshUpdateEnumerable = instance.InitNavMeshesEnumerable();
			break;
		case PathfindingManager.NavMeshState.Idle:
			UpdateDirty(instance);
			if (instance.IsDirty)
			{
				if (Time.frameCount == instance.lastDirtyFrame + 1)
				{
					instance.NavMeshUpdateEnumerable = instance.UpdateDirtyNavMeshesEnumerable();
				}
				instance.lastDirtyFrame = Time.frameCount;
			}
			break;
		case PathfindingManager.NavMeshState.Initializing:
		case PathfindingManager.NavMeshState.UpdatingNavMeshSurfaces:
			break;
		}
	}

	private void TestRaycast()
	{
		if (!Input.GetMouseButtonDown(4))
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Vector3 currentObjectRaycastWorldPosition = PlayerManager.Instance.HybridPlayer1.Player.CurrentObjectRaycastWorldPosition;
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < 24; i++)
		{
			Vector3 vector = currentObjectRaycastWorldPosition + Quaternion.Euler(0f, i * 15, 0f) * Vector3.forward * 10f;
			if (NavMesh.Raycast(currentObjectRaycastWorldPosition, vector, out var hit, -1))
			{
				list.Add(hit.position);
			}
			else
			{
				list.Add(vector);
			}
		}
		list.Add(list.First());
		stopwatch.Stop();
		UnityEngine.Debug.Log($"Raycast time {(float)stopwatch.ElapsedTicks / 10000f}ms");
		GizmosManager.Instance.DrawPoints(list, 2f);
	}

	private void UpdateDirty(PathfindingManager pathfindingManager)
	{
		CharacterLocomotion locomotionSettings = Settings.Get<CharacterLocomotion>();
		foreach (ItemObjectRoot item in pathfindingManager.DirtyObjectLists.ItemOnNavmesh)
		{
			pathfindingManager.HandleDirtyItem(item, locomotionSettings);
		}
		pathfindingManager.DirtyObjectLists.ItemOnNavmesh.Clear();
		foreach (BoundingBox item2 in pathfindingManager.DirtyObjectLists.BoundingBoxOnNavmesh)
		{
			pathfindingManager.HandleDirtyBoundingBox(item2);
		}
		pathfindingManager.DirtyObjectLists.BoundingBoxOnNavmesh.Clear();
		foreach (ZoneWallObject zoneWall in pathfindingManager.DirtyObjectLists.ZoneWalls)
		{
			pathfindingManager.HandleDirtyZoneWalls(zoneWall);
		}
		pathfindingManager.DirtyObjectLists.ZoneWalls.Clear();
		foreach (SegmentObject item3 in pathfindingManager.DirtyObjectLists.SegmentOnNavmesh)
		{
			pathfindingManager.HandleDirtySegment(item3);
		}
		pathfindingManager.DirtyObjectLists.SegmentOnNavmesh.Clear();
	}
}
