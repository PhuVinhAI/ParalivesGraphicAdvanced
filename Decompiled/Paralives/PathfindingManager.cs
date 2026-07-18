using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class PathfindingManager : MonoBehaviour
{
	public struct GroundCastResult
	{
		public bool Hit;

		public Vector3 HitPosition;

		public bool IsTerrain;

		public ZoneWallObject ZoneObject;

		public ZoneWallPlatformObject ZoneWallPlatformObject;

		public ItemObjectRoot ObjectRoot;

		public override string ToString()
		{
			return $"GroundCastResult Hit:{Hit}, HitPosition:{HitPosition}, IsTerrain:{IsTerrain}, \nZoneObject:{ZoneObject}, \nZoneWallPlatformObject:{ZoneWallPlatformObject}";
		}
	}

	public enum NavMeshState
	{
		NotInitialized,
		Initializing,
		Idle,
		UpdatingNavMeshSurfaces,
		UpdatingNavMeshLinks
	}

	private struct HeightPlateform(int heightStep, ZoneWallPlatformObject plateform)
	{
		public int HeightStep = heightStep;

		public ZoneWallPlatformObject Plateform = plateform;
	}

	public class StepsSettings
	{
		public float minUpStepHeight;

		public float maxDownHeight;

		public float wallHalfThickness;

		public StepsSettings(float minUpStepHeight, float maxDownHeight, float wallHalfThickness)
		{
			this.minUpStepHeight = minUpStepHeight;
			this.maxDownHeight = maxDownHeight;
			this.wallHalfThickness = wallHalfThickness;
		}
	}

	public enum FindRandomPositionInLotResult
	{
		Success,
		StuckAtCurrentPositionCantGetToFirstWaypoint,
		LotPerimeterZoneNotFound,
		FailedAtLastFallback,
		LotPerimeterZoneHasNoSegments
	}

	[Flags]
	public enum FindRandomPositionValidPositions
	{
		AtFrontDoorInside = 1,
		InsideLotZones = 2,
		AtFrontDoorOutside = 4,
		NearFrontSegment = 8,
		RandomPointInsideLotPerimeter = 0x10,
		ReturnNoneButGizmosDraw = 0x400,
		InsideLotZonesGetRandomInZone = 0x800,
		GizmosDrawFaillingTest = int.MinValue,
		All = 0xF,
		AllButReturnNoneAndGizmosDraw = 0x41F
	}

	private readonly Dictionary<ulong, NavMeshSurface> _lotSurfaces = new Dictionary<ulong, NavMeshSurface>();

	public readonly PathLinkList NavMeshLinkList = new PathLinkList();

	[NonSerialized]
	public Dictionary<ItemObjectDoor, List<AssetCharacter>> CharactersAtDoor = new Dictionary<ItemObjectDoor, List<AssetCharacter>>();

	[NonSerialized]
	public List<ItemObjectDoor> CloseWaitABitBeforeClosing = new List<ItemObjectDoor>();

	public IEnumerator NavMeshUpdateEnumerable;

	private float StitchWidth = 1f;

	private float StitchDistance = 0.05f;

	private DirtyNavmeshLists DirtyNavmeshLists = new DirtyNavmeshLists();

	public long lastDirtyFrame = -1L;

	public bool CanUpdateNavmesh;

	public static PathfindingManager Instance { get; private set; }

	public List<NavMeshSurface> _terrainSurfaces { get; set; }

	public NavMeshState CurrentNavMeshState { get; set; }

	public int RemainingNavMeshSurfaceToUpdate { get; private set; }

	public DirtyObjectsLists DirtyObjectLists { get; set; } = new DirtyObjectsLists();

	public bool IsDirty => DirtyNavmeshLists.IsDirty;

	public bool PauseUpdateNavmesh { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public void ClearAll()
	{
		Logger<PathfindingManager>.GetLogger()?.LogMsg("Clearing all NavMesh data.", "ClearAll", 60, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
		foreach (KeyValuePair<ulong, NavMeshSurface> lotSurface in _lotSurfaces)
		{
			for (int num = lotSurface.Value.transform.childCount - 1; num >= 0; num--)
			{
				lotSurface.Value.transform.GetChild(num).parent = null;
			}
			UnityEngine.Object.Destroy(lotSurface.Value.gameObject);
		}
		_lotSurfaces.Clear();
		foreach (TerrainChunkItem chunk in TerrainManager.Instance.Chunks)
		{
			foreach (NavMeshLink item in chunk.Chunk.NavMeshLinksTop)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			foreach (NavMeshLink item2 in chunk.Chunk.NavMeshLinksRight)
			{
				UnityEngine.Object.Destroy(item2.gameObject);
			}
			chunk.Chunk.NavMeshLinksTop.Clear();
			chunk.Chunk.NavMeshLinksRight.Clear();
		}
		NavMeshLinkList.Clear();
		_terrainSurfaces = null;
		CharactersAtDoor.Clear();
		CurrentNavMeshState = NavMeshState.NotInitialized;
		NavMeshUpdateEnumerable = null;
		DirtyObjectLists = new DirtyObjectsLists();
		DirtyNavmeshLists = new DirtyNavmeshLists();
		foreach (TerrainChunkItem chunk2 in TerrainManager.Instance.Chunks)
		{
			DirtyNavmeshLists.MarkDirtyTerrainChunk(chunk2.Chunk);
		}
	}

	public void ClearLotSurface(ulong lotGUID)
	{
		if (_lotSurfaces.ContainsKey(lotGUID))
		{
			NavMeshSurface navMeshSurface = _lotSurfaces[lotGUID];
			for (int num = navMeshSurface.transform.childCount - 1; num >= 0; num--)
			{
				navMeshSurface.transform.GetChild(num).parent = null;
			}
			UnityEngine.Object.Destroy(navMeshSurface.gameObject);
			_lotSurfaces.Remove(lotGUID);
		}
	}

	public IEnumerator InitNavMeshesEnumerable()
	{
		CurrentNavMeshState = NavMeshState.Initializing;
		Logger<PathfindingManager>.GetLogger()?.LogMsg("Starting Init Navmeshes", "InitNavMeshesEnumerable", 117, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
		Stopwatch totalTimer = new Stopwatch();
		totalTimer.Start();
		long initTerrainSurfacesTime = totalTimer.ElapsedMilliseconds;
		InitTerrainSurfaces();
		initTerrainSurfacesTime = totalTimer.ElapsedMilliseconds - initTerrainSurfacesTime;
		long createFloorSurfaces = totalTimer.ElapsedMilliseconds;
		CreateFloorSurfaces();
		createFloorSurfaces = totalTimer.ElapsedMilliseconds - createFloorSurfaces;
		totalTimer.Stop();
		yield return null;
		totalTimer.Start();
		long buildNavMeshes = totalTimer.ElapsedMilliseconds;
		BuildNavMeshes();
		buildNavMeshes = totalTimer.ElapsedMilliseconds - buildNavMeshes;
		totalTimer.Stop();
		yield return null;
		totalTimer.Start();
		long registerNavMeshLinksTime = totalTimer.ElapsedMilliseconds;
		ItemObjectNavMeshLink[] array = UnityEngine.Object.FindObjectsOfType<ItemObjectNavMeshLink>();
		foreach (ItemObjectNavMeshLink itemObjectNavMeshLink in array)
		{
			RegisterNavMeshLink(itemObjectNavMeshLink);
		}
		registerNavMeshLinksTime = totalTimer.ElapsedMilliseconds - registerNavMeshLinksTime;
		totalTimer.Stop();
		yield return null;
		totalTimer.Start();
		long markAllPlateformNavMeshLinkDirty = totalTimer.ElapsedMilliseconds;
		MarkAllPlateformNavMeshLinkDirty();
		markAllPlateformNavMeshLinkDirty = totalTimer.ElapsedMilliseconds - markAllPlateformNavMeshLinkDirty;
		totalTimer.Stop();
		yield return null;
		totalTimer.Start();
		long elapsedMilliseconds = totalTimer.ElapsedMilliseconds;
		CharacterLocomotion locomotionSettings = Settings.Get<CharacterLocomotion>();
		foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
		{
			HandleDirtyItem(allItem, locomotionSettings, doDirtyBoundingBox: false);
		}
		elapsedMilliseconds = totalTimer.ElapsedMilliseconds - elapsedMilliseconds;
		DirtyObjectLists.ClearAllDirtyList();
		totalTimer.Stop();
		if (Settings.Get<Loggers>().LogPathfindingManager)
		{
			string text = $"[{Time.frameCount}] Finished Init NavMeshes in {totalTimer.ElapsedMilliseconds}ms\n";
			text += $" - InitTerrainSurfaces: {initTerrainSurfacesTime}ms\n";
			text += $" - CreateFloorSurfaces: {createFloorSurfaces}ms\n";
			text += $" - BuildNavMeshes: {buildNavMeshes}ms\n";
			text += $" - RegisterNavMeshLinksTime: {registerNavMeshLinksTime}ms\n";
			text += $" - MarkAllPlateformNavMeshLinkDirty: {markAllPlateformNavMeshLinkDirty}ms\n";
			text += $" - DirtyAllItem: {elapsedMilliseconds}ms\n";
			Logger<PathfindingManager>.GetLogger()?.LogMsg(text, "InitNavMeshesEnumerable", 181, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
		}
		CurrentNavMeshState = NavMeshState.Idle;
	}

	private void InitTerrainSurfaces()
	{
		_terrainSurfaces = new List<NavMeshSurface>();
		foreach (TerrainChunkItem item in TerrainManager.Instance.Chunks.GetChunksEnumerator())
		{
			NavMeshSurface component = item.Chunk.GetComponent<NavMeshSurface>();
			if (component == null)
			{
				UnityEngine.Debug.LogError("Terrain chunk " + item.Chunk.name + " has no NavMeshSurface");
			}
			else
			{
				_terrainSurfaces.Add(component);
			}
		}
	}

	private void BuildNavMeshes()
	{
		foreach (NavMeshSurface terrainSurface in _terrainSurfaces)
		{
			terrainSurface.BuildNavMesh();
		}
		foreach (KeyValuePair<ulong, NavMeshSurface> lotSurface in _lotSurfaces)
		{
			lotSurface.Value.BuildNavMesh();
		}
	}

	public void SetTerrainChunkDirty(TerrainChunk terrainChunk)
	{
		if (terrainChunk != null)
		{
			DirtyNavmeshLists.MarkDirtyTerrainChunk(terrainChunk);
		}
	}

	public void SetTerrainDirtyAt(Vector3 position)
	{
		TerrainChunkItem terrainChunkAtWorldPosition = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(position);
		if (terrainChunkAtWorldPosition != null)
		{
			DirtyNavmeshLists.MarkDirtyTerrainChunk(terrainChunkAtWorldPosition.Chunk);
		}
	}

	public void HandleDirtyBoundingBox(BoundingBox boundingBox)
	{
		TerrainChunkItem terrainChunkAtWorldPosition = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(boundingBox.BottomLeftBack);
		TerrainChunkItem terrainChunkAtWorldPosition2 = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(boundingBox.BottomRightBack);
		TerrainChunkItem terrainChunkAtWorldPosition3 = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(boundingBox.BottomRightFront);
		TerrainChunkItem terrainChunkAtWorldPosition4 = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(boundingBox.BottomLeftFront);
		if (terrainChunkAtWorldPosition != null)
		{
			DirtyNavmeshLists.MarkDirtyTerrainChunk(terrainChunkAtWorldPosition.Chunk);
		}
		if (terrainChunkAtWorldPosition2 != null)
		{
			DirtyNavmeshLists.MarkDirtyTerrainChunk(terrainChunkAtWorldPosition2.Chunk);
		}
		if (terrainChunkAtWorldPosition3 != null)
		{
			DirtyNavmeshLists.MarkDirtyTerrainChunk(terrainChunkAtWorldPosition3.Chunk);
		}
		if (terrainChunkAtWorldPosition4 != null)
		{
			DirtyNavmeshLists.MarkDirtyTerrainChunk(terrainChunkAtWorldPosition4.Chunk);
		}
	}

	public void HandleDirtyItem(ItemObjectRoot item, CharacterLocomotion locomotionSettings, bool doDirtyBoundingBox = true)
	{
		if (item == null || item.transform == null)
		{
			return;
		}
		bool flag = ItemAffectNavMeshSurfaces(item, locomotionSettings);
		Transform transform = item.transform.parent;
		if (item.PathfindingImpact == PathfindingImpact.AlwaysBlock || item.PathfindingImpact == PathfindingImpact.CanBeWalkedOn)
		{
			item.SetNavmeshModifierImpact(item.PathfindingImpact);
			if (item.PlacedOnTerrain || item.IsLotLayerItem)
			{
				transform = null;
				NavMeshSurface navMeshSurface = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(item.transform.position)?.Chunk.NavMeshSurface;
				if (navMeshSurface != null)
				{
					DirtyNavmeshLists.AddDirty(navMeshSurface);
				}
			}
			else
			{
				NavMeshSurface orCreateLayerNavMeshSurface = GetOrCreateLayerNavMeshSurface(item.LotPlacedOnGUID, buildNavMeshIfCreating: true);
				DirtyNavmeshLists.AddDirty(orCreateLayerNavMeshSurface);
				transform = orCreateLayerNavMeshSurface.transform;
			}
			item.SetNavmeshModifierImpact(item.PathfindingImpact);
		}
		else if (item.PathfindingImpact != PathfindingImpact.None && (flag || !item.gameObject.activeInHierarchy))
		{
			if (doDirtyBoundingBox)
			{
				BoundingBox worldBoundingBox = item.GetWorldBoundingBox();
				HandleDirtyBoundingBox(worldBoundingBox);
			}
			if (item.PlacedOnTerrain || item.IsLotLayerItem)
			{
				transform = null;
				NavMeshSurface navMeshSurface2 = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(item.transform.position)?.Chunk.NavMeshSurface;
				if (navMeshSurface2 != null)
				{
					DirtyNavmeshLists.AddDirty(navMeshSurface2);
				}
			}
			else
			{
				NavMeshSurface orCreateLayerNavMeshSurface2 = GetOrCreateLayerNavMeshSurface(item.LotPlacedOnGUID, buildNavMeshIfCreating: true);
				DirtyNavmeshLists.AddDirty(orCreateLayerNavMeshSurface2);
				transform = orCreateLayerNavMeshSurface2.transform;
			}
			item.SetNavmeshModifierImpact(item.PathfindingImpact);
		}
		else
		{
			item.SetNavmeshModifierImpact(PathfindingImpact.None);
		}
		if (transform != item.transform.parent)
		{
			item.transform.parent = transform;
		}
	}

	public void HandleDirtySegment(SegmentObject dirtySegmentObject)
	{
		if (dirtySegmentObject == null)
		{
			return;
		}
		if (dirtySegmentObject.LotPlacedOnGUID == 0L)
		{
			dirtySegmentObject.transform.parent = null;
			return;
		}
		NavMeshSurface orCreateLayerNavMeshSurface = GetOrCreateLayerNavMeshSurface(dirtySegmentObject.LotPlacedOnGUID, buildNavMeshIfCreating: true);
		DirtyNavmeshLists.AddDirty(orCreateLayerNavMeshSurface);
		dirtySegmentObject.transform.parent = orCreateLayerNavMeshSurface.transform;
		if (dirtySegmentObject.Layer == 0)
		{
			if (dirtySegmentObject.IsCurved)
			{
				foreach (Vector3 segmentPoint in dirtySegmentObject.SegmentPoints)
				{
					SetTerrainDirtyAt(segmentPoint);
				}
			}
			else
			{
				SetTerrainDirtyAt(dirtySegmentObject.NodeA.Position);
				SetTerrainDirtyAt(dirtySegmentObject.NodeB.Position);
			}
		}
		if (!(dirtySegmentObject is SegmentWallObject item))
		{
			return;
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.IsGlobal || !(allZone is ZoneWallObject zoneWallObject))
			{
				continue;
			}
			DirtyZoneWallObjectStiches orAddDirtyZoneWallObject = DirtyNavmeshLists.GetOrAddDirtyZoneWallObject(zoneWallObject);
			if (orAddDirtyZoneWallObject.AllPlaformDirty)
			{
				continue;
			}
			foreach (ZoneSegment segment in allZone.Segments)
			{
				if (dirtySegmentObject == segment.Segment)
				{
					orAddDirtyZoneWallObject.AllPlaformDirty = true;
					orAddDirtyZoneWallObject.SegmentWallObject.AddUnique(item);
					break;
				}
			}
		}
	}

	private bool ShouldHaveNavMeshLinks(SegmentWallSectionObject segmentWallSectionObject)
	{
		if (segmentWallSectionObject.StartHeight > 0)
		{
			return true;
		}
		return false;
	}

	public void HandleDirtyZoneWalls(ZoneWallObject dirtyZoneWall)
	{
		if (dirtyZoneWall.LotPlacedOnGUID == 0L || dirtyZoneWall == null)
		{
			return;
		}
		NavMeshSurface orCreateLayerNavMeshSurface = GetOrCreateLayerNavMeshSurface(dirtyZoneWall.LotPlacedOnGUID, buildNavMeshIfCreating: true);
		DirtyNavmeshLists.AddDirty(orCreateLayerNavMeshSurface);
		dirtyZoneWall.transform.parent = orCreateLayerNavMeshSurface.transform;
		DirtyZoneWallObjectStiches orAddDirtyZoneWallObject = DirtyNavmeshLists.GetOrAddDirtyZoneWallObject(dirtyZoneWall);
		orAddDirtyZoneWallObject.AllPlaformDirty = true;
		orAddDirtyZoneWallObject.AllSegmentDirty = true;
		foreach (ZoneSegment segment in dirtyZoneWall.Segments)
		{
			DirtyObjectLists.SegmentOnNavmesh.AddUnique(segment.Segment);
		}
	}

	public bool ItemAffectNavMeshSurfaces(ItemObjectRoot item, CharacterLocomotion locomotionSettings, StringBuilder debugBuilder = null)
	{
		if (item.PathfindingImpact == PathfindingImpact.None)
		{
			debugBuilder?.AppendLine("Item is set to not impact pathfinding.");
			return false;
		}
		if (item.PathfindingImpact == PathfindingImpact.AlwaysBlock)
		{
			debugBuilder?.AppendLine("Item is set to always block pathfinding.");
			return true;
		}
		if (item.FloorPlacedOn != null)
		{
			Vector3 vector = item.CubeTransform.transform.rotation * item.CubeTransform.FinalSize;
			if (debugBuilder != null)
			{
				debugBuilder.AppendLine("Using Placed on floor Rules.");
				debugBuilder.AppendLine($" - Y height is {Mathf.Abs(vector.y)} and FloorObstaclesMinimumHeight is {locomotionSettings.FloorObstaclesMinimumHeight}:");
				if (Mathf.Abs(vector.y) >= locomotionSettings.FloorObstaclesMinimumHeight)
				{
					debugBuilder.AppendLine("     - TRUE : Item big enough in y to be an obstacle.");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE : Item is too small in y to be an obstacle.");
				}
			}
			return Mathf.Abs(vector.y) >= locomotionSettings.FloorObstaclesMinimumHeight;
		}
		if (item.PlacedOnTerrain || item.IsLotLayerItem)
		{
			Vector3 vector2 = item.CubeTransform.transform.rotation * item.CubeTransform.FinalSize;
			if (debugBuilder != null)
			{
				debugBuilder.AppendLine("Using Placed on terrain Rules.");
				debugBuilder.AppendLine($" - Y height is {Mathf.Abs(vector2.y)} and FloorObstaclesMinimumHeight is {locomotionSettings.FloorObstaclesMinimumHeight}:");
				if (Mathf.Abs(vector2.y) >= locomotionSettings.FloorObstaclesMinimumHeight)
				{
					debugBuilder.AppendLine("     - TRUE : Item big enough in y to be an obstacle.");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE : Item is too small in y to be an obstacle.");
				}
			}
			return Mathf.Abs(vector2.y) >= locomotionSettings.FloorObstaclesMinimumHeight;
		}
		if (item.IsCeilingItem)
		{
			Vector3 vector3 = item.CubeTransform.transform.rotation * item.CubeTransform.FinalSize;
			if (debugBuilder != null)
			{
				debugBuilder.AppendLine("Using Ceiling Rules.");
				debugBuilder.AppendLine($" - Y height is {Mathf.Abs(vector3.y)} and CeilingObstaclesMinimumHeight is {locomotionSettings.CeilingObstaclesMinimumHeight}:");
				if (Mathf.Abs(vector3.y) >= locomotionSettings.CeilingObstaclesMinimumHeight)
				{
					debugBuilder.AppendLine("     - TRUE : Item big enough in y to be an obstacle.");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE : Item is too small in y to be an obstacle.");
				}
			}
			return Mathf.Abs(vector3.y) >= locomotionSettings.CeilingObstaclesMinimumHeight;
		}
		if (item.IsWallItem)
		{
			if (item.TryGetComponent<ItemObjectDoor>(out var _))
			{
				if (debugBuilder != null)
				{
					debugBuilder.AppendLine("Using Door Rules.");
					debugBuilder.AppendLine(" - Door is a door:");
					debugBuilder.AppendLine("     - TRUE : Item is a door.");
				}
				return true;
			}
			float depthFromWall = item.GetDepthFromWall();
			if (debugBuilder != null)
			{
				debugBuilder.AppendLine("Using Wall Rules.");
				debugBuilder.AppendLine($" - If WallOffset {item.WallOffset.sqrMagnitude} > 0:");
				if (item.WallOffset.sqrMagnitude > 0f)
				{
					debugBuilder.AppendLine("     - TRUE : Item is far enough from the wall to be an obstacle.");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE : Item is too close to the wall to be an obstacle.");
				}
				debugBuilder.AppendLine($" - Depth from wall is {depthFromWall} and WallObstaclesMinimumDepth is {locomotionSettings.WallObstaclesMinimumDepth}:");
				if (depthFromWall >= locomotionSettings.WallObstaclesMinimumDepth)
				{
					debugBuilder.AppendLine("     - TRUE : Item's depth is deep enough from the wall to be an obstacle.");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE : Item's depth is too shallow from the wall to be an obstacle.");
				}
				debugBuilder.AppendLine(" - If it's not placed on a wall :");
				if (item.WallSectionPlacedOn == null)
				{
					debugBuilder.AppendLine("     - TRUE : Item is not placed on a wall.");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE : Item is placed on a wall.");
				}
				debugBuilder.AppendLine(" - If is Center To Wall Thickness :");
				if (item.CenterToWallThickness)
				{
					debugBuilder.AppendLine("     - TRUE");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE");
				}
			}
			if (!(item.WallSectionPlacedOn == null) && !(item.WallOffset.sqrMagnitude > 0f) && !(depthFromWall >= locomotionSettings.WallObstaclesMinimumDepth))
			{
				return item.CenterToWallThickness;
			}
			return true;
		}
		if (item.ItemAttachedTo != null)
		{
			Vector3 vector4 = item.CubeTransform.transform.rotation * item.CubeTransform.FinalSize;
			if (debugBuilder != null)
			{
				debugBuilder.AppendLine("Item is attached but using Placed on floor Rules.");
				debugBuilder.AppendLine($" - Y height is {Mathf.Abs(vector4.y)} and FloorObstaclesMinimumHeight is {locomotionSettings.FloorObstaclesMinimumHeight}:");
				if (Mathf.Abs(vector4.y) >= locomotionSettings.FloorObstaclesMinimumHeight)
				{
					debugBuilder.AppendLine("     - TRUE : Item big enough in y to be an obstacle.");
				}
				else
				{
					debugBuilder.AppendLine("     - FALSE : Item is too small in y to be an obstacle.");
				}
			}
			return Mathf.Abs(vector4.y) >= locomotionSettings.FloorObstaclesMinimumHeight;
		}
		if (item.ItemPlacedOn != null)
		{
			if (item.ItemPlacedOn.PathfindingImpact == PathfindingImpact.CanBeWalkedOn)
			{
				Vector3 vector5 = item.CubeTransform.transform.rotation * item.CubeTransform.FinalSize;
				if (debugBuilder != null)
				{
					debugBuilder.AppendLine("Using Item Placed on Item Rules.");
					debugBuilder.AppendLine($" - ItemPlacedOn PathfindingImpact is {item.ItemPlacedOn.PathfindingImpact}:");
					debugBuilder.AppendLine("     - TRUE : ItemPlacedOn can be walked on.");
					debugBuilder.AppendLine($" - Y height is {Mathf.Abs(vector5.y)} and FloorObstaclesMinimumHeight is {locomotionSettings.FloorObstaclesMinimumHeight}:");
					if (Mathf.Abs(vector5.y) >= locomotionSettings.FloorObstaclesMinimumHeight)
					{
						debugBuilder.AppendLine("     - TRUE : Item big enough in y to be an obstacle.");
					}
					else
					{
						debugBuilder.AppendLine("     - FALSE : Item is too small in y to be an obstacle.");
					}
				}
				return Mathf.Abs(vector5.y) >= locomotionSettings.FloorObstaclesMinimumHeight;
			}
			if (debugBuilder != null)
			{
				debugBuilder.AppendLine("Using Item Placed on Item Rules.");
				debugBuilder.AppendLine($" - ItemPlacedOn PathfindingImpact is {item.ItemPlacedOn.PathfindingImpact}:");
				debugBuilder.AppendLine("     - FALSE : ItemPlacedOn cannot be walked on.");
			}
			return false;
		}
		debugBuilder?.AppendLine("Nothing special, returning false.");
		return false;
	}

	private void CreateFloorSurfaces()
	{
		_ = UnityLayersManager.Instance;
		foreach (IGrouping<ulong, ZoneObject> item in from x in ZoneManager.Instance.AllZones
			group x by x.LotPlacedOnGUID)
		{
			if (item.Key == 0L)
			{
				continue;
			}
			NavMeshSurface orCreateLayerNavMeshSurface = GetOrCreateLayerNavMeshSurface(item.Key, buildNavMeshIfCreating: false);
			DirtyNavmeshLists.AddDirty(orCreateLayerNavMeshSurface);
			foreach (ZoneObject item2 in item)
			{
				item2.gameObject.transform.parent = orCreateLayerNavMeshSurface.transform;
				foreach (ZoneSegment segment in item2.Segments)
				{
					segment.Segment.transform.parent = orCreateLayerNavMeshSurface.transform;
				}
			}
		}
		foreach (IGrouping<ulong, SegmentWallObject> item3 in from SegmentWallObject x in from x in SegmentManager.Instance.AllSegments
				where x.SegmentType == SegmentTypes.Wall
				where x.transform.parent == null
				select x
			group x by x.LotPlacedOnGUID)
		{
			if (item3.Key == 0L)
			{
				continue;
			}
			NavMeshSurface orCreateLayerNavMeshSurface2 = GetOrCreateLayerNavMeshSurface(item3.Key, buildNavMeshIfCreating: false);
			DirtyNavmeshLists.AddDirty(orCreateLayerNavMeshSurface2);
			foreach (SegmentWallObject item4 in item3)
			{
				item4.transform.parent = orCreateLayerNavMeshSurface2.transform;
			}
		}
	}

	private NavMeshSurface GetOrCreateLayerNavMeshSurface(ulong lotGUID, bool buildNavMeshIfCreating)
	{
		if (_lotSurfaces.TryGetValue(lotGUID, out var value))
		{
			return value;
		}
		value = CreateLotBuildingNavMeshSurface(lotGUID);
		_lotSurfaces.Add(lotGUID, value);
		if (buildNavMeshIfCreating)
		{
			value.BuildNavMesh();
		}
		return value;
	}

	private NavMeshSurface CreateLotBuildingNavMeshSurface(ulong lotGUID)
	{
		NavMeshSurface navMeshSurface = new GameObject($"NavMeshSurface lot {lotGUID}").AddComponent<NavMeshSurface>();
		navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
		navMeshSurface.layerMask = UnityLayersManager.Instance.GameObjects.SurfaceLayerMask;
		navMeshSurface.defaultArea = UnityLayersManager.Instance.NavmeshArea.Floor;
		navMeshSurface.collectObjects = CollectObjects.Children;
		return navMeshSurface;
	}

	private void MarkAllPlateformNavMeshLinkDirty()
	{
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!allZone.IsGlobal && allZone is ZoneWallObject zoneWallObject)
			{
				DirtyZoneWallObjectStiches orAddDirtyZoneWallObject = DirtyNavmeshLists.GetOrAddDirtyZoneWallObject(zoneWallObject);
				orAddDirtyZoneWallObject.AllPlaformDirty = true;
				orAddDirtyZoneWallObject.AllSegmentDirty = true;
			}
		}
	}

	public void CreateStitchExperimental(Vector3 start, Vector3 end, float stichWidth, float sitchDistance)
	{
		Vector3 vector = (end - start).normalized * stichWidth;
		Vector3 vector2 = Vector3.Cross(vector, Vector3.up).normalized * sitchDistance;
		int num = (int)((end - start).magnitude / stichWidth);
		Vector3 vector3 = start;
		float num2 = 0f;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector4 = start + vector * i;
			NavMesh.SamplePosition(vector4, out var hit, 0.2f, -1);
			if (hit.hit)
			{
				num2 += stichWidth;
				flag = false;
				continue;
			}
			if (flag)
			{
				vector3 = vector4 + vector;
				num2 = 0f;
				continue;
			}
			flag = true;
			num2 -= stichWidth;
			if (num2 > 0f)
			{
				Vector3 vector5 = vector3 + vector * (num2 / 2f);
				Vector3 vector6 = vector5;
				NavMeshLink navMeshLink = new GameObject("NavMeshLink " + vector6.ToString()).AddComponent<NavMeshLink>();
				navMeshLink.transform.position = vector5;
				navMeshLink.startPoint = vector2;
				navMeshLink.endPoint = -vector2;
				navMeshLink.width = num2;
				navMeshLink.costModifier = 1;
				navMeshLink.bidirectional = true;
			}
			num2 = 0f;
			vector3 = vector4 + vector;
		}
		num2 -= stichWidth;
		if (num2 > 0f)
		{
			Vector3 vector7 = vector3 + vector * (num2 / 2f);
			Vector3 vector6 = vector7;
			NavMeshLink navMeshLink2 = new GameObject("NavMeshLink " + vector6.ToString()).AddComponent<NavMeshLink>();
			navMeshLink2.transform.position = vector7;
			navMeshLink2.startPoint = vector2;
			navMeshLink2.endPoint = -vector2;
			navMeshLink2.width = num2;
			navMeshLink2.costModifier = 1;
			navMeshLink2.bidirectional = true;
		}
	}

	public void CreateTerrainStitch(Vector3 start, Vector3 end, float stichWidth, float sitchDistance, int areaMask, List<NavMeshLink> listToAddTo, Transform parent)
	{
		Vector3 vector = (end - start).normalized * stichWidth;
		Vector3 vector2 = Vector3.Cross(vector, Vector3.up).normalized * sitchDistance;
		TerrainManager instance = TerrainManager.Instance;
		int num = (int)((end - start).magnitude / stichWidth);
		for (int i = 0; i < num; i++)
		{
			Vector3 vector3 = start + vector * ((float)i + 0.5f);
			float heightAtWorldPosition = instance.GetHeightAtWorldPosition(vector3);
			vector3.y = heightAtWorldPosition;
			NavMesh.SamplePosition(vector3, out var hit, 1.2f, areaMask);
			vector3.y = hit.position.y;
			if (hit.hit)
			{
				Vector3 vector4 = vector3;
				NavMeshLink navMeshLink = new GameObject("NavMeshLink " + vector4.ToString()).AddComponent<NavMeshLink>();
				navMeshLink.transform.position = vector3;
				navMeshLink.transform.parent = parent;
				navMeshLink.startPoint = vector2;
				navMeshLink.endPoint = -vector2;
				navMeshLink.width = 0.1f;
				navMeshLink.costModifier = 1;
				navMeshLink.bidirectional = true;
				listToAddTo.Add(navMeshLink);
			}
		}
	}

	public IEnumerator UpdateDirtyNavMeshesEnumerable()
	{
		CurrentNavMeshState = NavMeshState.UpdatingNavMeshSurfaces;
		Stopwatch totalTimer = new Stopwatch();
		totalTimer.Start();
		string text = "";
		foreach (NavMeshSurface surface in DirtyNavmeshLists.Surfaces)
		{
			if (surface != null)
			{
				text = text + surface.name + ", ";
			}
		}
		Logger<PathfindingManager>.GetLogger()?.LogMsg($"Starting Update Navmeshes with {DirtyNavmeshLists.Surfaces.Count} dirty surfaces ({text}).", "UpdateDirtyNavMeshesEnumerable", 743, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
		long updateDirtyLinkStiches = totalTimer.ElapsedMilliseconds;
		UpdateDirtyLinkStiches();
		updateDirtyLinkStiches = totalTimer.ElapsedMilliseconds - updateDirtyLinkStiches;
		long updateDirtyNavMeshesSurfacesTime = totalTimer.ElapsedMilliseconds;
		yield return StartCoroutine(UpdateDirtyNavMeshesSurfaces());
		while (RemainingNavMeshSurfaceToUpdate > 0)
		{
			totalTimer.Stop();
			yield return null;
			totalTimer.Start();
		}
		updateDirtyNavMeshesSurfacesTime = totalTimer.ElapsedMilliseconds - updateDirtyNavMeshesSurfacesTime;
		long elapsedMilliseconds = totalTimer.ElapsedMilliseconds;
		UpdateNavMeshLinks();
		elapsedMilliseconds = totalTimer.ElapsedMilliseconds - elapsedMilliseconds;
		long elapsedMilliseconds2 = totalTimer.ElapsedMilliseconds;
		UpdateTerrainChunkNavMeshLink();
		elapsedMilliseconds2 = totalTimer.ElapsedMilliseconds - elapsedMilliseconds2;
		totalTimer.Stop();
		if (Settings.Get<Loggers>().LogPathfindingManager)
		{
			string text2 = $"Finished Update NavMeshes in {totalTimer.ElapsedMilliseconds}ms\n";
			text2 += $" - UpdateDirtyLinkStiches: {updateDirtyLinkStiches}ms\n";
			text2 += $" - UpdateDirtyNavMeshesSurfaces: {updateDirtyNavMeshesSurfacesTime}ms\n";
			text2 += $" - UpdateTerrainChunkNavMeshStiches: {elapsedMilliseconds2}ms\n";
			text2 += $" - UpdateNavMeshLinks: {elapsedMilliseconds}ms\n";
			Logger<PathfindingManager>.GetLogger()?.LogMsg(text2, "UpdateDirtyNavMeshesEnumerable", 776, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
		}
		CurrentNavMeshState = NavMeshState.Idle;
		NavMeshUpdateEnumerable = null;
	}

	private void UpdateNavMeshLinks()
	{
		foreach (ItemObjectDoor door in ItemManager.Instance.Doors)
		{
			door.UpdateDoorNavmeshLink();
		}
		foreach (PathLink item in NavMeshLinkList.GetEnumerator())
		{
			if (item.ItemObjectNavMeshLink != null)
			{
				item.ItemObjectNavMeshLink.UpdateLink();
			}
		}
	}

	private IEnumerator RefreshNavMeshSurface(NavMeshSurface surface)
	{
		List<NavMeshBuildSource> sources = surface.CollectSources();
		NavMeshData data = surface.navMeshData;
		AsyncOperation async = NavMeshBuilder.UpdateNavMeshDataAsync(data, surface.GetBuildSettings(), sources, surface.GetBounds());
		while (!async.isDone)
		{
			yield return null;
		}
		surface.navMeshData = data;
		surface.AddData();
		RemainingNavMeshSurfaceToUpdate--;
	}

	private IEnumerator UpdateDirtyNavMeshesSurfaces()
	{
		RemainingNavMeshSurfaceToUpdate = DirtyNavmeshLists.Surfaces.Count;
		for (int i = DirtyNavmeshLists.Surfaces.Count - 1; i >= 0; i--)
		{
			NavMeshSurface navMeshSurface = DirtyNavmeshLists.Surfaces[i];
			if (navMeshSurface == null)
			{
				RemainingNavMeshSurfaceToUpdate--;
			}
			else
			{
				yield return StartCoroutine(RefreshNavMeshSurface(navMeshSurface));
			}
		}
		DirtyNavmeshLists.Surfaces.Clear();
	}

	private void UpdateTerrainChunkNavMeshLink()
	{
		TerrainManager instance = TerrainManager.Instance;
		int areaMask = 1 << UnityLayersManager.Instance.NavmeshArea.Terrain;
		float heightMapsPointSpacing = instance.Chunks.HeightMapsPointSpacing;
		foreach (TerrainChunk terrainChunksStich in DirtyNavmeshLists.TerrainChunksStiches)
		{
			float num = (float)terrainChunksStich.HeightSize.x * heightMapsPointSpacing;
			float num2 = (float)terrainChunksStich.HeightSize.y * heightMapsPointSpacing;
			float num3 = (float)terrainChunksStich.IndexCoords.x * num;
			float num4 = (float)terrainChunksStich.IndexCoords.y * num2;
			TerrainChunkItem terrainChunkAtIndex = instance.Chunks.GetTerrainChunkAtIndex(new int2(terrainChunksStich.IndexCoords.x, terrainChunksStich.IndexCoords.y + 1));
			TerrainChunkItem terrainChunkAtIndex2 = instance.Chunks.GetTerrainChunkAtIndex(new int2(terrainChunksStich.IndexCoords.x + 1, terrainChunksStich.IndexCoords.y));
			foreach (NavMeshLink item in terrainChunksStich.NavMeshLinksTop)
			{
				item.enabled = false;
				UnityEngine.Object.Destroy(item.gameObject);
			}
			foreach (NavMeshLink item2 in terrainChunksStich.NavMeshLinksRight)
			{
				item2.enabled = false;
				UnityEngine.Object.Destroy(item2.gameObject);
			}
			terrainChunksStich.NavMeshLinksTop.Clear();
			terrainChunksStich.NavMeshLinksRight.Clear();
			if (terrainChunkAtIndex != null)
			{
				CreateTerrainStitch(new Vector3(num3, 0f, num4 + num2), new Vector3(num3 + num, 0f, num4 + num2), StitchWidth, StitchDistance, areaMask, terrainChunksStich.NavMeshLinksTop, terrainChunksStich.transform);
			}
			if (terrainChunkAtIndex2 != null)
			{
				CreateTerrainStitch(new Vector3(num3 + num, 0f, num4), new Vector3(num3 + num, 0f, num4 + num2), StitchWidth, StitchDistance, areaMask, terrainChunksStich.NavMeshLinksRight, terrainChunksStich.transform);
			}
		}
	}

	public void OnZoneObjectDestroyed(ZoneWallObject zoneWallObject)
	{
		foreach (ZoneWallPlatformObject platform in zoneWallObject.Platforms)
		{
			PoolNavMeshLinks(platform.NavMeshPathLinks);
		}
		if (_lotSurfaces.TryGetValue(zoneWallObject.LotPlacedOnGUID, out var value))
		{
			DirtyNavmeshLists.AddDirty(value);
		}
	}

	private void UpdateDirtyLinkStiches()
	{
		CurrentNavMeshState = NavMeshState.UpdatingNavMeshLinks;
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		Wall wall = Settings.Get<Wall>();
		StepsSettings stepsSettings = new StepsSettings((float)characterLocomotion.MinHeightStepsUpForLocomotion * wall.StepHeight, (float)characterLocomotion.MaxHeightStepsDownForLocomotion * wall.StepHeight, wall.ThicknessUnits / 2f);
		Stopwatch stopwatch = new Stopwatch();
		foreach (KeyValuePair<ZoneWallObject, DirtyZoneWallObjectStiches> dirtyZoneWall in DirtyNavmeshLists.ZoneWallObjectStiches)
		{
			for (int num = dirtyZoneWall.Key.Platforms.Count - 1; num >= 0; num--)
			{
				if (dirtyZoneWall.Key.Platforms[num] == null || dirtyZoneWall.Key.Platforms[num].gameObject == null)
				{
					dirtyZoneWall.Key.Platforms.RemoveAt(num);
				}
			}
			foreach (ZoneWallPlatformObject platform in dirtyZoneWall.Key.Platforms)
			{
				if (!platform.gameObject.activeSelf)
				{
					PoolNavMeshLinks(platform.NavMeshPathLinks);
				}
			}
			stopwatch.Start();
			List<HeightPlateform> list = (from zoneWallPlatformObject in dirtyZoneWall.Key.Platforms
				where zoneWallPlatformObject.gameObject.activeSelf || zoneWallPlatformObject.IsCeiling
				orderby zoneWallPlatformObject.Height
				orderby zoneWallPlatformObject.IsCeiling
				select zoneWallPlatformObject.IsCeiling ? new HeightPlateform((dirtyZoneWall.Key.Segments[0].Segment as SegmentWallObject).Height, zoneWallPlatformObject) : new HeightPlateform(zoneWallPlatformObject.Height, zoneWallPlatformObject)).ToList();
			stopwatch.Stop();
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				ZoneWallPlatformObject plateform = list[num2].Plateform;
				new Vector3((float)num2 * 0.1f, 0f, 0f);
				if (dirtyZoneWall.Value.AllPlaformDirty || dirtyZoneWall.Value.ZoneWallPlatformObject.Contains(plateform))
				{
					HeightPlateform nextPlateform = list[num2 + 1];
					PoolNavMeshLinks(plateform.NavMeshPathLinks);
					if (plateform.gameObject.activeSelf)
					{
						UpdateNavMeshLinks(list[num2], nextPlateform, stepsSettings);
					}
				}
			}
		}
		DirtyNavmeshLists.ZoneWallObjectStiches.Clear();
	}

	private void PoolNavMeshLinks(List<PathLink> navMeshPathLinks)
	{
		foreach (PathLink navMeshPathLink in navMeshPathLinks)
		{
			UnityEngine.Object.Destroy(navMeshPathLink.Link.gameObject);
			NavMeshLinkList.Remove(navMeshPathLink);
		}
		navMeshPathLinks.Clear();
	}

	private void UpdateNavMeshLinks(HeightPlateform plateform, HeightPlateform nextPlateform, StepsSettings stepsSettings)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		bool flag = nextPlateform.Plateform.IsCeiling && !nextPlateform.Plateform.isActiveAndEnabled;
		if (!flag && nextPlateform.HeightStep - plateform.HeightStep < characterLocomotion.MinHeightStepsUpForLocomotion)
		{
			return;
		}
		foreach (ZoneSegment segment in plateform.Plateform.WallZone.Segments)
		{
			if (!(segment.Segment is SegmentWallObject segmentWallObject))
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				if (wallSection.EndHeight > plateform.HeightStep)
				{
					UpdateNavMeshLinks(wallSection, segment, plateform.Plateform, stepsSettings, flag);
					break;
				}
			}
		}
	}

	private void UpdateNavMeshLinks(SegmentWallSectionObject segmentWallSectionObject, ZoneSegment segment, ZoneWallPlatformObject platform, StepsSettings stepsSettings, bool mostRaycastUp)
	{
		if (segmentWallSectionObject.IsEmpty && segment.Segment is SegmentWallObject segmentWallObject)
		{
			float num = 0.2f;
			float num2 = (float)segmentWallObject.Thickness * stepsSettings.wallHalfThickness;
			CreateCurvedPlateformStitch(platform, segment, StitchWidth, num + num2, stepsSettings, mostRaycastUp);
		}
	}

	private void CreateCurvedPlateformStitch(ZoneWallPlatformObject platform, ZoneSegment segment, float stitchWidth, float sitchDistance, StepsSettings stepsSettings, bool mostRaycastUp)
	{
		List<Vector3> segmentPoints = segment.Segment.SegmentPoints;
		float num = stitchWidth / 2f;
		float y = platform.transform.position.y;
		for (int i = 1; i < segmentPoints.Count; i++)
		{
			Vector3 vector = (segment.FromAToB ? segmentPoints[i - 1] : segmentPoints[segmentPoints.Count - i]);
			Vector3 vector2 = (segment.FromAToB ? segmentPoints[i] : segmentPoints[segmentPoints.Count - i - 1]);
			vector.y = y;
			vector2.y = y;
			float num2 = Vector3.Distance(vector, vector2);
			float num3 = num2 + num;
			if (num3 < stitchWidth)
			{
				num += num2;
				continue;
			}
			Vector3 normalized = (vector2 - vector).normalized;
			Vector3 perpendicularDir = Vector3.Cross(normalized, Vector3.up).normalized * sitchDistance;
			while (num3 >= stitchWidth)
			{
				num3 -= stitchWidth;
				vector += normalized * (stitchWidth - num);
				num = 0f;
				CastRayAndCreateLink(platform, vector, perpendicularDir, stepsSettings, mostRaycastUp);
			}
			num += num3;
		}
	}

	public void CreatePlateformStitch(ZoneWallPlatformObject platform, Vector3 start, Vector3 end, float stichWidth, float sitchDistance, StepsSettings stepsSettings, bool mostAlsoRaycastUp)
	{
		Vector3 vector = (end - start).normalized * stichWidth;
		Vector3 perpendicularDir = Vector3.Cross(vector, Vector3.up).normalized * sitchDistance;
		int num = (int)((end - start).magnitude / stichWidth);
		for (int i = 0; i < num; i++)
		{
			Vector3 position = start + vector * ((float)i + 0.5f);
			CastRayAndCreateLink(platform, position, perpendicularDir, stepsSettings, mostAlsoRaycastUp);
		}
	}

	private void CastRayAndCreateLink(ZoneWallPlatformObject platform, Vector3 position, Vector3 perpendicularDir, StepsSettings stepsSettings, bool mostAlsoRaycastUp)
	{
		if (mostAlsoRaycastUp)
		{
			float maxDistance = stepsSettings.minUpStepHeight + 0.01f;
			GroundCastResult groundCastResult = ZoneWallPlatformObjectCastAtWorldPositionByRaycast(position + perpendicularDir * 0.1f, Vector3.up, maxDistance);
			if (groundCastResult.Hit && groundCastResult.HitPosition.y - position.y < stepsSettings.minUpStepHeight)
			{
				return;
			}
			groundCastResult = ZoneWallPlatformObjectCastAtWorldPositionByRaycast(position - perpendicularDir * 0.1f, Vector3.up, maxDistance);
			if (groundCastResult.Hit && groundCastResult.HitPosition.y - position.y < stepsSettings.minUpStepHeight)
			{
				return;
			}
		}
		float maxDistance2 = stepsSettings.maxDownHeight + 0.02f;
		Vector3 position2 = position + perpendicularDir;
		position2.y += 0.01f;
		GroundCastResult groundCastResult2 = GroundCastAtWorldPositionByRaycast(position2, maxDistance2);
		if (groundCastResult2.Hit && !(groundCastResult2.HitPosition.y >= platform.transform.position.y))
		{
			Vector3 vector = position;
			NavMeshLink navMeshLink = new GameObject("NavMeshLink " + vector.ToString()).AddComponent<NavMeshLink>();
			navMeshLink.transform.position = position;
			navMeshLink.startPoint = -perpendicularDir;
			navMeshLink.endPoint = groundCastResult2.HitPosition - position;
			navMeshLink.width = 0.001f;
			navMeshLink.costModifier = 1;
			navMeshLink.bidirectional = true;
			navMeshLink.transform.parent = platform.NavMeshLinkParent;
			PathLink pathLink = new PathLink
			{
				Link = navMeshLink,
				NavMeshLinkType = NavMeshLinkType.PlateformStep
			};
			NavMeshLinkList.Add(pathLink);
			platform.NavMeshPathLinks.Add(pathLink);
		}
	}

	public void AddCharacterAtDoor(AssetCharacter characterAsset, ItemObjectDoor door)
	{
		if (!CharactersAtDoor.TryGetValue(door, out var value))
		{
			value = new List<AssetCharacter>();
			CharactersAtDoor.Add(door, value);
		}
		value.AddUnique(characterAsset);
	}

	public void RemoveCharacterAtDoor(AssetCharacter characterAsset, ItemObjectDoor door)
	{
		if (CharactersAtDoor.TryGetValue(door, out var value))
		{
			value.Remove(characterAsset);
		}
	}

	public void RegisterNavMeshLink(ItemObjectNavMeshLink itemObjectNavMeshLink)
	{
		NavMeshLinkList.Add(itemObjectNavMeshLink);
	}

	public void UnregisterNavMeshLink(ItemObjectNavMeshLink itemObjectNavMeshLink)
	{
		NavMeshLinkList.Remove(itemObjectNavMeshLink);
	}

	public void RegisterDoorNavMeshLink(ItemObjectDoor itemObjectDoor)
	{
		NavMeshLinkList.Add(itemObjectDoor);
	}

	public void UnregisterDoorNavMeshLink(ItemObjectDoor itemObjectDoor)
	{
		NavMeshLinkList.Remove(itemObjectDoor);
	}

	public bool IsItemPathableToPosition(ItemObjectRoot root, Vector3 position, bool checkItemOnItem, UlongAndGuid[] tagsToIgnoreLocatorRaycast = null, bool raycastIgnoreAllItems = false)
	{
		bool flag = false;
		if (!IsPositionOnNavmesh(position))
		{
			if (flag)
			{
				GizmosManager.Instance.DrawLine(position, position + Vector3.up * 0.5f, 10f, Color.red);
				GizmosManager.Instance.DrawText(position + Vector3.up * 0.5f, 10f, "!IsPositionOnNavmesh", Color.red);
			}
			return false;
		}
		Vector3 vector = position;
		vector.y += 0.05f;
		if (root.IsWallItem)
		{
			vector.y = root.CubeTransform.LocalPosition.y;
		}
		ItemObjectRoot spawnedBy = root.SpawnedBy;
		Vector3 vector2 = new Vector3(root.transform.position.x, vector.y, root.transform.position.z);
		Vector3 normalized = (vector2 - vector).normalized;
		float distance = Vector3.Distance(vector2, vector);
		(RaycastHit, ColliderType, GameObject) tuple = RaycastSystem.Cast(vector, normalized, distance, includeTerrain: false, includeFloor: false);
		if (flag)
		{
			GizmosManager.Instance.DrawRay(vector, normalized, distance, 10f, Color.blue);
		}
		if (tuple.Item1.collider == null)
		{
			if (flag)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, Color.green, 0.05f);
			}
			return true;
		}
		GameObject gameObject = tuple.Item1.collider.gameObject;
		GameObject gameObject2 = root.gameObject;
		if (gameObject == gameObject2)
		{
			if (flag)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, Color.green, 0.05f);
			}
			return true;
		}
		if (gameObject2 != gameObject && gameObject.TryGetComponent<ItemObject>(out var component))
		{
			ItemObjectRoot root2 = component.Root;
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(root2.CatalogueGUID);
			if (itemByGUID != null && itemByGUID.Tag != null)
			{
				if (tagsToIgnoreLocatorRaycast != null && Settings.Get<BuildModeCatalogTags>().CompareTagsToTags(tagsToIgnoreLocatorRaycast, itemByGUID.Tag))
				{
					if (flag)
					{
						GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, Color.cyan, 0.05f);
					}
					gameObject2 = root2.gameObject;
				}
				UlongAndGuid[] array = itemByGUID.Tag;
				foreach (UlongAndGuid value in array)
				{
					if (Settings.Get<ItemLocators>().TagsToIgnoreForRaycast.Contains(value))
					{
						if (flag)
						{
							GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, Color.cyan, 0.05f);
						}
						gameObject2 = root2.gameObject;
					}
				}
			}
			if (raycastIgnoreAllItems || root2.PathfindingImpact == PathfindingImpact.CanBeWalkedOn || root2.PathfindingImpact == PathfindingImpact.None)
			{
				gameObject2 = root2.gameObject;
			}
			gameObject = root2.gameObject;
		}
		if (root.IsWallItem && gameObject2 != gameObject && gameObject.TryGetComponent<SegmentWallSectionRenderer>(out var component2))
		{
			SegmentWallSectionObject wallSection = component2.WallSection;
			WallVerticalSectionPartSides wallSideOn = root.WallSideOn;
			if (root.WallSectionPlacedOn == wallSection && wallSideOn == component2.WallSide)
			{
				if (flag)
				{
					GizmosManager.Instance.DrawText(vector, 10f, "Hit Wall " + wallSection.name + "_" + wallSection.Wall.name, Color.cyan);
				}
				gameObject2 = component2.gameObject;
			}
		}
		if (gameObject2 == gameObject)
		{
			if (flag)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, Color.green, 0.05f);
			}
			return true;
		}
		if (checkItemOnItem)
		{
			if (root.TryGetComponent<ItemObjectSpawner>(out var component3))
			{
				if (component3.SpawnedItem != null)
				{
					gameObject2 = component3.SpawnedItem.gameObject;
				}
			}
			else if (spawnedBy != null && spawnedBy.ItemPlacedOn != null)
			{
				gameObject2 = spawnedBy.ItemPlacedOn.gameObject;
			}
			else if (root.ItemPlacedOn != null)
			{
				gameObject2 = root.ItemPlacedOn.gameObject;
			}
		}
		if (gameObject2.TryGetComponent<ItemObjectRoot>(out var component4) && (component4.PathfindingImpact == PathfindingImpact.CanBeWalkedOn || component4.PathfindingImpact == PathfindingImpact.None))
		{
			if (flag)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, new Color(0.1f, 1f, 0.1f), 0.05f);
			}
			return true;
		}
		if (spawnedBy != null && gameObject != spawnedBy.gameObject)
		{
			if (flag)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, new Color(1f, 0.7f, 0f), 0.05f);
				GizmosManager.Instance.DrawText(position + Vector3.up, 10f, "Hits " + gameObject.name, new Color(1f, 0.7f, 0f));
			}
			return false;
		}
		if (gameObject2 != gameObject)
		{
			if (flag)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, new Color(1f, 0.5f, 0f), 0.05f);
				GizmosManager.Instance.DrawText(position + Vector3.up, 10f, "Checking " + gameObject2.name + " and hits " + gameObject.name, new Color(1f, 0.5f, 0f));
			}
			return false;
		}
		if (flag)
		{
			GizmosManager.Instance.DrawLineFromPointToVectorUp(position, 10f, Color.green, 0.05f);
		}
		return true;
	}

	public static bool IsPositionOnNavmesh(Vector3 position)
	{
		NavMesh.SamplePosition(position, out var hit, 0.1f, -1);
		return hit.hit;
	}

	public static GroundCastResult GroundCastAtWorldPositionByRaycast(Vector3 position, float maxDistance = 1f, int layers = 0)
	{
		if (layers == 0)
		{
			layers = RaycastSystem.GenerateMask(includeTerrain: true, includeFloor: true, includeWalls: false, includeObjects: true, includeResizeWidget: false, includeUnraycastableObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: true);
		}
		if (!Physics.Raycast(position + Vector3.up * 0.05f, Vector3.down, out var hitInfo, maxDistance + 0.01f, layers))
		{
			return default(GroundCastResult);
		}
		RaycastTarget component = hitInfo.collider.GetComponent<RaycastTarget>();
		if (component.ColliderType == ColliderType.Terrain)
		{
			return new GroundCastResult
			{
				Hit = true,
				HitPosition = hitInfo.point,
				IsTerrain = true
			};
		}
		ZoneWallPlatformObject componentInParent = component.GetComponentInParent<ZoneWallPlatformObject>();
		if (componentInParent != null)
		{
			return new GroundCastResult
			{
				Hit = true,
				HitPosition = hitInfo.point,
				IsTerrain = false,
				ZoneWallPlatformObject = componentInParent,
				ZoneObject = componentInParent.WallZone
			};
		}
		ZoneWallObject componentInParent2 = component.GetComponentInParent<ZoneWallObject>();
		if (componentInParent2 != null)
		{
			return new GroundCastResult
			{
				Hit = true,
				HitPosition = hitInfo.point,
				IsTerrain = false,
				ZoneObject = componentInParent2,
				ZoneWallPlatformObject = componentInParent
			};
		}
		ItemObjectRoot componentInParent3 = component.GetComponentInParent<ItemObjectRoot>();
		if (componentInParent3 != null)
		{
			if (componentInParent3.PathfindingImpact == PathfindingImpact.CanBeWalkedOn)
			{
				return new GroundCastResult
				{
					Hit = true,
					HitPosition = hitInfo.point,
					ObjectRoot = componentInParent3
				};
			}
			return new GroundCastResult
			{
				Hit = true,
				HitPosition = hitInfo.point,
				IsTerrain = true
			};
		}
		return default(GroundCastResult);
	}

	public static GroundCastResult ZoneWallPlatformObjectCastAtWorldPositionByRaycast(Vector3 position, Vector3 direction, float maxDistance = 1f)
	{
		UnityLayersManager instance = UnityLayersManager.Instance;
		if (!Physics.Raycast(position, direction, out var hitInfo, maxDistance, instance.AllFloorsLayerMask))
		{
			return default(GroundCastResult);
		}
		ZoneWallPlatformObject componentInParent = hitInfo.collider.GetComponent<RaycastTarget>().GetComponentInParent<ZoneWallPlatformObject>();
		if (componentInParent != null)
		{
			return new GroundCastResult
			{
				Hit = true,
				HitPosition = hitInfo.point,
				IsTerrain = false,
				ZoneWallPlatformObject = componentInParent,
				ZoneObject = componentInParent.WallZone
			};
		}
		return default(GroundCastResult);
	}

	private static GroundCastResult PathableCastAtWorldPositionByNavMesh(Vector3 position, float maxDisplacementFromPosition)
	{
		UnityLayersManager instance = UnityLayersManager.Instance;
		if (NavMesh.SamplePosition(position, out var hit, maxDisplacementFromPosition, 1 << instance.NavmeshArea.Floor))
		{
			if (!Physics.Raycast(hit.position + Vector3.one * 0.1f, Vector3.down, out var hitInfo, 0.2f, instance.AllFloorsLayerMask))
			{
				return default(GroundCastResult);
			}
			RaycastTarget component = hitInfo.collider.GetComponent<RaycastTarget>();
			ZoneWallObject componentInParent = component.GetComponentInParent<ZoneWallObject>();
			if (componentInParent == null)
			{
				return default(GroundCastResult);
			}
			ZoneWallPlatformObject component2 = component.GetComponent<ZoneWallPlatformObject>();
			return new GroundCastResult
			{
				Hit = true,
				HitPosition = hitInfo.point,
				IsTerrain = false,
				ZoneObject = componentInParent,
				ZoneWallPlatformObject = component2
			};
		}
		if (NavMesh.SamplePosition(position, out hit, maxDisplacementFromPosition, 1 << instance.NavmeshArea.Terrain))
		{
			return new GroundCastResult
			{
				Hit = true,
				HitPosition = hit.position,
				IsTerrain = true
			};
		}
		return default(GroundCastResult);
	}

	public static Vector3 GetAproximatePositionOnPathOfDistance(Vector3 startPosition, List<PathNode> nodes, float distance)
	{
		float num = 0f;
		for (int i = 0; i <= nodes.Count - 1; i++)
		{
			PathNode pathNode = nodes[i];
			float num2 = Vector3.Distance(startPosition, pathNode.Position);
			if (num + num2 > distance)
			{
				float num3 = distance - num;
				Vector3 normalized = (pathNode.Position - startPosition).normalized;
				return startPosition + normalized * num3;
			}
			num += num2;
		}
		return nodes[nodes.Count - 1].Position;
	}

	public (Vector3 position, bool found) GetClosestPositionOnNavMesh(Vector3 position)
	{
		if (NavMesh.SamplePosition(position, out var hit, 0.4f, -1))
		{
			return (position: hit.position, found: true);
		}
		if (NavMesh.SamplePosition(position, out hit, 1f, -1))
		{
			return (position: hit.position, found: true);
		}
		if (NavMesh.SamplePosition(position, out hit, 3f, -1))
		{
			return (position: hit.position, found: true);
		}
		if (NavMesh.SamplePosition(position, out hit, 6f, -1))
		{
			return (position: hit.position, found: true);
		}
		if (NavMesh.SamplePosition(position, out hit, 40f, -1))
		{
			return (position: hit.position, found: true);
		}
		if (NavMesh.SamplePosition(position, out hit, 100f, -1))
		{
			return (position: hit.position, found: true);
		}
		return (position: position, found: false);
	}

	public (Vector3 position, bool found) GetClosestPositionOnNavMeshSmallRadius(Vector3 position)
	{
		if (NavMesh.SamplePosition(position, out var hit, 0.4f, -1))
		{
			return (position: hit.position, found: true);
		}
		if (NavMesh.SamplePosition(position, out hit, 1f, -1))
		{
			return (position: hit.position, found: true);
		}
		return (position: position, found: false);
	}

	public void Unstuck(AssetCharacter characterAsset)
	{
		if (characterAsset.Data.CarriedByCharacterGUID != 0)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterAsset.Data.CarriedByCharacterGUID);
			CharacterManager.Instance.StopCarryingCharacterOnFloor(characterByGUID, characterAsset, 0f);
		}
		if (characterAsset.Data.RestrictedOnItem.IsSomeValue)
		{
			characterAsset.Data.RestrictedOnItem = ItemIDAndSlotOption.None;
		}
		Vector3 position = characterAsset.Data.Position;
		if (float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z))
		{
			if (Application.isEditor)
			{
				string fullName = characterAsset.Data.FullName;
				Vector3 vector = position;
				UnityEngine.Debug.LogError("Tried to unstuck " + fullName + " but their position had NaN: " + vector.ToString());
			}
			characterAsset.Data.Position = TownWaypointManager.Instance.GetRandomEntryPoint().transform.position;
		}
		(Vector3, bool) closestPositionOnNavMesh = GetClosestPositionOnNavMesh(characterAsset.Data.Position);
		if (closestPositionOnNavMesh.Item2)
		{
			characterAsset.Data.Position = closestPositionOnNavMesh.Item1;
		}
	}

	public static int GetCharacterNavmeshAreaMaskUsable(AssetCharacter assetCharacter)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		int num = (1 << UnityLayersManager.Instance.NavmeshArea.Floor) | (1 << UnityLayersManager.Instance.NavmeshArea.Terrain) | (1 << UnityLayersManager.Instance.NavmeshArea.Walkable);
		if (ContextEvaluationManager.Instance.Evaluate(characterLocomotion.CanUseStairsContextRequirement, new ContextData
		{
			CharacterGUID = assetCharacter.GUID
		}))
		{
			num |= 1 << UnityLayersManager.Instance.NavmeshArea.Stairs;
		}
		return num;
	}

	public static int GetGenericNavmeshAreaMaskUsable()
	{
		return (1 << UnityLayersManager.Instance.NavmeshArea.Floor) | (1 << UnityLayersManager.Instance.NavmeshArea.Terrain) | (1 << UnityLayersManager.Instance.NavmeshArea.Walkable) | (1 << UnityLayersManager.Instance.NavmeshArea.Stairs);
	}

	public NavMeshPath GetCharacterPath(AssetCharacter assetCharacter, Vector3 fromPosition, Vector3 targetPosition)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.SetAreaCost(UnityLayersManager.Instance.NavmeshArea.Floor, GetFloorAreaNavmeshCost(assetCharacter.GUID));
		NavMesh.CalculatePath(fromPosition, targetPosition, GetCharacterNavmeshAreaMaskUsable(assetCharacter), navMeshPath);
		NavMesh.SetAreaCost(UnityLayersManager.Instance.NavmeshArea.Floor, 1f);
		return navMeshPath;
	}

	public static bool CanCharacterFindPath(AssetCharacter assetCharacter, Vector3 fromPosition, Vector3 targetPosition)
	{
		int characterNavmeshAreaMaskUsable = GetCharacterNavmeshAreaMaskUsable(assetCharacter);
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(fromPosition, targetPosition, characterNavmeshAreaMaskUsable, navMeshPath);
		return navMeshPath.status == NavMeshPathStatus.PathComplete;
	}

	public static bool CanFindPath((Vector3 position, Vector3 socialTarget, int areaMask) tuple)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(tuple.socialTarget, tuple.position, tuple.areaMask, navMeshPath);
		return navMeshPath.status == NavMeshPathStatus.PathComplete;
	}

	public static Option<float> GetNavmeshDistanceFromTo((Vector3 position, Vector3 targetPosition, int areaMask, bool useLongPath) tuple)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(tuple.position, tuple.targetPosition, tuple.areaMask, navMeshPath);
		float num = 0f;
		if (navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
			{
				num += Vector3.Distance(navMeshPath.corners[i], navMeshPath.corners[i + 1]);
			}
			return Option<float>.Some(num);
		}
		if (!tuple.useLongPath)
		{
			return Option<float>.None;
		}
		List<TownWaypoint> list = TownWaypointManager.Instance.FindPath(tuple.position, tuple.targetPosition);
		if (list == null || list.Count < 2)
		{
			return Option<float>.None;
		}
		if (!TownWaypointManager.TryGetValidPosition(tuple.areaMask, list[0].transform.position, out var result))
		{
			return Option<float>.None;
		}
		if (!TownWaypointManager.TryGetValidPosition(tuple.areaMask, list[list.Count - 1].transform.position, out var result2))
		{
			return Option<float>.None;
		}
		NavMeshPath navMeshPath2 = new NavMeshPath();
		NavMesh.CalculatePath(tuple.position, result, GetGenericNavmeshAreaMaskUsable(), navMeshPath2);
		if (navMeshPath2.status != NavMeshPathStatus.PathComplete)
		{
			return Option<float>.None;
		}
		for (int j = 0; j < navMeshPath2.corners.Length - 1; j++)
		{
			num += Vector3.Distance(navMeshPath2.corners[j], navMeshPath2.corners[j + 1]);
		}
		NavMesh.CalculatePath(result2, tuple.targetPosition, GetGenericNavmeshAreaMaskUsable(), navMeshPath2);
		if (navMeshPath2.status != NavMeshPathStatus.PathComplete)
		{
			return Option<float>.None;
		}
		for (int k = 0; k < navMeshPath2.corners.Length - 1; k++)
		{
			num += Vector3.Distance(navMeshPath2.corners[k], navMeshPath2.corners[k + 1]);
		}
		for (int l = 0; l < list.Count - 1; l++)
		{
			num += Vector3.Distance(list[l].transform.position, list[l + 1].transform.position);
		}
		return Option<float>.Some(num);
	}

	public static (bool IsPathable, Vector3 NearestPathablePosition) GetNearestPathablePositionByNavMesh((Vector3 origine, float maxDistanceXZ) values)
	{
		int layers = RaycastSystem.GenerateMask(includeTerrain: true, includeFloor: true, includeWalls: false, includeObjects: true, includeResizeWidget: false, includeUnraycastableObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: true);
		GroundCastResult groundCastResult = GroundCastAtWorldPositionByRaycast(values.origine + Vector3.up * 1f, 3f, layers);
		if (!groundCastResult.Hit)
		{
			if (!NavMesh.SamplePosition(values.origine, out var hit, values.maxDistanceXZ, -1))
			{
				return (IsPathable: false, NearestPathablePosition: values.origine);
			}
			return (IsPathable: true, NearestPathablePosition: hit.position);
		}
		if (!NavMesh.SamplePosition(groundCastResult.HitPosition, out var hit2, values.maxDistanceXZ, -1))
		{
			return (IsPathable: false, NearestPathablePosition: values.origine);
		}
		return (IsPathable: true, NearestPathablePosition: hit2.position);
	}

	public static (bool IsPathable, Vector3 navmeshLinkLocalPathablePosition) GetNearestPathableNavmeshLinkLocalPosition(Transform item, Vector3 testWorldPosition, float maxDistanceXZ, float maxYDistance, bool debugLog = true)
	{
		UnityLayersManager instance = UnityLayersManager.Instance;
		Vector3 vector;
		bool flag;
		(flag, vector) = GetNearestPathablePositionByNavMesh(testWorldPosition, maxDistanceXZ, maxYDistance, 1 << instance.NavmeshArea.Floor, debugLog);
		if (!flag)
		{
			(flag, vector) = GetNearestPathablePositionByNavMesh(testWorldPosition, maxDistanceXZ, maxYDistance, 1 << instance.NavmeshArea.Terrain, debugLog);
			if (!flag)
			{
				return (IsPathable: false, navmeshLinkLocalPathablePosition: testWorldPosition);
			}
		}
		testWorldPosition = vector;
		if (debugLog)
		{
			GizmosManager.Instance.DrawRay(testWorldPosition, Vector3.up, 1f, 10f, Color.green);
		}
		Vector3 vector2 = testWorldPosition + (testWorldPosition - item.transform.position);
		NavMeshHit hit;
		bool num = NavMesh.Raycast(testWorldPosition, vector2, out hit, UnityLayersManager.Instance.AllWalkableAreaMask);
		float num2 = Vector3.Distance(testWorldPosition, hit.position);
		if (num && num2 < 0.01f)
		{
			testWorldPosition = hit.position - (vector2 - testWorldPosition).normalized * 0.1f;
			if (debugLog)
			{
				GizmosManager.Instance.DrawRay(hit.position, Vector3.up, 1f, 10f, Color.yellow);
			}
		}
		else
		{
			Vector3 targetPosition = testWorldPosition - (testWorldPosition - item.transform.position);
			bool num3 = NavMesh.Raycast(testWorldPosition, targetPosition, out hit, UnityLayersManager.Instance.AllWalkableAreaMask);
			float num4 = Vector3.Distance(testWorldPosition, hit.position);
			if (num3 && num4 < 0.01f)
			{
				testWorldPosition = hit.position + (vector2 - testWorldPosition).normalized * 0.1f;
				if (debugLog)
				{
					GizmosManager.Instance.DrawRay(hit.position, Vector3.up, 1f, 10f, Color.cyan);
				}
			}
		}
		Vector3 item2 = Quaternion.Inverse(item.rotation) * (testWorldPosition - item.position);
		return (IsPathable: true, navmeshLinkLocalPathablePosition: item2);
	}

	public static (bool IsPathable, Vector3 NearestPathablePosition) GetNearestPathablePositionByNavMesh(Vector3 position, float maxDistanceXZ, float maxYDistance, int areaMask, bool debugLog = false)
	{
		GroundCastResult groundCastResult = GroundCastAtWorldPositionByRaycast(position + Vector3.up * maxYDistance, 2f * maxYDistance);
		if (!groundCastResult.Hit)
		{
			if (debugLog)
			{
				UnityEngine.Debug.Log($"No ground found at position {position}, trying to sample from air.");
			}
			if (!NavMesh.SamplePosition(position, out var hit, maxDistanceXZ, areaMask))
			{
				if (debugLog)
				{
					UnityEngine.Debug.Log($"No navmesh found near position {position} from air sample.");
				}
				return (IsPathable: false, NearestPathablePosition: position);
			}
			if (debugLog)
			{
				UnityEngine.Debug.Log($"Navmesh found near position {position} from air sample at {hit.position}.");
			}
			return (IsPathable: true, NearestPathablePosition: hit.position);
		}
		if (!NavMesh.SamplePosition(groundCastResult.HitPosition, out var hit2, maxDistanceXZ, areaMask))
		{
			if (debugLog)
			{
				UnityEngine.Debug.Log($"No navmesh found near ground position {groundCastResult.HitPosition}.");
			}
			return (IsPathable: false, NearestPathablePosition: position);
		}
		if (debugLog)
		{
			UnityEngine.Debug.Log($"Navmesh found near ground position {groundCastResult.HitPosition} at {hit2.position}.");
		}
		return (IsPathable: true, NearestPathablePosition: hit2.position);
	}

	public static void AddCornerToPath(CharacterPathfindingData pathfindingData, ref PathNodesSegment currentPathNodesSegment, Vector3 lastPosition, Vector3 position, float characterHeight, bool characterGoingDownStairsBackward)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		PathLinkResult linkResult = Instance.NavMeshLinkList.FindLink(lastPosition, position);
		if (linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.Walk)
		{
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = position,
				Link = linkResult.PathLink
			});
		}
		else if (linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.WalkSpecial)
		{
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = position,
				Link = linkResult.PathLink
			});
			List<ItemObjectDoor> items = FindDoorsBetween(lastPosition, position);
			pathfindingData.Doors.AddRangeUnique(items);
		}
		else if (linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.Door)
		{
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = position,
				Link = linkResult.PathLink
			});
			pathfindingData.Doors.AddRangeUnique(linkResult.PathLink.ItemObjectDoors);
		}
		else if (linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.Stairs)
		{
			(Vector3 Start, Vector3 End) startEnd = GetStartEnd(linkResult);
			Vector3 item = startEnd.Start;
			Vector3 item2 = startEnd.End;
			Vector3 vector = item2 - item;
			vector.y = 0f;
			vector.Normalize();
			float t = (characterHeight - 0.88f) / 1.07f;
			float num = Mathf.Lerp(characterLocomotion.StairsSmallCharacterYOffset, characterLocomotion.StairsTallCharacterYOffset, t);
			float y = GetLookingRotation(linkResult.PathLink.ItemObjectNavMeshLink.transform.position, item2).eulerAngles.y;
			Option<float> targetRotation = Option<float>.None;
			Option<float> targetRotation2 = Option<float>.None;
			float num2 = y;
			if (item.y < item2.y)
			{
				item2 -= vector * (characterLocomotion.StairDepth + characterLocomotion.StairOffset);
				item2.y -= characterLocomotion.StairHeight;
				item2.y += num;
				item -= vector * characterLocomotion.StairOffset;
				if (!characterGoingDownStairsBackward)
				{
					item.y += num;
				}
			}
			else
			{
				item += vector * characterLocomotion.StairOffset;
				item2 += vector * characterLocomotion.StairOffset;
				if (characterGoingDownStairsBackward)
				{
					num2 += 180f;
					targetRotation = Option<float>.Some(y + 180f);
					targetRotation2 = Option<float>.Some(num2);
				}
			}
			List<ItemObjectDoor> items2 = FindDoorsBetween(lastPosition, position);
			pathfindingData.Doors.AddRangeUnique(items2);
			currentPathNodesSegment.EndsExactlyOnNode = true;
			currentPathNodesSegment.CanUseStopStep = false;
			PathLink link = PathLink.CreateWalkLink();
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = item,
				Link = link,
				ForceUncancellable = true,
				TargetRotation = targetRotation
			});
			pathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
			currentPathNodesSegment = new PathNodesSegment
			{
				StartPosition = item,
				Nodes = new List<PathNode>()
			};
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = item2,
				Link = linkResult.PathLink,
				LinkWasReversed = linkResult.NavMeshLinkReversed,
				TargetRotation = Option<float>.Some(num2)
			});
			PathLink link2 = PathLink.CreateWalkLink();
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = position,
				Link = link2,
				ForceUncancellable = true,
				ForceUseLastAnimationT = true,
				TargetRotation = targetRotation2
			});
			currentPathNodesSegment.UseGroundMovement = false;
			currentPathNodesSegment.EndsExactlyOnNode = true;
			pathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
			currentPathNodesSegment = new PathNodesSegment
			{
				StartPosition = item2,
				Nodes = new List<PathNode>(),
				CanUseStartStep = false
			};
		}
		else if (linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.Ladder)
		{
			var (vector2, vector3) = GetStartEnd(linkResult);
			currentPathNodesSegment.EndsExactlyOnNode = false;
			currentPathNodesSegment.CanUseStopStep = false;
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = vector2,
				Link = PathLink.CreateWalkLink(),
				ForceUncancellable = true
			});
			pathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
			currentPathNodesSegment = new PathNodesSegment
			{
				StartPosition = vector2,
				Nodes = new List<PathNode>()
			};
			Quaternion lookingRotation = GetLookingRotation(linkResult.PathLink.ItemObjectNavMeshLink.transform.position, vector3);
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = vector3,
				Link = linkResult.PathLink,
				LinkWasReversed = linkResult.NavMeshLinkReversed,
				TargetRotation = Option<float>.Some(lookingRotation.eulerAngles.y)
			});
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = position,
				Link = PathLink.CreateWalkLink(),
				ForceUncancellable = true,
				ForceUseLastAnimationT = true
			});
			currentPathNodesSegment.UseGroundMovement = false;
			currentPathNodesSegment.EndsExactlyOnNode = true;
			pathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
			currentPathNodesSegment = new PathNodesSegment
			{
				StartPosition = vector3,
				Nodes = new List<PathNode>()
			};
		}
		else if (linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.PlateformStep)
		{
			currentPathNodesSegment.EndsExactlyOnNode = false;
			currentPathNodesSegment.CanUseStopStep = false;
			pathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
			currentPathNodesSegment = new PathNodesSegment
			{
				StartPosition = lastPosition,
				Nodes = new List<PathNode>()
			};
			currentPathNodesSegment.Nodes.Add(new PathNode
			{
				Position = position,
				Link = linkResult.PathLink,
				LinkWasReversed = linkResult.NavMeshLinkReversed
			});
			currentPathNodesSegment.UseGroundMovement = false;
			currentPathNodesSegment.EndsExactlyOnNode = true;
			pathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
			currentPathNodesSegment = new PathNodesSegment
			{
				StartPosition = position,
				Nodes = new List<PathNode>()
			};
		}
		else
		{
			UnityEngine.Debug.LogError($"Unknown NavMeshLinkType {linkResult.PathLink.NavMeshLinkType}");
		}
	}

	public static List<ItemObjectDoor> FindDoorsBetween(Vector3 startPosition, Vector3 position)
	{
		List<ItemObjectDoor> list = new List<ItemObjectDoor>();
		float num = 0.6f;
		Vector3 vector = position - startPosition;
		Vector3 vector2 = startPosition + Vector3.up * num;
		RaycastHit[] array = Physics.BoxCastAll(layerMask: RaycastSystem.GenerateMask(includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: true, includeResizeWidget: false, includeUnraycastableObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: false), center: vector2 + vector.normalized * 0.5f, halfExtents: new Vector3(0.5f, 0.5f, 2f), direction: vector.normalized, orientation: Quaternion.LookRotation(vector.normalized), maxDistance: vector.magnitude);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!(raycastHit.collider == null) && raycastHit.collider.TryGetComponent<ItemObjectDoor>(out var component))
			{
				list.AddUnique(component);
			}
		}
		return list;
	}

	private static (Vector3 Start, Vector3 End) GetStartEnd(PathLinkResult linkResult)
	{
		if (linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.Walk || linkResult.PathLink.NavMeshLinkType == NavMeshLinkType.Door)
		{
			return (Start: linkResult.From, End: linkResult.To);
		}
		Vector3 vector = linkResult.PathLink.ItemObjectNavMeshLink.StartPoint.transform.position;
		Vector3 vector2 = linkResult.PathLink.ItemObjectNavMeshLink.EndPoint.transform.position;
		if (linkResult.NavMeshLinkReversed)
		{
			Vector3 vector3 = vector;
			Vector3 vector4 = vector2;
			vector2 = vector3;
			vector = vector4;
		}
		return (Start: vector, End: vector2);
	}

	private static Quaternion GetLookingRotation(Vector3 from, Vector3 to)
	{
		Vector3 forward = to - from;
		forward.y = 0f;
		forward.Normalize();
		return Quaternion.LookRotation(forward, Vector3.up);
	}

	public (FindRandomPositionInLotResult result, Vector3 position) FindRandomPositionInLot(AssetCharacter character, AssetLot lot, FindRandomPositionValidPositions settings)
	{
		Func<(Vector3, Vector3), (bool, Vector3)> canPathfindFunction = ((Vector3 from, Vector3 to) fromTo) => CanCharacterGetTo(character, fromTo);
		return FindRandomPositionInLot(canPathfindFunction, lot, settings);
	}

	public (FindRandomPositionInLotResult result, Vector3 position) FindRandomPositionInLot(AssetLot lot, FindRandomPositionValidPositions settings)
	{
		return FindRandomPositionInLot(CanGetTo, lot, settings);
	}

	private (FindRandomPositionInLotResult, Vector3) FindRandomPositionInLot(Func<(Vector3 from, Vector3 to), (bool found, Vector3 position)> canPathfindFunction, AssetLot lot, FindRandomPositionValidPositions settings)
	{
		if (lot == null)
		{
			Logger<PathfindingManager>.GetLogger()?.LogMsg("Lot is null!", "FindRandomPositionInLot", 2189, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
			return (FindRandomPositionInLotResult.LotPerimeterZoneNotFound, Vector3.zero);
		}
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lot.GUID);
		bool flag = (settings & FindRandomPositionValidPositions.ReturnNoneButGizmosDraw) != 0;
		bool flag2 = (settings & FindRandomPositionValidPositions.GizmosDrawFaillingTest) != 0;
		if (lotPerimeterZoneObjectByGUID == null)
		{
			Logger<PathfindingManager>.GetLogger()?.LogMsg("LotPerimeterZoneObject not found for lot !", "FindRandomPositionInLot", 2200, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
			return (FindRandomPositionInLotResult.LotPerimeterZoneNotFound, Vector3.zero);
		}
		if (lotPerimeterZoneObjectByGUID.Segments.Count == 0)
		{
			Logger<PathfindingManager>.GetLogger()?.LogMsg("LotPerimeterZoneObject has no segments !", "FindRandomPositionInLot", 2206, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\PathfindingManager.cs");
			return (FindRandomPositionInLotResult.LotPerimeterZoneHasNoSegments, Vector3.zero);
		}
		int index = ((lotPerimeterZoneObjectByGUID.FrontSegmentIndex != -1) ? lotPerimeterZoneObjectByGUID.FrontSegmentIndex : 0);
		ZoneSegment zoneSegment = lotPerimeterZoneObjectByGUID.Segments[index];
		Vector3 vector = (zoneSegment.Segment.NodeA.Position + zoneSegment.Segment.NodeB.Position) / 2f;
		vector.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
		Vector3 lhs = Vector3.Normalize(zoneSegment.Segment.NodeA.Position - zoneSegment.Segment.NodeB.Position);
		if (zoneSegment.FromAToB)
		{
			lhs *= -1f;
		}
		Vector3 vector2 = Vector3.Cross(lhs, Vector3.up);
		Vector3 zero = Vector3.zero;
		TownWaypoint closestWaypointToPosition = TownWaypointManager.Instance.GetClosestWaypointToPosition(vector);
		if (closestWaypointToPosition != null)
		{
			(Vector3 position, bool found) closestPositionOnNavMesh = GetClosestPositionOnNavMesh(closestWaypointToPosition.transform.position);
			Vector3 item = closestPositionOnNavMesh.position;
			zero = ((!closestPositionOnNavMesh.found) ? (vector + vector2 * characterLocomotion.FindRandomPositionInLotFrontSegmentDistance) : item);
		}
		else
		{
			zero = vector + vector2 * characterLocomotion.FindRandomPositionInLotFrontSegmentDistance;
		}
		ItemObjectRoot itemObjectRoot = LotManager.Instance.FindLotFrontDoor(lot.GUID);
		if (itemObjectRoot != null && (settings & FindRandomPositionValidPositions.AtFrontDoorInside) != 0)
		{
			var (flag3, item2) = FindDoorPosition(canPathfindFunction, lotPerimeterZoneObjectByGUID, zero, itemObjectRoot, towardOutside: false, flag, flag2);
			if (flag3 && !flag)
			{
				return (FindRandomPositionInLotResult.Success, item2);
			}
		}
		List<ZoneObject> lotZones = ZoneManager.Instance.GetLotZones(lot.GUID);
		if (lotZones != null && lotZones.Count > 0 && (settings & FindRandomPositionValidPositions.InsideLotZones) != 0)
		{
			int num = -1;
			List<ZoneObject> list = lotZones.Where((ZoneObject z) => z.Layer == lot.Data.LayerOffset).ToList();
			if (list.Count != 0)
			{
				for (int num2 = 0; (float)num2 < characterLocomotion.FindRandomPositionInLotMaxTryInZones; num2++)
				{
					int num3 = UnityEngine.Random.Range(0, list.Count);
					if (num3 == num)
					{
						num3 = (num3 + 1) % list.Count;
					}
					ZoneObject zoneObject = list[num3];
					num = num3;
					Vector3 vector3 = ((!settings.HasFlag(FindRandomPositionValidPositions.InsideLotZonesGetRandomInZone)) ? zoneObject.AveragePosition : zoneObject.RandomPositionInZone());
					var (flag4, vector4) = canPathfindFunction((zero, vector3));
					if (flag4)
					{
						if (!flag)
						{
							return (FindRandomPositionInLotResult.Success, vector4);
						}
						GizmosManager.Instance.DrawLineFromPointToVectorUp(vector4, 10f, Color.green);
						GizmosManager.Instance.DrawText(vector4 + Vector3.up, 10f, "3.RandomInZone", Color.green);
					}
					else if (flag2)
					{
						GizmosManager.Instance.DrawLineFromPointToVectorUp(vector3, 10f, Color.red);
						GizmosManager.Instance.DrawText(vector3 + Vector3.up, 10f, "3.RandomInZone", Color.red);
					}
				}
			}
		}
		if (itemObjectRoot != null && (settings & FindRandomPositionValidPositions.AtFrontDoorOutside) != 0)
		{
			var (flag5, item3) = FindDoorPosition(canPathfindFunction, lotPerimeterZoneObjectByGUID, zero, itemObjectRoot, towardOutside: true, flag, flag2);
			if (flag5 && !flag)
			{
				return (FindRandomPositionInLotResult.Success, item3);
			}
		}
		if ((settings & FindRandomPositionValidPositions.RandomPointInsideLotPerimeter) != 0)
		{
			for (int num4 = 0; (float)num4 < characterLocomotion.FindRandomPositionInLotMaxTryInZones; num4++)
			{
				Vector3 vector5 = lotPerimeterZoneObjectByGUID.RandomPositionInZone();
				GroundCastResult groundCastResult = GroundCastAtWorldPositionByRaycast(vector5 + Vector3.up * 10f, 1000f);
				if (!groundCastResult.Hit)
				{
					if (flag2)
					{
						GizmosManager.Instance.DrawLineFromPointToVectorUp(vector5, 10f, Color.red);
						GizmosManager.Instance.DrawText(vector5 + Vector3.up, 10f, "5.FailedGroundCast", Color.red);
					}
					continue;
				}
				vector5 = groundCastResult.HitPosition;
				var (flag6, vector6) = canPathfindFunction((zero, vector5));
				if (flag6)
				{
					if (!flag)
					{
						return (FindRandomPositionInLotResult.Success, vector6);
					}
					GizmosManager.Instance.DrawLineFromPointToVectorUp(vector6, 10f, Color.green);
					GizmosManager.Instance.DrawText(vector6 + Vector3.up, 10f, "5.RandomInPerimeter", Color.green);
				}
				else if (flag2)
				{
					GizmosManager.Instance.DrawLineFromPointToVectorUp(vector5, 10f, Color.red);
					GizmosManager.Instance.DrawText(vector5 + Vector3.up, 10f, "5.RandomInPerimeter", Color.red);
				}
			}
		}
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		Vector3 item4 = vector + vector2 * 1f + new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y) * 2f;
		(bool, Vector3) tuple5 = canPathfindFunction((zero, item4));
		if (tuple5.Item1)
		{
			if ((settings & FindRandomPositionValidPositions.ReturnNoneButGizmosDraw) == 0)
			{
				return (FindRandomPositionInLotResult.Success, tuple5.Item2);
			}
			GizmosManager.Instance.DrawLineFromPointToVectorUp(tuple5.Item2, 10f, Color.green);
			GizmosManager.Instance.DrawText(tuple5.Item2 + Vector3.up, 10f, "6.FrontSegment", Color.green);
		}
		return (FindRandomPositionInLotResult.FailedAtLastFallback, Vector3.zero);
	}

	private static (bool found, Vector3 position) FindDoorPosition(Func<(Vector3 from, Vector3 to), (bool found, Vector3 position)> canPathfindingFunction, LotPerimeterZoneObject lotPerimeterZone, Vector3 position, ItemObjectRoot frontDoor, bool towardOutside, bool returnNoneButGizmosDraw, bool drawFaillingGizmos)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		Vector3 position2 = frontDoor.transform.position;
		Vector3 vector = position2;
		if (frontDoor.WallSectionPlacedOn != null)
		{
			Wall wall = Settings.Get<Wall>();
			position2.y = (float)frontDoor.WallSectionPlacedOn.StartHeight * wall.StepHeight + frontDoor.WallSectionPlacedOn.transform.position.y;
			vector = position2;
			Vector3 wallNormalToward = SegmentManager.Instance.GetWallNormalToward(frontDoor.WallSectionPlacedOn.Wall, lotPerimeterZone.AveragePosition);
			vector += (towardOutside ? (-wallNormalToward * characterLocomotion.FindRandomPositionInLotDoorDistance) : (wallNormalToward * characterLocomotion.FindRandomPositionInLotDoorDistance));
		}
		int num = 5;
		for (int i = 0; i < num; i++)
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			Vector3 vector2 = vector + new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y) * characterLocomotion.FindRandomPositionInLotDoorRadius;
			var (flag, vector3) = canPathfindingFunction((position, vector2));
			if (flag)
			{
				if (!returnNoneButGizmosDraw)
				{
					return (found: true, position: vector3);
				}
				GizmosManager.Instance.DrawLineFromPointToVectorUp(vector3, 10f, Color.green);
				if (towardOutside)
				{
					GizmosManager.Instance.DrawText(vector3 + Vector3.up, 10f, "3.DoorOutside", Color.green);
				}
				else
				{
					GizmosManager.Instance.DrawText(vector3 + Vector3.up, 10f, "1.DoorInside", Color.green);
				}
			}
			else if (drawFaillingGizmos)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(vector2, 10f, Color.red);
				if (towardOutside)
				{
					GizmosManager.Instance.DrawText(vector2 + Vector3.up, 10f, "3.DoorOutside", Color.red);
				}
				else
				{
					GizmosManager.Instance.DrawText(vector2 + Vector3.up, 10f, "1.DoorInside", Color.red);
				}
			}
		}
		return (found: false, position: Vector3.zero);
	}

	private static (bool found, Vector3 position) CanCharacterGetTo(AssetCharacter character, (Vector3 from, Vector3 to) fromTo)
	{
		(Vector3, bool) closestPositionOnNavMeshSmallRadius = Instance.GetClosestPositionOnNavMeshSmallRadius(fromTo.to);
		if (!closestPositionOnNavMeshSmallRadius.Item2)
		{
			return (found: false, position: Vector3.zero);
		}
		if (!CanCharacterFindPath(character, fromTo.from, closestPositionOnNavMeshSmallRadius.Item1))
		{
			return (found: false, position: Vector3.zero);
		}
		return (found: true, position: closestPositionOnNavMeshSmallRadius.Item1);
	}

	private static (bool found, Vector3 position) CanGetTo((Vector3 from, Vector3 to) fromTo)
	{
		(Vector3, bool) closestPositionOnNavMeshSmallRadius = Instance.GetClosestPositionOnNavMeshSmallRadius(fromTo.to);
		if (!closestPositionOnNavMeshSmallRadius.Item2)
		{
			return (found: false, position: Vector3.zero);
		}
		if (!CanFindPath((position: fromTo.from, socialTarget: closestPositionOnNavMeshSmallRadius.Item1, areaMask: UnityLayersManager.Instance.AllWalkableAreaMask | (1 << UnityLayersManager.Instance.NavmeshArea.Stairs))))
		{
			return (found: false, position: Vector3.zero);
		}
		return (found: true, position: closestPositionOnNavMeshSmallRadius.Item1);
	}

	public void SetCharacterPathfindingDataToNull(AssetCharacter character)
	{
		CharacterPathfindingData pathfindingData = character.Data.PathfindingData;
		if (pathfindingData == null)
		{
			return;
		}
		foreach (ItemObjectDoor item in pathfindingData.DoorsToPassThrough)
		{
			RemoveCharacterAtDoor(character, item);
		}
		foreach (ItemObjectDoor item2 in pathfindingData.DoorsToClose)
		{
			RemoveCharacterAtDoor(character, item2);
		}
		character.Data.PathfindingData = null;
	}

	public float GetFloorAreaNavmeshCost(ulong characterAssetGuid)
	{
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		if (characters.Contains(characterAssetGuid))
		{
			return characterLocomotion.InsideFloorNavmeshAreaCostForPlayers;
		}
		return characterLocomotion.InsideFloorNavmeshAreaCostForNPCS;
	}
}
