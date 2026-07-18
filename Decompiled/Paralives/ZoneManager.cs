using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class ZoneManager : MonoBehaviour
{
	public List<ZoneObject> AllZones = new List<ZoneObject>();

	public List<ZoneObject> GlobalZones = new List<ZoneObject>();

	public HashSet<ZoneWallObject> DirtyWallZones = new HashSet<ZoneWallObject>();

	public bool DirtyPlatformsMustDirtyLot;

	public List<ZoneWallPlatformObject> DirtyPlatformMeshes = new List<ZoneWallPlatformObject>();

	public List<ZoneWallPlatformObject> DirtyPlatformMaterials = new List<ZoneWallPlatformObject>();

	public List<ZoneObject> DirtyVisibilities = new List<ZoneObject>();

	public List<ZoneWallPlatformObject> DirtyDisabledButVisiblePlatforms = new List<ZoneWallPlatformObject>();

	private Dictionary<ulong, List<ZoneObject>> _lotZones = new Dictionary<ulong, List<ZoneObject>>();

	public static ZoneManager Instance { get; private set; }

	private List<ZoneObject> _emptyList => new List<ZoneObject>();

	private void Awake()
	{
		Instance = this;
	}

	public List<ZoneObject> GetZonesInOwnLots()
	{
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			return AllZones;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0)
		{
			return _emptyList;
		}
		List<ZoneObject> list = new List<ZoneObject>();
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			list.AddRange(GetLotZones(ownedLot));
		}
		return list;
	}

	public List<ZoneObject> GetLotZones(ulong lotGUID)
	{
		if (_lotZones.ContainsKey(lotGUID))
		{
			return _lotZones[lotGUID];
		}
		return _emptyList;
	}

	public void ClearLotZoneList(ulong lotGUID)
	{
		if (_lotZones.ContainsKey(lotGUID))
		{
			_lotZones[lotGUID].Clear();
		}
	}

	public void AddLotZone(ulong lotGUID, ZoneObject zone, bool fromLoad = false)
	{
		if (lotGUID != 0L)
		{
			if (!_lotZones.ContainsKey(lotGUID))
			{
				_lotZones.Add(lotGUID, new List<ZoneObject>());
			}
			_lotZones[lotGUID].Add(zone);
			if (!fromLoad)
			{
				LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotGUID);
			}
		}
	}

	public void RemoveZoneFromLot(ZoneObject zone)
	{
		if (zone.LotPlacedOnGUID != 0L && _lotZones.ContainsKey(zone.LotPlacedOnGUID))
		{
			_lotZones[zone.LotPlacedOnGUID].Remove(zone);
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(zone.LotPlacedOnGUID);
		}
	}

	public void RemoveLotZone(ulong lotGUID)
	{
		if (_lotZones.ContainsKey(lotGUID))
		{
			_lotZones.Remove(lotGUID);
		}
	}

	public void DestroyAllZones()
	{
		foreach (ZoneObject allZone in AllZones)
		{
			if (allZone == null)
			{
				continue;
			}
			if (allZone.SegmentType == SegmentTypes.Wall)
			{
				foreach (ZoneWallPlatformObject platform in (allZone as ZoneWallObject).Platforms)
				{
					UnityEngine.Object.Destroy(platform.TopRenderer.MeshWithHoles);
					UnityEngine.Object.Destroy(platform.TopRenderer.MeshWithoutHoles);
					UnityEngine.Object.Destroy(platform.UndersideRenderer.MeshWithHoles);
					UnityEngine.Object.Destroy(platform.UndersideRenderer.MeshWithoutHoles);
					UnityEngine.Object.Destroy(platform.TopRenderer.MeshFilter.mesh);
					UnityEngine.Object.Destroy(platform.UndersideRenderer.MeshFilter.mesh);
					UnityEngine.Object.Destroy(platform.NavMeshLinkParent.gameObject);
					if (platform.NavMeshMeshFilter != null)
					{
						UnityEngine.Object.Destroy(platform.NavMeshMeshFilter.mesh);
					}
				}
			}
			if (allZone.gameObject != null)
			{
				UnityEngine.Object.Destroy(allZone.gameObject);
			}
		}
		AllZones.Clear();
		GlobalZones.Clear();
		DirtyWallZones.Clear();
		DirtyPlatformMeshes.Clear();
		DirtyPlatformMaterials.Clear();
		DirtyVisibilities.Clear();
		_lotZones.Clear();
	}

	public void DestroyGlobalZones()
	{
		foreach (ZoneObject globalZone in GlobalZones)
		{
			AllZones.Remove(globalZone);
			UnityEngine.Object.Destroy(globalZone.gameObject);
		}
		GlobalZones.Clear();
	}

	public void DestroyGlobalZonesInLot(ulong lotGUID)
	{
		for (int num = GlobalZones.Count - 1; num >= 0; num--)
		{
			if (GlobalZones[num].LotPlacedOnGUID == lotGUID || GlobalZones[num].GlobalLotPlacedOnGUID == lotGUID)
			{
				AllZones.Remove(GlobalZones[num]);
				UnityEngine.Object.Destroy(GlobalZones[num].gameObject);
				GlobalZones.RemoveAt(num);
			}
		}
	}

	public void DestroyGlobalZonesOfType(SegmentTypes segmentType)
	{
		for (int num = GlobalZones.Count - 1; num >= 0; num--)
		{
			if (GlobalZones[num].SegmentType == segmentType)
			{
				AllZones.Remove(GlobalZones[num]);
				UnityEngine.Object.Destroy(GlobalZones[num].gameObject);
				GlobalZones.RemoveAt(num);
			}
		}
	}

	public ZoneObject CreateZone(SegmentTypes segmentType, int layer)
	{
		GameObject gameObject = new GameObject("Zone" + segmentType);
		switch (segmentType)
		{
		case SegmentTypes.Wall:
		{
			ZoneWallObject zoneWallObject = gameObject.AddComponent<ZoneWallObject>();
			zoneWallObject.Layer = layer;
			return zoneWallObject;
		}
		case SegmentTypes.LotPerimeter:
			return gameObject.AddComponent<LotPerimeterZoneObject>();
		default:
			return null;
		}
	}

	public Vector3 GetAveragePosition(List<NodeObject> nodes)
	{
		if (nodes.Count == 0)
		{
			return Vector3.zero;
		}
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		float num3 = float.PositiveInfinity;
		float num4 = float.NegativeInfinity;
		for (int i = 0; i < nodes.Count; i++)
		{
			Vector3 position = nodes[i].Position;
			if (position.x > num2)
			{
				num2 = position.x;
			}
			if (position.x < num)
			{
				num = position.x;
			}
			if (position.z > num4)
			{
				num4 = position.z;
			}
			if (position.z < num3)
			{
				num3 = position.z;
			}
		}
		float floorWorldY = WallHeightManager.Instance.GetFloorWorldY(nodes[0].LotPlacedOnGUID, nodes[0].Cluster, nodes[0].Layer);
		return new Vector3((num + num2) / 2f, floorWorldY, (num3 + num4) / 2f);
	}

	public float GetSurfaceArea(List<NodeObject> nodes)
	{
		if (nodes.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < nodes.Count; i++)
		{
			Vector3 position = nodes[i].Position;
			Vector3 position2 = nodes[(i + 1) % nodes.Count].Position;
			num += position.x * position2.z;
			num2 += position.z * position2.x;
		}
		return Mathf.Abs((num2 - num) * 0.5f);
	}

	public void CreateWallZoneFromExistingPlatforms(ZoneWallObject zone, List<ZoneWallPlatformObject> wallPlatforms)
	{
		foreach (ZoneWallPlatformObject wallPlatform in wallPlatforms)
		{
			ZoneWallPlatformObject zoneWallPlatformObject = CreatePlatformAndUnderside(zone, wallPlatform.Height, wallPlatform.Colors, wallPlatform.SurfaceGUID, wallPlatform.FloorOrientation, wallPlatform.IsCeiling);
			zoneWallPlatformObject.gameObject.SetActive(wallPlatform.gameObject.activeInHierarchy);
			zone.Platforms.Add(zoneWallPlatformObject);
		}
	}

	public void CreateNewWallZone(ZoneWallObject zone, float floorOrientation = 0f)
	{
		if (!IsZoneMadeEntirelyOutOfFences(zone))
		{
			ZoneWallPlatformObject item = CreatePlatformAndUnderside(zone, 0, null, 0uL, floorOrientation);
			zone.Platforms.Add(item);
			if (!IsZoneMadeEntirelyOutOfSeparatorWalls(zone))
			{
				ZoneWallPlatformObject zoneWallPlatformObject = CreatePlatformAndUnderside(zone, 0, null, 0uL, floorOrientation, isCeiling: true);
				zoneWallPlatformObject.IsCeiling = true;
				zone.Platforms.Add(zoneWallPlatformObject);
			}
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
			PathfindingManager.Instance.DirtyObjectLists.AddDirty(zone);
		}
	}

	private bool IsZoneMadeEntirelyOutOfSeparatorWalls(ZoneWallObject zone)
	{
		if (zone.SegmentType != SegmentTypes.Wall)
		{
			return false;
		}
		for (int i = 0; i < zone.Segments.Count; i++)
		{
			foreach (SegmentWallSectionObject wallSection in (zone.Segments[i].Segment as SegmentWallObject).WallSections)
			{
				if (!wallSection.DisabledByUser)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsZoneMadeEntirelyOutOfFences(ZoneWallObject zone)
	{
		if (zone.SegmentType != SegmentTypes.Wall)
		{
			return false;
		}
		for (int i = 0; i < zone.Segments.Count; i++)
		{
			if (!(zone.Segments[i].Segment as SegmentWallObject).WallSections[0].IsFence)
			{
				return false;
			}
		}
		return true;
	}

	public ZoneWallPlatformObject CreatePlatformAndUnderside(ZoneWallObject zone, int height, Color[] platformColors, ulong surfaceGUID = 0uL, float floorOrientation = 0f, bool isCeiling = false)
	{
		Surfaces surfaces = Settings.Get<Surfaces>();
		Surface surface = null;
		if (surfaceGUID == 0L)
		{
			surface = surfaces.GetSurfaceByGUID(isCeiling ? surfaces.DefaultCeilingSurface : surfaces.DefaultFloorSurface);
			surfaceGUID = surface.GUID;
		}
		if (platformColors == null)
		{
			platformColors = ((surface.DefaultSwatch != 0L) ? SwatchManager.SwatchSettings.GetSwatchByGUID(surface.DefaultSwatch).GetColors() : ((surface.DefaultSwatchGroup == 0L) ? SwatchManager.Instance.GetNullColors() : SwatchManager.Instance.GetFirstDefaultSwatchForGroup(surface.DefaultSwatchGroup).GetColors()));
		}
		GameObject obj = new GameObject((height != 0) ? ("Platform" + height) : (isCeiling ? "Ceiling" : "Floor"));
		obj.transform.SetParent(zone.transform);
		ZoneWallPlatformObject zoneWallPlatformObject = obj.AddComponent<ZoneWallPlatformObject>();
		zoneWallPlatformObject.InstanceID = InstanceIDManager.Get();
		zoneWallPlatformObject.FloorOrientation = floorOrientation;
		zoneWallPlatformObject.Height = height;
		zoneWallPlatformObject.WallZone = zone;
		zoneWallPlatformObject.Colors = platformColors;
		zoneWallPlatformObject.SurfaceGUID = surfaceGUID;
		zoneWallPlatformObject.TopRenderer = CreateRenderer(zoneWallPlatformObject, underside: false);
		zoneWallPlatformObject.UndersideRenderer = CreateRenderer(zoneWallPlatformObject, underside: true);
		zoneWallPlatformObject.UndersideRenderer.transform.localPosition = new Vector3(0f, 0f - SegmentManager.PLATFORM_OFFSET, 0f);
		zoneWallPlatformObject.NavMeshLinkParent = new GameObject("NavMeshLinkParent").transform;
		zoneWallPlatformObject.NavMeshLinkParent.SetParent(zoneWallPlatformObject.transform);
		zoneWallPlatformObject.IsCeiling = isCeiling;
		zoneWallPlatformObject.UndersideRenderer.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
		CreateNavMesh(zoneWallPlatformObject);
		return zoneWallPlatformObject;
	}

	private void CreateNavMesh(ZoneWallPlatformObject platform)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "NavMeshCollider";
		gameObject.layer = UnityLayersManager.Instance.GameObjects.FloorNavmeshColliderOnTerrain;
		gameObject.transform.SetParent(platform.transform);
		platform.NavMeshCollider = gameObject.AddComponent<MeshCollider>();
		gameObject.AddComponent<MeshFilter>().mesh = platform.TopRenderer.MeshFilter.mesh;
		NavMeshModifier navMeshModifier = gameObject.AddComponent<NavMeshModifier>();
		navMeshModifier.overrideArea = true;
		navMeshModifier.area = 1;
	}

	public ZoneWallObject GetWallZoneFromNodes(List<NodeObject> nodes)
	{
		foreach (ZoneObject allZone in AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			bool flag = true;
			foreach (ZoneSegment segment in allZone.Segments)
			{
				if (flag && !nodes.Contains(segment.FirstNode))
				{
					flag = false;
				}
			}
			if (flag)
			{
				return allZone as ZoneWallObject;
			}
		}
		return null;
	}

	public List<SegmentWallSectionRenderer> GetRoomFromWallSection(SegmentWallSectionRenderer hitRenderer)
	{
		return GetSegmentsInRoomFromWallSection(hitRenderer);
	}

	private List<ZoneSegment> GetZoneSegmentsFromWallSection(SegmentWallSectionRenderer hitRenderer)
	{
		WallVerticalSectionPartSides wallSide = hitRenderer.WallSide;
		SegmentWallSectionObject wallSection = hitRenderer.WallSection;
		foreach (ZoneObject allZone in AllZones)
		{
			if (allZone.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (ZoneSegment segment in allZone.Segments)
			{
				SegmentWallObject segmentWallObject = (SegmentWallObject)segment.Segment;
				if (!segmentWallObject.WallSections.Contains(wallSection))
				{
					continue;
				}
				foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
				{
					if (wallSection2 == wallSection && ((wallSide == WallVerticalSectionPartSides.SideA && segment.FromAToB) || (wallSide == WallVerticalSectionPartSides.SideB && !segment.FromAToB)))
					{
						return allZone.Segments;
					}
				}
			}
		}
		return new List<ZoneSegment>();
	}

	private List<SegmentWallSectionRenderer> GetSegmentsInZoneFromWallSection(SegmentWallSectionRenderer hitRenderer)
	{
		List<ZoneSegment> zoneSegmentsFromWallSection = GetZoneSegmentsFromWallSection(hitRenderer);
		List<SegmentWallSectionRenderer> list = new List<SegmentWallSectionRenderer>();
		foreach (ZoneSegment item in zoneSegmentsFromWallSection)
		{
			foreach (SegmentWallSectionObject wallSection in ((SegmentWallObject)item.Segment).WallSections)
			{
				if (!wallSection.DisabledByUser)
				{
					if (item.FromAToB)
					{
						list.Add(wallSection.SideA);
					}
					else
					{
						list.Add(wallSection.SideB);
					}
				}
			}
		}
		return list;
	}

	private List<SegmentWallSectionRenderer> GetSegmentsInRoomFromWallSection(SegmentWallSectionRenderer hitRenderer)
	{
		NodeObject nodeObject = ((hitRenderer.WallSide == WallVerticalSectionPartSides.SideA) ? hitRenderer.WallSection.Wall.NodeA : hitRenderer.WallSection.Wall.NodeB);
		if (!NodeManager.Instance.GetNodesInOwnLots().Contains(nodeObject))
		{
			return new List<SegmentWallSectionRenderer>();
		}
		return NodeTraversal(nodeObject, hitRenderer.WallSection.Wall, hitRenderer.WallSide == WallVerticalSectionPartSides.SideA);
	}

	public List<SegmentWallSectionRenderer> NodeTraversal(NodeObject firstNode, SegmentWallObject firstSegment, bool isDirectionA)
	{
		List<SegmentWallSectionRenderer> list = new List<SegmentWallSectionRenderer>();
		Dictionary<SegmentObject, SegmentTraversal> dictionary = new Dictionary<SegmentObject, SegmentTraversal>();
		SegmentWallObject segmentWallObject = firstSegment;
		NodeObject nodeObject = (isDirectionA ? firstSegment.NodeB : firstSegment.NodeA);
		NodeObject nodeObject2 = null;
		for (int i = 0; i < 10000; i++)
		{
			if (!dictionary.ContainsKey(segmentWallObject))
			{
				dictionary.Add(segmentWallObject, new SegmentTraversal
				{
					Segment = segmentWallObject
				});
			}
			if (nodeObject2 == firstNode && ((isDirectionA && dictionary[segmentWallObject].WentThroughDirectionA) || (!isDirectionA && dictionary[segmentWallObject].WentThroughDirectionB)))
			{
				return list;
			}
			nodeObject2 = nodeObject;
			Vector3 position = segmentWallObject.NodeA.Position;
			Vector3 position2 = segmentWallObject.NodeB.Position;
			Vector3 vector = (isDirectionA ? position : position2);
			Vector3 vector2 = (isDirectionA ? position2 : position);
			if (isDirectionA)
			{
				foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
				{
					if (!wallSection.DisabledByUser && !wallSection.IsFence && !list.Contains(wallSection.SideA))
					{
						list.Add(wallSection.SideA);
					}
				}
				dictionary[segmentWallObject].WentThroughDirectionA = true;
			}
			else
			{
				foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
				{
					if (!wallSection2.DisabledByUser && !wallSection2.IsFence && !list.Contains(wallSection2.SideB))
					{
						list.Add(wallSection2.SideB);
					}
				}
				dictionary[segmentWallObject].WentThroughDirectionB = true;
			}
			Vector3 zero = Vector3.zero;
			if (segmentWallObject.IsCurved)
			{
				Vector3 curveControlPoint = segmentWallObject.CurveControlPoint;
				zero = ((!isDirectionA) ? ((Vector3)MathService.GetQuadraticTangentAt(position, position + curveControlPoint, position2, 0f)) : ((Vector3)(-1f * MathService.GetQuadraticTangentAt(position, position + curveControlPoint, position2, 1f))));
			}
			else
			{
				zero = vector - vector2;
			}
			SegmentWallObject segmentWallObject2 = null;
			float num = float.MaxValue;
			float num2 = 57.29578f * Mathf.Atan2(zero.z, zero.x);
			if (num2 < 0f)
			{
				num2 = 360f - Mathf.Abs(num2);
			}
			for (int j = 0; j < nodeObject2.ConnectedSegments.Count; j++)
			{
				SegmentWallObject segmentWallObject3 = (SegmentWallObject)nodeObject2.ConnectedSegments[j];
				if (!segmentWallObject3.gameObject.activeInHierarchy || segmentWallObject3.ReplacingSegment != null || segmentWallObject3.IsDisabledByUser() || ((!nodeObject2.IsLeaf || nodeObject2.ConnectedSegments.Count > 1) && segmentWallObject3 == segmentWallObject))
				{
					continue;
				}
				bool flag = false;
				foreach (SegmentWallObject connectedSegment in nodeObject2.ConnectedSegments)
				{
					if (!(connectedSegment == segmentWallObject3))
					{
						flag = !connectedSegment.IsDisabledByUser() && !connectedSegment.IsFence();
					}
				}
				if (segmentWallObject3.IsFence() && flag && nodeObject2.ConnectedSegments.Count > 2)
				{
					continue;
				}
				isDirectionA = segmentWallObject3.NodeA == nodeObject2;
				if (!dictionary.ContainsKey(segmentWallObject3) || ((!isDirectionA || !dictionary[segmentWallObject3].WentThroughDirectionA) && (isDirectionA || !dictionary[segmentWallObject3].WentThroughDirectionB)) || !((isDirectionA ? segmentWallObject3.NodeA : segmentWallObject3.NodeB) != firstNode))
				{
					Vector3 vector3 = (isDirectionA ? segmentWallObject3.NodeB.Position : segmentWallObject3.NodeA.Position);
					if (nodeObject2.ConnectedSegments.Count <= 2)
					{
						segmentWallObject2 = segmentWallObject3;
						break;
					}
					Vector3 zero2 = Vector3.zero;
					if (segmentWallObject3.IsCurved)
					{
						Vector3 vector4 = (isDirectionA ? vector2 : vector3);
						Vector3 vector5 = (isDirectionA ? vector3 : vector2);
						Vector3 curveControlPoint2 = segmentWallObject3.CurveControlPoint;
						zero2 = ((!isDirectionA) ? ((Vector3)(-1f * MathService.GetQuadraticTangentAt(vector4, vector4 + curveControlPoint2, vector5, 1f))) : ((Vector3)MathService.GetQuadraticTangentAt(vector4, vector4 + curveControlPoint2, vector5, 0f)));
					}
					else
					{
						zero2 = vector3 - vector2;
					}
					float num3 = 57.29578f * Mathf.Atan2(zero2.z, zero2.x);
					if (num3 < 0f)
					{
						num3 = 360f - Mathf.Abs(num3);
					}
					if (num3 < num2)
					{
						num3 += 360f;
					}
					if (num3 - num2 < num)
					{
						num = num3 - num2;
						segmentWallObject2 = segmentWallObject3;
					}
				}
			}
			if (segmentWallObject2 == null)
			{
				segmentWallObject2 = segmentWallObject;
			}
			isDirectionA = segmentWallObject2.NodeA == nodeObject2;
			nodeObject = (isDirectionA ? segmentWallObject2.NodeB : segmentWallObject2.NodeA);
			segmentWallObject = segmentWallObject2;
		}
		return list;
	}

	public ZoneWallPlatformObject GetNewPlatformFromNodesAndHeight(List<NodeObject> nodes, int height, bool isCeiling = false)
	{
		foreach (ZoneObject allZone in AllZones)
		{
			if (allZone.IsGlobal)
			{
				continue;
			}
			bool flag = true;
			foreach (ZoneSegment segment in allZone.Segments)
			{
				if (flag && !nodes.Contains(segment.FirstNode))
				{
					flag = false;
				}
			}
			if (!flag)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (allZone as ZoneWallObject).Platforms)
			{
				if (platform.Height == height && platform.IsCeiling == isCeiling)
				{
					return platform;
				}
			}
		}
		return null;
	}

	private ZoneWallPlatformRenderer CreateRenderer(ZoneWallPlatformObject platform, bool underside)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = (underside ? "Underside" : "Top");
		gameObject.transform.SetParent(platform.transform);
		ZoneWallPlatformRenderer zoneWallPlatformRenderer = gameObject.AddComponent<ZoneWallPlatformRenderer>();
		zoneWallPlatformRenderer.IsUnderside = underside;
		zoneWallPlatformRenderer.Initialize();
		zoneWallPlatformRenderer.WallZonePlatform = platform;
		zoneWallPlatformRenderer.MeshRenderer.receiveShadows = true;
		zoneWallPlatformRenderer.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		RaycastTarget raycastTarget = gameObject.AddComponent<RaycastTarget>();
		raycastTarget.ColliderType = ColliderType.Floor;
		raycastTarget.RaycastObject = gameObject;
		return zoneWallPlatformRenderer;
	}

	public LotPerimeterZoneObject GetLotPerimeterZoneObjectByGUID(ulong lotGUID)
	{
		foreach (ZoneObject allZone in AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				if (lotPerimeterZoneObject.LotGUID == lotGUID || (lotPerimeterZoneObject.IsUsingProxyPremadeLot && lotPerimeterZoneObject.ProxyPremadeLotGUID == lotGUID))
				{
					return lotPerimeterZoneObject;
				}
			}
		}
		return null;
	}

	public (bool IsInsideLots, Vector3) ClampInsideLots(Vector3 cursorPosition, float paddingSize)
	{
		List<List<Vector3>> list = new List<List<Vector3>>();
		bool flag = false;
		List<ulong> ownedLots = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots;
		foreach (ZoneObject allZone in AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
			if (!ownedLots.Contains(lotPerimeterZoneObject.LotGUID))
			{
				continue;
			}
			List<Vector3> list2 = new List<Vector3>();
			foreach (ZoneSegment segment in lotPerimeterZoneObject.Segments)
			{
				list2.Add(segment.FirstNode.Position);
			}
			list2.Add(lotPerimeterZoneObject.Segments[0].FirstNode.Position);
			List<(Vector3, Vector3)> list3 = new List<(Vector3, Vector3)>();
			List<Vector3> list4 = new List<Vector3>();
			foreach (ZoneSegment segment2 in lotPerimeterZoneObject.Segments)
			{
				Vector3 position = segment2.Segment.NodeA.Position;
				Vector3 position2 = segment2.Segment.NodeB.Position;
				Vector3 normalized = (position2 - position).normalized;
				Vector3 normalized2 = new Vector3(normalized.z, 0f, 0f - normalized.x).normalized;
				Vector3 vector = position + normalized2 * paddingSize;
				Vector3 vector2 = position2 + normalized2 * paddingSize;
				Vector3 vector3 = position - normalized2 * paddingSize;
				Vector3 vector4 = position2 - normalized2 * paddingSize;
				if (Vector3.Distance(vector, allZone.AveragePosition) < Vector3.Distance(vector3, allZone.AveragePosition) && Vector3.Distance(vector2, allZone.AveragePosition) < Vector3.Distance(vector4, allZone.AveragePosition))
				{
					list3.Add((vector, vector2));
				}
				else
				{
					list3.Add((vector3, vector4));
				}
			}
			for (int i = 0; i < list3.Count; i++)
			{
				(Vector3, Vector3) tuple = list3[i];
				(Vector3, Vector3) tuple2 = ((i == list3.Count - 1) ? list3[0] : list3[i + 1]);
				bool found;
				float3 intersectionPointBetweenInfiniteLinesXZ = MathService.GetIntersectionPointBetweenInfiniteLinesXZ(tuple.Item1, tuple.Item2, tuple2.Item1, tuple2.Item2, out found);
				list4.Add(intersectionPointBetweenInfiniteLinesXZ);
			}
			list.Add(list4);
		}
		foreach (List<Vector3> item2 in list)
		{
			List<Vector3> list5 = new List<Vector3>();
			foreach (Vector3 item3 in item2)
			{
				list5.Add(item3);
			}
			list5.Add(item2[0]);
			flag = flag || MathService.PointCollectionContainsPoint(list5, cursorPosition);
		}
		if (!flag)
		{
			Vector3 item = cursorPosition;
			float num = float.PositiveInfinity;
			foreach (List<Vector3> item4 in list)
			{
				for (int j = 0; j < item4.Count; j++)
				{
					Vector3 vector5 = item4[j];
					Vector3 vector6 = ((j == item4.Count - 1) ? item4[0] : item4[j + 1]);
					(bool, float3) isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(cursorPosition, vector5, vector6);
					float num2 = Vector3.Distance(isOnSegmentAndClosestPointOnSegment.Item2, cursorPosition);
					if (num2 < num)
					{
						num = num2;
						item = isOnSegmentAndClosestPointOnSegment.Item2;
					}
				}
			}
			return (IsInsideLots: false, item);
		}
		return (IsInsideLots: true, cursorPosition);
	}

	public List<(ulong lotGUID, Vector3[] points)> GetOwnedLotsPoints()
	{
		List<(ulong, Vector3[])> list = new List<(ulong, Vector3[])>();
		List<ulong> ownedLots = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots;
		foreach (ZoneObject allZone in AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
			if (ownedLots.Contains(lotPerimeterZoneObject.LotGUID))
			{
				Vector3[] array = new Vector3[lotPerimeterZoneObject.Segments.Count + 1];
				for (int i = 0; i < lotPerimeterZoneObject.Segments.Count; i++)
				{
					array[i] = lotPerimeterZoneObject.Segments[i].FirstNode.Position;
				}
				array[lotPerimeterZoneObject.Segments.Count] = lotPerimeterZoneObject.Segments[0].FirstNode.Position;
				list.Add((lotPerimeterZoneObject.LotGUID, array));
			}
		}
		return list;
	}

	public Vector2[] GetLotPerimeterZonePointsWithoutCurve(LotPerimeterZoneObject lotZone)
	{
		Vector2[] array = new Vector2[lotZone.Segments.Count + 1];
		for (int i = 0; i < lotZone.Segments.Count; i++)
		{
			array[i] = new Vector2(lotZone.Segments[i].FirstNode.Position.x, lotZone.Segments[i].FirstNode.Position.z);
		}
		array[lotZone.Segments.Count] = new Vector2(lotZone.Segments[0].FirstNode.Position.x, lotZone.Segments[0].FirstNode.Position.z);
		return array;
	}

	public (bool, ulong) GetNodeCursorLotPerimeterOfHousehold(Vector3 cursorPosition, ulong previousLotGUID)
	{
		ulong num = 0uL;
		float num2 = float.MaxValue;
		if (previousLotGUID != 0L)
		{
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = GetLotPerimeterZoneObjectByGUID(previousLotGUID);
			if (CheckIfCursorIsInZone(lotPerimeterZoneObjectByGUID))
			{
				num = previousLotGUID;
				num2 = lotPerimeterZoneObjectByGUID.SurfaceArea;
			}
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold && !PlayerManager.Instance.Players[0].IsEditingTown)
		{
			return (false, 0uL);
		}
		foreach (ZoneObject allZone in AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				if ((PlayerManager.Instance.Players[0].IsEditingTown || HouseholdManager.Instance.OwnsLot(lotPerimeterZoneObject.LotGUID)) && CheckIfCursorIsInZone(lotPerimeterZoneObject) && num2 > lotPerimeterZoneObject.SurfaceArea)
				{
					num = lotPerimeterZoneObject.LotGUID;
					num2 = lotPerimeterZoneObject.SurfaceArea;
				}
			}
		}
		if (num != 0L)
		{
			return (true, num);
		}
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			return (true, TownManager.Instance.CurrentTown.TownLotGUID);
		}
		return (false, 0uL);
		bool CheckIfCursorIsInZone(LotPerimeterZoneObject lotZone)
		{
			if (lotZone == null || lotZone.Segments == null)
			{
				return false;
			}
			Vector3[] array = new Vector3[lotZone.Segments.Count + 1];
			for (int i = 0; i < lotZone.Segments.Count; i++)
			{
				array[i] = lotZone.Segments[i].FirstNode.Position;
			}
			array[lotZone.Segments.Count] = lotZone.Segments[0].FirstNode.Position;
			if (MathService.PointCollectionContainsPoint(array, cursorPosition))
			{
				return true;
			}
			return false;
		}
	}

	public bool TryGetLotPerimeterZoneAtPosition(Vector3 position, out LotPerimeterZoneObject lotPerimeterZone)
	{
		foreach (ZoneObject allZone in AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter && MathService.ZoneObjectContainsPoint(allZone, position))
			{
				lotPerimeterZone = allZone as LotPerimeterZoneObject;
				return true;
			}
		}
		lotPerimeterZone = null;
		return false;
	}

	public void TogglePlatformColliders(bool withHoles, ulong lotGUID = 0uL)
	{
		List<ZoneObject> list = new List<ZoneObject>();
		list = ((lotGUID != 0L) ? GetLotZones(lotGUID) : GetZonesInOwnLots());
		foreach (ZoneObject item in list)
		{
			if (item.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (item as ZoneWallObject).Platforms)
			{
				platform.TopRenderer.MeshCollider.sharedMesh = (withHoles ? platform.TopRenderer.MeshWithHoles : platform.TopRenderer.MeshWithoutHoles);
				platform.UndersideRenderer.MeshCollider.sharedMesh = (withHoles ? platform.UndersideRenderer.MeshWithHoles : platform.UndersideRenderer.MeshWithoutHoles);
			}
		}
	}

	public void ChangePlatformHeightOrCreateNew(Player player, ZoneWallPlatformObject platform, int newHeight, bool create, bool destroy)
	{
		ZoneWallObject wallZone = platform.WallZone;
		int cluster = wallZone.Cluster;
		int layer = wallZone.Layer;
		int platformCost = MoneyManager.GetPlatformCost(wallZone.SurfaceArea);
		if (create)
		{
			if (!MoneyManager.Instance.CanPurchase(platformCost))
			{
				UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughForExtraFloor"));
				return;
			}
			Settings.Get<Audio>().BuildMode.AudioConfirmReleaseFloorHeight.Play();
			MoneyManager.Instance.ChangeMoney(-platformCost, player.PlayerIndex, "ChangePlatformHeightOrCreateNew", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\NodeSegmentsZones\\Managers\\ZoneManager.cs", 909);
			DirtyPlatformsMustDirtyLot = true;
			ZoneWallPlatformObject zoneWallPlatformObject = CreatePlatformAndUnderside(wallZone, newHeight, platform.Colors, platform.SurfaceGUID, platform.FloorOrientation);
			DirtyPlatformMeshes.AddUnique(zoneWallPlatformObject);
			foreach (ItemObjectRoot itemsOnThi in platform.ItemsOnThis)
			{
				zoneWallPlatformObject.ItemsOnThis.Add(itemsOnThi);
				itemsOnThi.FloorPlacedOn = zoneWallPlatformObject;
			}
			platform.ItemsOnThis.Clear();
			List<NodeObject> list = new List<NodeObject>();
			foreach (ZoneSegment segment in wallZone.Segments)
			{
				list.Add(segment.FirstNode);
			}
			UndoRedoManager.Instance.AddAction(new CreatePlatformAction
			{
				Platform = zoneWallPlatformObject,
				Nodes = list,
				Height = newHeight,
				MoneyChange = -platformCost,
				Layer = layer,
				Cluster = cluster,
				PlatformColors = zoneWallPlatformObject.Colors,
				SurfaceGUID = zoneWallPlatformObject.SurfaceGUID,
				FloorOrientation = zoneWallPlatformObject.FloorOrientation,
				IsCeiling = false,
				OldPlatform = platform,
				OldHeight = platform.Height
			}, player.PlayerIndex);
			wallZone.Platforms.Add(zoneWallPlatformObject);
			PathfindingManager.Instance.DirtyObjectLists.AddDirty(wallZone);
			SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
			player.PlatformSelected = zoneWallPlatformObject;
			return;
		}
		List<NodeObject> list2 = new List<NodeObject>();
		foreach (ZoneSegment segment2 in wallZone.Segments)
		{
			list2.Add(segment2.FirstNode);
		}
		int actionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
		if (destroy)
		{
			ZoneWallPlatformObject oldPlatform = null;
			foreach (ZoneWallPlatformObject platform2 in wallZone.Platforms)
			{
				if (platform2.gameObject.activeInHierarchy && !platform2.IsCeiling && platform.Height == newHeight)
				{
					oldPlatform = platform2;
				}
			}
			List<ItemObjectRoot> list3 = new List<ItemObjectRoot>();
			foreach (ItemObjectRoot itemsOnThi2 in platform.ItemsOnThis)
			{
				list3.Add(itemsOnThi2);
			}
			DeletePlatformAction deletePlatformAction = new DeletePlatformAction
			{
				Platform = platform,
				Height = platform.Height,
				Nodes = list2,
				ActionID = actionID,
				ItemsOnThis = list3,
				OldPlatform = oldPlatform,
				OldHeight = newHeight
			};
			deletePlatformAction.MoneyChange = platformCost;
			UndoRedoManager.Instance.AddAction(deletePlatformAction, player.PlayerIndex);
		}
		else
		{
			MovePlatformAction action = new MovePlatformAction
			{
				Platform = platform,
				OldHeight = platform.Height,
				NewHeight = newHeight,
				Nodes = list2,
				ActionID = actionID
			};
			UndoRedoManager.Instance.AddAction(action, player.PlayerIndex);
		}
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(platform.WallZone);
		if (destroy)
		{
			platform.gameObject.SetActive(value: false);
			MoneyManager.Instance.ChangeMoney(platformCost, player.PlayerIndex, "ChangePlatformHeightOrCreateNew", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\NodeSegmentsZones\\Managers\\ZoneManager.cs", 980);
			float y = ((player.PlatformInPlacement == null) ? ((float)WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer)) : player.PlatformInPlacement.StartingHeight);
			platform.transform.localPosition = new Vector3(platform.transform.localPosition.x, y, platform.transform.localPosition.z);
			foreach (ZoneWallPlatformObject platform3 in wallZone.Platforms)
			{
				if (platform3.gameObject.activeInHierarchy && !platform3.IsCeiling)
				{
					player.PlatformSelected = platform3;
				}
			}
		}
		else
		{
			foreach (ZoneWallPlatformObject platform4 in wallZone.Platforms)
			{
				if (platform == platform4)
				{
					platform4.Height = newHeight;
				}
			}
		}
		Settings.Get<Audio>().BuildMode.AudioConfirmReleaseFloorHeight.Play();
		player.PlatformInPlacement = null;
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}

	public void UpdateZonesForLot(AssetLot lot, bool updateForTown)
	{
		List<NodeObject> list = new List<NodeObject>();
		UndoRedoManager instance = UndoRedoManager.Instance;
		List<NodeObject> list2 = new List<NodeObject>();
		List<SegmentObject> list3 = new List<SegmentObject>();
		if (updateForTown)
		{
			foreach (NodeObject allNode in NodeManager.Instance.AllNodes)
			{
				if (allNode.SegmentType == SegmentTypes.LotPerimeter)
				{
					list2.Add(allNode);
				}
			}
			foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
			{
				if (allSegment.SegmentType == SegmentTypes.LotPerimeter)
				{
					list3.Add(allSegment);
				}
			}
		}
		else
		{
			list2 = NodeManager.Instance.GetLotNodes(lot.GUID);
			list3 = SegmentManager.Instance.GetLotSegments(lot.GUID);
		}
		foreach (NodeObject item2 in list2)
		{
			if (!item2.gameObject.activeInHierarchy)
			{
				continue;
			}
			for (int num = item2.ConnectedSegments.Count - 1; num >= 0; num--)
			{
				if (item2.ConnectedSegments[num] == null)
				{
					item2.ConnectedSegments.RemoveAt(num);
				}
			}
			item2.IsLeaf = false;
			list.Add(item2);
		}
		Dictionary<SegmentObject, SegmentTraversal> dictionary = new Dictionary<SegmentObject, SegmentTraversal>();
		foreach (SegmentObject item3 in list3)
		{
			if (!(item3 == null) && item3.isActiveAndEnabled && item3.SegmentType != SegmentTypes.Road && item3.gameObject.activeInHierarchy && !(item3.ReplacingSegment != null))
			{
				dictionary.Add(item3, new SegmentTraversal
				{
					Segment = item3
				});
			}
		}
		foreach (NodeObject item4 in list)
		{
			if (item4.ConnectedSegments.Count <= 1)
			{
				item4.IsLeaf = true;
			}
		}
		bool flag = true;
		int num2 = 0;
		do
		{
			num2++;
			flag = false;
			foreach (NodeObject item5 in list)
			{
				CheckNodesForNonLeafConnections(item5);
			}
			foreach (NodeObject item6 in list)
			{
				if (item6.NbConnectedNonLeaves < 2)
				{
					if (!item6.IsLeaf)
					{
						flag = true;
					}
					item6.IsLeaf = true;
				}
			}
		}
		while (flag);
		List<ZoneFound> list4 = new List<ZoneFound>();
		for (int i = 0; i < list2.Count; i++)
		{
			bool foundProblem = false;
			for (int j = i; j < list2.Count + i; j++)
			{
				NodeObject nodeObject = list2[j % list2.Count];
				if (nodeObject.IsLeaf)
				{
					continue;
				}
				for (int k = 0; k < nodeObject.ConnectedSegments.Count; k++)
				{
					SegmentObject segmentObject = nodeObject.ConnectedSegments[k];
					if (!(segmentObject.ReplacingSegment != null) && segmentObject.gameObject.activeInHierarchy)
					{
						SegmentTraversal segmentTraversal = dictionary[segmentObject];
						if (!segmentTraversal.WentThroughDirectionA)
						{
							StartFindPolygon(list4, nodeObject, segmentTraversal, isDirectionA: true, nodeObject.Layer, dictionary, ref foundProblem);
						}
						if (!segmentTraversal.WentThroughDirectionB)
						{
							StartFindPolygon(list4, nodeObject, segmentTraversal, isDirectionA: false, nodeObject.Layer, dictionary, ref foundProblem);
						}
					}
				}
			}
			if (!foundProblem)
			{
				break;
			}
		}
		if (updateForTown)
		{
			DestroyGlobalZonesOfType(SegmentTypes.LotPerimeter);
		}
		else
		{
			DestroyGlobalZonesInLot(lot.GUID);
		}
		foreach (ZoneFound item7 in list4)
		{
			if (item7.IsGlobal)
			{
				SetupGlobalZone(item7.Nodes);
			}
		}
		List<ZoneWallPlatformObject> list5 = new List<ZoneWallPlatformObject>();
		float num3 = 0f;
		List<(List<NodeObject>, List<NodeObject>, List<ZoneWallPlatformObject>)> list6 = new List<(List<NodeObject>, List<NodeObject>, List<ZoneWallPlatformObject>)>();
		bool flag2 = true;
		int lastActedPlayer = instance.LastActedPlayer;
		int num4 = PlayerManager.Instance.GetHybridPlayer(lastActedPlayer).Player.UndoRedo.ActionCursor - 1;
		List<UndoRedoAction> actionsOfTypeByID = instance.GetActionsOfTypeByID<SplitSegmentAction>(lastActedPlayer, (instance.HasUndo && instance.LastIsUndo) ? (num4 + 1) : num4);
		List<UndoRedoAction> actionsOfTypeByID2 = instance.GetActionsOfTypeByID<CreateSegmentAction>(lastActedPlayer, (instance.HasUndo && instance.LastIsUndo) ? (num4 + 1) : num4);
		List<UndoRedoAction> actionsOfTypeByID3 = instance.GetActionsOfTypeByID<DeleteSegmentAction>(lastActedPlayer, (instance.HasUndo && instance.LastIsUndo) ? (num4 + 1) : num4);
		List<UndoRedoAction> actionsOfTypeByID4 = instance.GetActionsOfTypeByID<MoveNodeAction>(lastActedPlayer, (instance.HasUndo && instance.LastIsUndo) ? (num4 + 1) : num4);
		instance.HasUndo = false;
		List<ZoneObject> list7 = new List<ZoneObject>();
		int num5 = 0;
		List<ZoneObject> list8 = new List<ZoneObject>();
		list8 = ((!updateForTown) ? GetLotZones(lot.GUID) : AllZones);
		foreach (ZoneObject item8 in list8)
		{
			if (item8.IsGlobal || (updateForTown && item8.SegmentType != SegmentTypes.LotPerimeter))
			{
				continue;
			}
			Vector3 averagePosition = item8.AveragePosition;
			List<ZoneSegment> segments = item8.Segments;
			bool flag3 = false;
			bool flag4 = false;
			List<NodeObject> nodes = new List<NodeObject>();
			HashSet<NodeObject> hashSet = new HashSet<NodeObject>();
			HashSet<SegmentObject> hashSet2 = new HashSet<SegmentObject>();
			bool flag5 = false;
			foreach (ZoneSegment item9 in segments)
			{
				NodeObject firstNode = item9.FirstNode;
				hashSet.Add(firstNode);
				hashSet2.Add(item9.Segment);
			}
			foreach (ZoneFound item10 in list4)
			{
				if (item10.IsGlobal || item10.FoundPerfectZoneMatch)
				{
					continue;
				}
				Vector3 center = item10.Center;
				int num6 = 0;
				foreach (ZoneSegment item11 in segments)
				{
					if (item10.Nodes.Contains(item11.FirstNode))
					{
						num6++;
					}
				}
				if (num6 == item10.Nodes.Count && item10.Nodes.Count == hashSet.Count)
				{
					item10.FoundPerfectZoneMatch = true;
					flag3 = true;
					break;
				}
				if (averagePosition == center && (actionsOfTypeByID.Count > 0 || (actionsOfTypeByID2.Count >= 2 && actionsOfTypeByID3.Count >= 1)))
				{
					nodes = item10.Nodes;
					flag4 = true;
					item10.FoundPartialZoneMatch = true;
				}
				else if (num6 == hashSet.Count - 2 || (num6 == 3 && hashSet.Count == 4))
				{
					List<UndoRedoAction> actionsOfTypeByID5 = instance.GetActionsOfTypeByID<DeleteSegmentAction>(lastActedPlayer, num4);
					int num7 = 0;
					foreach (DeleteSegmentAction item12 in actionsOfTypeByID5)
					{
						if (hashSet2.Contains(item12.Segment))
						{
							num7++;
						}
					}
					if ((num7 == 2 || num7 == 1) && item8.SegmentType == SegmentTypes.Wall)
					{
						list5 = ((ZoneWallObject)item8).Platforms;
						flag5 = true;
					}
				}
				else if ((!item10.FoundPartialZoneMatch && num6 == item10.Nodes.Count - 1 && item10.Nodes.Count - 1 == hashSet.Count) || (!item10.FoundPartialZoneMatch && num6 == item10.Nodes.Count && item10.Nodes.Count == hashSet.Count - 1))
				{
					nodes = item10.Nodes;
					flag4 = true;
					item10.FoundPartialZoneMatch = true;
				}
			}
			if (!flag3 && actionsOfTypeByID4.Count > 0)
			{
				float num8 = float.PositiveInfinity;
				ZoneFound zoneFound = null;
				ZoneFound zoneFound2 = null;
				foreach (ZoneFound item13 in list4)
				{
					if (item13.IsGlobal || item13.FoundPerfectZoneMatch)
					{
						continue;
					}
					Vector3 averagePosition2 = GetAveragePosition(item13.Nodes);
					float num9 = Vector3.Distance(averagePosition, averagePosition2);
					if (!(num9 < num8))
					{
						continue;
					}
					num8 = num9;
					if (num9 <= 0.001f)
					{
						if (item13.Nodes.Count == item8.Segments.Count)
						{
							zoneFound2 = item13;
							item13.FoundPerfectZoneMatch = true;
						}
						else
						{
							zoneFound = item13;
						}
						break;
					}
					zoneFound = item13;
				}
				if (zoneFound2 != null)
				{
					flag4 = true;
					nodes = zoneFound2.Nodes;
					zoneFound2.FoundPartialZoneMatch = true;
				}
				else if (zoneFound != null)
				{
					flag4 = true;
					nodes = zoneFound.Nodes;
					zoneFound.FoundPartialZoneMatch = true;
				}
			}
			if (flag3)
			{
				item8.Position = item8.Segments[0].FirstNode.Position;
				continue;
			}
			if (flag4)
			{
				item8.Position = item8.Segments[0].FirstNode.Position;
				if (item8.SegmentType == SegmentTypes.Wall && list5.Count == 0)
				{
					list5 = ((ZoneWallObject)item8).Platforms;
				}
				SetContourData(item8, nodes);
				continue;
			}
			flag2 = false;
			if (item8.SegmentType == SegmentTypes.Wall && !item8.IsGlobal)
			{
				ZoneWallObject zoneWallObject = item8 as ZoneWallObject;
				List<UndoRedoAction> actionsOfTypeByID6 = instance.GetActionsOfTypeByID<DisableNodeAction>(lastActedPlayer, num4);
				actionsOfTypeByID4 = instance.GetActionsOfTypeByID<MoveNodeAction>(lastActedPlayer, num4);
				bool flag6 = flag5 || (actionsOfTypeByID6.Count > 0 && actionsOfTypeByID4.Count == 0) || (instance.GetActionsOfTypeByID<DeleteSegmentAction>(lastActedPlayer, num4).Count > 0 && instance.GetActionsOfTypeByID<CreateSegmentAction>(lastActedPlayer, num4).Count == 0);
				List<NodeObject> list9 = new List<NodeObject>();
				List<(int, bool)> list10 = new List<(int, bool)>();
				List<(int, Color[], ulong, float, bool, bool, List<ItemObjectRoot>)> list11 = new List<(int, Color[], ulong, float, bool, bool, List<ItemObjectRoot>)>();
				int platformCost = MoneyManager.GetPlatformCost(item8.SurfaceArea);
				foreach (ZoneWallPlatformObject platform in zoneWallObject.Platforms)
				{
					if (platform.Height > 0 && !platform.IsCeiling && platform.gameObject.activeInHierarchy)
					{
						num5 += platformCost;
					}
					if (flag6 && !list10.Contains((platform.Height, platform.IsCeiling)))
					{
						list11.Add((platform.Height, platform.Colors, platform.SurfaceGUID, platform.FloorOrientation, platform.IsCeiling, platform.gameObject.activeInHierarchy, platform.ItemsOnThis));
						list10.Add((platform.Height, platform.IsCeiling));
					}
					UnityEngine.Object.Destroy(platform.gameObject);
				}
				if (flag6)
				{
					foreach (ZoneSegment segment in zoneWallObject.Segments)
					{
						list9.Add(segment.FirstNode);
					}
					DeleteZoneAction deleteZoneAction = new DeleteZoneAction
					{
						Nodes = list9,
						ActionID = num4
					};
					deleteZoneAction.Platforms = list11;
					deleteZoneAction.MoneyChange = num5;
					if (flag5)
					{
						num5 = 0;
					}
					UndoRedoManager.Instance.AddAction(deleteZoneAction, lastActedPlayer);
				}
				if (list5.Count == 0 || zoneWallObject.LastTimeEdited > num3)
				{
					list5 = zoneWallObject.Platforms.Copy();
					num3 = zoneWallObject.LastTimeEdited;
				}
				if (actionsOfTypeByID6.Count > 0 && actionsOfTypeByID4.Count == 0)
				{
					List<ZoneWallPlatformObject> item = zoneWallObject.Platforms.Copy();
					List<NodeObject> list12 = new List<NodeObject>();
					foreach (DisableNodeAction item14 in actionsOfTypeByID6)
					{
						list12.Add(item14.Node);
					}
					List<NodeObject> list13 = new List<NodeObject>();
					foreach (ZoneSegment segment2 in zoneWallObject.Segments)
					{
						list13.Add(segment2.FirstNode);
					}
					list6.Add((list13, list12, item));
				}
				if (list5.Count > 0)
				{
					num5 = 0;
				}
			}
			list7.Add(item8);
			UnityEngine.Object.Destroy(item8.gameObject);
		}
		if (num5 > 0)
		{
			MoneyManager.Instance.CurrentTransaction += num5;
		}
		foreach (ZoneObject item15 in list7)
		{
			AllZones.Remove(item15);
			RemoveZoneFromLot(item15);
			if (item15 is ZoneWallObject zoneWallObject2)
			{
				PathfindingManager.Instance.OnZoneObjectDestroyed(zoneWallObject2);
			}
			Rect boundingRectOfPointsXZ = MathExtensions.GetBoundingRectOfPointsXZ(item15.Segments.Select((ZoneSegment x) => x.Segment.NodeA.Position).ToArray());
			TerrainFootprintManager.Instance.DirtyWorldRects.AddUnique(boundingRectOfPointsXZ);
			if (!(item15 is LotPerimeterZoneObject lotPerimeterZoneObject))
			{
				continue;
			}
			AssetLot assetLot = AssetManager.Instance.GetAsset(lotPerimeterZoneObject.LotGUID) as AssetLot;
			List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(lotPerimeterZoneObject.LotGUID);
			int num10 = 0;
			foreach (SegmentObject item16 in lotSegments)
			{
				if (item16.SegmentType == SegmentTypes.Wall)
				{
					num10++;
				}
			}
			bool flag7 = num10 > 0 || assetLot.LotItems.Count > 0;
			LotManager.Instance.BulldozeLot(lotPerimeterZoneObject.LotGUID, 0, doNotShowPrompt: true, !flag7, doNotGiveMoney: false, fromPlayer: true);
			AssetHousehold householdOwnerOfLot = HouseholdManager.Instance.GetHouseholdOwnerOfLot(lotPerimeterZoneObject.LotGUID);
			if (householdOwnerOfLot != null)
			{
				householdOwnerOfLot.Data.OwnedLots.Remove(lotPerimeterZoneObject.LotGUID);
				householdOwnerOfLot.IsSaveDirty = true;
			}
			LotManager.Instance.UnregisterLot(assetLot);
			TownManager.Instance.CurrentTown.IsSaveDirty = true;
		}
		foreach (ZoneFound item17 in list4)
		{
			if (item17.IsGlobal || item17.FoundPerfectZoneMatch || item17.FoundPartialZoneMatch)
			{
				continue;
			}
			bool flag8 = false;
			foreach (var item18 in list6)
			{
				if (ZoneHasAllNodes(item17.Nodes, item18.Item1, item18.Item2))
				{
					flag8 = true;
					SetupSubZone(item17.Nodes, item17.LayerIndex, copyPlatforms: true, item18.Item3);
					break;
				}
			}
			if (!flag8)
			{
				SetupSubZone(item17.Nodes, item17.LayerIndex, !flag2, list5);
			}
		}
		list8 = ((!updateForTown) ? GetLotZones(lot.GUID) : AllZones);
		foreach (ZoneObject item19 in list8)
		{
			if (updateForTown && item19.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			List<NodeObject> list14 = new List<NodeObject>();
			foreach (ZoneSegment segment3 in item19.Segments)
			{
				list14.Add(segment3.FirstNode);
			}
			Vector3 averagePosition3 = GetAveragePosition(list14);
			float surfaceArea = GetSurfaceArea(list14);
			item19.AveragePosition = averagePosition3;
			item19.SurfaceArea = surfaceArea;
			if (item19.SegmentType == SegmentTypes.Wall)
			{
				DirtyWallZones.Add(item19 as ZoneWallObject);
			}
		}
		if (Settings.Get<NodeSegment>().ShowZoneCreationDebugWidgets && list4.Count > 0)
		{
			string text = list4.Count + " Zones " + Environment.NewLine;
			text = text + list7.Count + " To Remove " + Environment.NewLine;
			foreach (ZoneFound item20 in list4)
			{
				string text2 = (item20.IsGlobal ? "GLOBAL" : "SUB") + "  " + (item20.FoundPerfectZoneMatch ? "(Existing)" : (item20.FoundPartialZoneMatch ? "(Partial)" : "(New)")) + Environment.NewLine;
				int num11 = 0;
				foreach (NodeObject node in item20.Nodes)
				{
					text2 = text2 + "[" + num11 + "]  " + node.InstanceID + "  " + Environment.NewLine;
					num11++;
				}
				text = text + text2 + Environment.NewLine;
			}
			Debug.Log(text);
		}
		foreach (DeleteZoneAction item21 in BuildModeRefreshManager.ZonesToRestore)
		{
			ZoneWallObject wallZoneFromNodes = GetWallZoneFromNodes(item21.Nodes);
			if (wallZoneFromNodes != null)
			{
				for (int num12 = wallZoneFromNodes.Platforms.Count - 1; num12 >= 0; num12--)
				{
					if (wallZoneFromNodes.Platforms[num12].Height != 0)
					{
						UnityEngine.Object.Destroy(wallZoneFromNodes.Platforms[num12].gameObject);
						wallZoneFromNodes.Platforms.RemoveAt(num12);
					}
				}
				foreach (var platform2 in item21.Platforms)
				{
					bool flag9 = false;
					foreach (ZoneWallPlatformObject platform3 in wallZoneFromNodes.Platforms)
					{
						if (platform3.Height == platform2.height && platform3.IsCeiling == platform2.isCeiling)
						{
							platform3.Colors = platform2.colors;
							platform3.SurfaceGUID = platform2.surfaceGUID;
							platform3.FloorOrientation = platform2.floorOrientation;
							platform3.ItemsOnThis = platform2.itemsOnThis;
							platform3.IsCeiling = platform2.isCeiling;
							platform3.gameObject.SetActive(platform2.active);
							flag9 = true;
						}
					}
					if (!flag9)
					{
						ZoneWallPlatformObject zoneWallPlatformObject = CreatePlatformAndUnderside(wallZoneFromNodes, platform2.height, platform2.colors, platform2.surfaceGUID, platform2.floorOrientation);
						zoneWallPlatformObject.gameObject.SetActive(platform2.active);
						zoneWallPlatformObject.ItemsOnThis = platform2.itemsOnThis;
						wallZoneFromNodes.Platforms.Add(zoneWallPlatformObject);
						DirtyPlatformMeshes.Add(zoneWallPlatformObject);
						DirtyPlatformsMustDirtyLot = true;
					}
				}
			}
			UndoRedoManager.Instance.RemoveAction(item21, item21.PlayerIndex);
		}
	}

	private bool ZoneHasAllNodes(List<NodeObject> nodes, List<NodeObject> nodesToCheck, List<NodeObject> mergedNodes)
	{
		foreach (NodeObject item in nodesToCheck)
		{
			if (!mergedNodes.Contains(item) && !nodes.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	private void SetupGlobalZone(List<NodeObject> nodes)
	{
		SegmentObject segmentObject = nodes[0].ConnectedSegments[0];
		SegmentTypes segmentType = segmentObject.SegmentType;
		int layer = segmentObject.Layer;
		ZoneObject zoneObject = CreateZone(segmentType, layer);
		zoneObject.gameObject.name = "GlobalZone";
		Vector3 averagePosition = GetAveragePosition(nodes);
		zoneObject.AveragePosition = averagePosition;
		zoneObject.Position = nodes[0].Position;
		zoneObject.IsGlobal = true;
		zoneObject.GlobalLotPlacedOnGUID = nodes[0].LotPlacedOnGUID;
		GlobalZones.Add(zoneObject);
		AllZones.Add(zoneObject);
		SetContourData(zoneObject, nodes);
	}

	private void SetupSubZone(List<NodeObject> nodes, int currentFloorLayer, bool copyPlatforms, List<ZoneWallPlatformObject> splitPlatforms)
	{
		SegmentObject segmentObject = nodes[0].ConnectedSegments[0];
		ulong lotPlacedOnGUID = nodes[0].LotPlacedOnGUID;
		SegmentTypes segmentType = segmentObject.SegmentType;
		if (segmentType == SegmentTypes.Road)
		{
			return;
		}
		Vector3 averagePosition = GetAveragePosition(nodes);
		float surfaceArea = GetSurfaceArea(nodes);
		Player player = PlayerManager.Instance.Players[0];
		if (player.State == GameStates.PlaceSegment)
		{
			Settings.Get<Audio>().BuildMode.AudioSegmentNodeRoom.Play();
			player.ShakeCamera(Settings.Get<CameraShake>().CameraShakeProfilePlaceWallZone);
		}
		ZoneObject zoneObject = CreateZone(segmentType, currentFloorLayer);
		zoneObject.Position = nodes[0].Position;
		zoneObject.AveragePosition = averagePosition;
		zoneObject.SurfaceArea = surfaceArea;
		zoneObject.InstanceID = InstanceIDManager.Get();
		zoneObject.LotPlacedOnGUID = lotPlacedOnGUID;
		AllZones.Add(zoneObject);
		AddLotZone(nodes[0].LotPlacedOnGUID, zoneObject);
		SetContourData(zoneObject, nodes, isNew: true);
		switch (segmentType)
		{
		case SegmentTypes.Wall:
		{
			ZoneWallObject zone = (ZoneWallObject)zoneObject;
			int cluster = segmentObject.Cluster;
			zoneObject.Cluster = cluster;
			if (copyPlatforms && splitPlatforms.Count > 0)
			{
				CreateWallZoneFromExistingPlatforms(zone, splitPlatforms);
				break;
			}
			float zoneInitialFloorOrientation = GetZoneInitialFloorOrientation(zone);
			CreateNewWallZone(zone, zoneInitialFloorOrientation);
			break;
		}
		case SegmentTypes.LotPerimeter:
		{
			LotPerimeterZoneObject lotPerimeterZoneObject = (LotPerimeterZoneObject)zoneObject;
			lotPerimeterZoneObject.LotGUID = AssetManager.GetNewGUID();
			TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
			if (AssetManager.Instance.GetAsset(lotPerimeterZoneObject.LotGUID) == null)
			{
				AssetManager.Instance.CreateNewAssetFile(TownManager.Instance.CurrentTown.FilePath, "lot", TownManager.Instance.CurrentTown.GUID, lotPerimeterZoneObject.LotGUID.ToString(), lotPerimeterZoneObject.LotGUID);
			}
			LotManager.Instance.GetLotByGUID(lotPerimeterZoneObject.LotGUID).Data.LotTypeGUID = Settings.Get<LotTypes>().DefaultLotType;
			break;
		}
		}
	}

	private float GetZoneInitialFloorOrientation(ZoneWallObject zone)
	{
		List<NodeObject> list = new List<NodeObject>();
		foreach (ZoneSegment segment2 in zone.Segments)
		{
			list.Add(segment2.FirstNode);
		}
		foreach (ZoneObject lotZone in GetLotZones(zone.LotPlacedOnGUID))
		{
			if (lotZone.IsGlobal || lotZone == zone || lotZone.SegmentType != SegmentTypes.Wall || lotZone.Layer != zone.Layer || lotZone.Cluster != zone.Cluster)
			{
				continue;
			}
			ZoneWallObject zoneWallObject = lotZone as ZoneWallObject;
			bool flag = false;
			foreach (ZoneSegment segment3 in lotZone.Segments)
			{
				if (!flag)
				{
					NodeObject nodeA = segment3.Segment.NodeA;
					NodeObject nodeB = segment3.Segment.NodeB;
					if (list.Contains(nodeA) || list.Contains(nodeB))
					{
						flag = true;
					}
				}
			}
			if (flag && zoneWallObject.Platforms.Count > 0)
			{
				return zoneWallObject.Platforms[0].FloorOrientation;
			}
		}
		SegmentObject segment = zone.Segments[0].Segment;
		Vector3 position = (zone.Segments[0].FromAToB ? segment.NodeA : segment.NodeB).Position;
		Vector3 position2 = (zone.Segments[0].FromAToB ? segment.NodeB : segment.NodeA).Position;
		return Vector3.SignedAngle(position - position2, Vector3.forward, Vector3.up) + 180f;
	}

	private void SetContourData(ZoneObject zone, List<NodeObject> nodes, bool isNew = false)
	{
		zone.Segments.Clear();
		for (int i = 0; i < nodes.Count; i++)
		{
			NodeObject nodeObject = nodes[i];
			NodeObject nodeObject2 = ((i < nodes.Count - 1) ? nodes[i + 1] : nodes[0]);
			ZoneSegment zoneSegment = new ZoneSegment();
			List<SegmentObject> connectedSegments = nodeObject.ConnectedSegments;
			for (int j = 0; j < connectedSegments.Count; j++)
			{
				SegmentObject segmentObject = connectedSegments[j];
				if (segmentObject.gameObject.activeInHierarchy && !(segmentObject.ReplacingSegment != null))
				{
					if (isNew)
					{
						SegmentManager.Instance.DirtyPoints.Add(segmentObject);
						SegmentManager.Instance.DirtyMaterials.AddUnique(segmentObject);
						SegmentManager.Instance.DirtyMeshes.AddUnique(segmentObject);
					}
					if (segmentObject.NodeA == nodeObject && segmentObject.NodeB == nodeObject2)
					{
						zoneSegment.FirstNode = segmentObject.NodeA;
						zoneSegment.Segment = connectedSegments[j];
						zoneSegment.FromAToB = true;
						break;
					}
					if (segmentObject.NodeB == nodeObject && segmentObject.NodeA == nodeObject2)
					{
						zoneSegment.FirstNode = segmentObject.NodeB;
						zoneSegment.Segment = connectedSegments[j];
						zoneSegment.FromAToB = false;
						break;
					}
				}
			}
			zone.Segments.Add(zoneSegment);
		}
	}

	private void StartFindPolygon(List<ZoneFound> foundZones, NodeObject node, SegmentTraversal segmentTraversal, bool isDirectionA, int currentFloorLayer, Dictionary<SegmentObject, SegmentTraversal> segmentTraversals, ref bool foundProblem)
	{
		List<NodeObject> list = new List<NodeObject> { node };
		if (!FindPolygonRecursive(list, segmentTraversal, isDirectionA, segmentTraversals, ref foundProblem) || list.Count < 3)
		{
			return;
		}
		if (isDirectionA)
		{
			segmentTraversal.WentThroughDirectionA = true;
		}
		else
		{
			segmentTraversal.WentThroughDirectionB = true;
		}
		bool isGlobal = !IsClockWiseLoopedZone(list);
		ZoneFound zoneFound = new ZoneFound
		{
			Nodes = list,
			IsGlobal = isGlobal,
			LayerIndex = currentFloorLayer
		};
		foreach (ZoneFound foundZone in foundZones)
		{
			if (foundZone.MatchesOtherZone(zoneFound))
			{
				return;
			}
		}
		foundZones.Add(zoneFound);
		ShowZoneCreationAnimatedDebugWidgets(list);
	}

	private bool FindPolygonRecursive(List<NodeObject> polygonNodes, SegmentTraversal lastSegment, bool directionA, Dictionary<SegmentObject, SegmentTraversal> segmentTraversals, ref bool foundProblem)
	{
		Vector3 position = lastSegment.Segment.NodeA.Position;
		Vector3 position2 = lastSegment.Segment.NodeB.Position;
		NodeObject nodeObject = (directionA ? lastSegment.Segment.NodeB : lastSegment.Segment.NodeA);
		Vector3 vector = (directionA ? position : position2);
		Vector3 vector2 = (directionA ? position2 : position);
		Vector3 zero = Vector3.zero;
		if (lastSegment.Segment.IsCurved)
		{
			Vector3 curveControlPoint = lastSegment.Segment.CurveControlPoint;
			zero = ((!directionA) ? ((Vector3)MathService.GetQuadraticTangentAt(position, position + curveControlPoint, position2, 0f)) : ((Vector3)(-1f * MathService.GetQuadraticTangentAt(position, position + curveControlPoint, position2, 1f))));
		}
		else
		{
			zero = vector - vector2;
		}
		NodeObject nodeObject2 = nodeObject;
		if (nodeObject2.IsLeaf)
		{
			return false;
		}
		if (nodeObject == polygonNodes[0])
		{
			return true;
		}
		for (int i = 0; i < polygonNodes.Count; i++)
		{
			if (polygonNodes[i] == nodeObject)
			{
				foundProblem = true;
				polygonNodes.RemoveRange(i, polygonNodes.Count - i);
				break;
			}
		}
		SegmentTraversal segmentTraversal = null;
		bool flag = false;
		float num = float.MaxValue;
		float num2 = 57.29578f * Mathf.Atan2(zero.z, zero.x);
		if (num2 < 0f)
		{
			num2 = 360f - Mathf.Abs(num2);
		}
		for (int j = 0; j < nodeObject2.ConnectedSegments.Count; j++)
		{
			SegmentObject segmentObject = nodeObject2.ConnectedSegments[j];
			if (!segmentObject.gameObject.activeInHierarchy || !segmentTraversals.ContainsKey(segmentObject))
			{
				continue;
			}
			SegmentTraversal segmentTraversal2 = segmentTraversals[segmentObject];
			if (segmentTraversal2.Segment.NodeA == lastSegment.Segment.NodeA && segmentTraversal2.Segment.NodeB == lastSegment.Segment.NodeB)
			{
				continue;
			}
			bool flag2 = nodeObject == segmentTraversal2.Segment.NodeA;
			NodeObject nodeObject3 = (flag2 ? segmentTraversal2.Segment.NodeB : segmentTraversal2.Segment.NodeA);
			if (!nodeObject3.IsLeaf)
			{
				Vector3 position3 = nodeObject3.Position;
				Vector3 zero2 = Vector3.zero;
				if (segmentObject.IsCurved)
				{
					Vector3 vector3 = (flag2 ? vector2 : position3);
					Vector3 vector4 = (flag2 ? position3 : vector2);
					Vector3 curveControlPoint2 = segmentObject.CurveControlPoint;
					zero2 = ((!flag2) ? ((Vector3)(-1f * MathService.GetQuadraticTangentAt(vector3, vector3 + curveControlPoint2, vector4, 1f))) : ((Vector3)MathService.GetQuadraticTangentAt(vector3, vector3 + curveControlPoint2, vector4, 0f)));
				}
				else
				{
					zero2 = position3 - vector2;
				}
				float num3 = 57.29578f * Mathf.Atan2(zero2.z, zero2.x);
				if (num3 < 0f)
				{
					num3 = 360f - Mathf.Abs(num3);
				}
				if (num3 < num2)
				{
					num3 += 360f;
				}
				if (num3 - num2 < num)
				{
					num = num3 - num2;
					flag = flag2;
					segmentTraversal = segmentTraversal2;
				}
			}
		}
		if (segmentTraversal != null)
		{
			if (flag && segmentTraversal.WentThroughDirectionA)
			{
				return false;
			}
			if (!flag && segmentTraversal.WentThroughDirectionB)
			{
				return false;
			}
			if (flag)
			{
				segmentTraversal.WentThroughDirectionA = true;
			}
			else
			{
				segmentTraversal.WentThroughDirectionB = true;
			}
			polygonNodes.Add(nodeObject);
			return FindPolygonRecursive(polygonNodes, segmentTraversal, flag, segmentTraversals, ref foundProblem);
		}
		return false;
	}

	private void CheckNodesForNonLeafConnections(NodeObject currentNode)
	{
		int num = 0;
		for (int i = 0; i < currentNode.ConnectedSegments.Count; i++)
		{
			SegmentObject segmentObject = currentNode.ConnectedSegments[i];
			if (segmentObject.NodeA != currentNode && !segmentObject.NodeA.IsLeaf)
			{
				num++;
			}
			else if (segmentObject.NodeB != currentNode && !segmentObject.NodeB.IsLeaf)
			{
				num++;
			}
		}
		currentNode.NbConnectedNonLeaves = num;
	}

	public bool IsClockWiseLoopedZone(List<NodeObject> nodes)
	{
		float num = 0f;
		for (int i = 0; i < nodes.Count; i++)
		{
			Vector3 position = nodes[i].Position;
			Vector3 zero = Vector3.zero;
			zero = ((i != nodes.Count - 1) ? nodes[i + 1].Position : nodes[0].Position);
			num += (zero.x - position.x) * (zero.z + position.z);
		}
		return num > 0f;
	}

	private void ShowZoneCreationAnimatedDebugWidgets(List<NodeObject> nodes)
	{
		WidgetProfile widgetDebugZoneRefresh = Settings.Get<Widgets>().WidgetDebugZoneRefresh;
		NodeSegment nodeSegment = Settings.Get<NodeSegment>();
		int num = 0;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(0, widgetDebugZoneRefresh.GUID);
		if (widgets != null)
		{
			num = widgets.Count;
		}
		float num2 = Time.time + (float)num * nodeSegment.ZoneCreationDebugWidgetTimeInterval;
		WidgetVisualData widgetVisualData = widgetDebugZoneRefresh.WidgetVisuals[0];
		if (nodeSegment.ShowZoneCreationDebugWidgets)
		{
			for (int i = 0; i < nodes.Count; i++)
			{
				NodeObject nodeObject = nodes[i];
				NodeObject nodeObject2 = ((i == nodes.Count - 1) ? nodes[0] : nodes[i + 1]);
				NodeDebugWidget nodeDebugWidget = WidgetManager.Instance.CreateWidget<NodeDebugWidget>(0, widgetDebugZoneRefresh.GUID, "DebugNodes");
				Vector3 position = Vector3.Lerp(nodeObject.Position, nodeObject2.Position, 0.5f);
				nodeDebugWidget.Transform.position = position;
				nodeDebugWidget.StartTime = num2;
				nodeDebugWidget.EndTime = num2 + nodeSegment.ZoneCreationDebugWidgetTimeInterval;
				nodeDebugWidget.MeshRenderer.material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
					.BuildNew();
				nodeDebugWidget.MeshFilter.mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				num2 += nodeSegment.ZoneCreationDebugWidgetTimeInterval;
			}
		}
	}
}
