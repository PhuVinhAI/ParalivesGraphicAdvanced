using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class SegmentManager : MonoBehaviour
{
	public List<SegmentObject> AllSegments = new List<SegmentObject>();

	public List<SegmentObject> DirtyMaterials = new List<SegmentObject>();

	public List<SegmentObject> DirtyPoints = new List<SegmentObject>();

	public List<SegmentObject> DirtyMeshes = new List<SegmentObject>();

	public List<SegmentObject> DirtyVisibilities = new List<SegmentObject>();

	public List<SegmentObject> DirtyVerticalSections = new List<SegmentObject>();

	public List<SegmentWallSectionObject> DirtyDisabledButVisibleVerticalSections = new List<SegmentWallSectionObject>();

	public List<SegmentWallSectionObject> DisabledButVisibleVerticalSections = new List<SegmentWallSectionObject>();

	public List<SegmentAnimation> AnimatedSegments = new List<SegmentAnimation>();

	private Dictionary<ulong, List<SegmentObject>> _lotSegments = new Dictionary<ulong, List<SegmentObject>>();

	public static float PLATFORM_OFFSET = 0.001f;

	public static SegmentManager Instance { get; private set; }

	public int ChangedWallHeightWaitFrames { get; set; }

	private List<SegmentObject> _emptyList => new List<SegmentObject>();

	private void Awake()
	{
		Instance = this;
	}

	public List<SegmentObject> GetSegmentsInOwnLots()
	{
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			return AllSegments;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0)
		{
			return _emptyList;
		}
		List<SegmentObject> list = new List<SegmentObject>();
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			list.AddRange(GetLotSegments(ownedLot));
		}
		return list;
	}

	public List<LotPerimeterZoneObject> GetLotPerimeters(ulong guid)
	{
		return null;
	}

	public List<SegmentObject> GetLotSegments(ulong lotGUID)
	{
		if (_lotSegments.ContainsKey(lotGUID))
		{
			return _lotSegments[lotGUID];
		}
		return _emptyList;
	}

	public void ClearLotSegmentList(ulong lotGUID)
	{
		if (_lotSegments.ContainsKey(lotGUID))
		{
			_lotSegments[lotGUID].Clear();
		}
	}

	public void AddLotSegment(ulong lotGUID, SegmentObject segment, bool fromLoad = false)
	{
		if (lotGUID != 0L)
		{
			if (!_lotSegments.ContainsKey(lotGUID))
			{
				_lotSegments.Add(lotGUID, new List<SegmentObject>());
			}
			_lotSegments[lotGUID].Add(segment);
			if (!fromLoad)
			{
				LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotGUID);
			}
		}
	}

	public void RemoveSegmentFromLot(SegmentObject segment)
	{
		if (segment.SegmentType == SegmentTypes.LotPerimeter)
		{
			RemoveSegmentFromLots(segment);
		}
		if (segment.LotPlacedOnGUID != 0L && _lotSegments.ContainsKey(segment.LotPlacedOnGUID))
		{
			_lotSegments[segment.LotPlacedOnGUID].Remove(segment);
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(segment.LotPlacedOnGUID);
		}
	}

	public void RemoveSegmentFromLots(SegmentObject segment)
	{
		foreach (KeyValuePair<ulong, List<SegmentObject>> lotSegment in _lotSegments)
		{
			if (lotSegment.Value.Contains(segment))
			{
				lotSegment.Value.Remove(segment);
				LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotSegment.Key);
			}
		}
	}

	public void RemoveLotSegment(ulong lotGUID)
	{
		if (_lotSegments.ContainsKey(lotGUID))
		{
			_lotSegments.Remove(lotGUID);
		}
	}

	public void DestroyAllSegments()
	{
		foreach (SegmentObject allSegment in AllSegments)
		{
			DestroyOneSegment(allSegment);
		}
		AllSegments.Clear();
		DisabledButVisibleVerticalSections.Clear();
		_lotSegments.Clear();
	}

	public void ToggleDisabledVisibleColliders(bool visible)
	{
		foreach (SegmentWallSectionObject disabledButVisibleVerticalSection in DisabledButVisibleVerticalSections)
		{
			disabledButVisibleVerticalSection.ChangeLayers(visible);
		}
	}

	public void DestroyOneSegment(SegmentObject segment)
	{
		if (segment.SegmentType == SegmentTypes.Wall)
		{
			SegmentWallObject segmentWallObject = segment as SegmentWallObject;
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				Object.Destroy(wallSection.SideA.MeshFilter.mesh);
				Object.Destroy(wallSection.SideB.MeshFilter.mesh);
				Object.Destroy(wallSection.Top.MeshFilter.mesh);
				foreach (MoldingObject molding in wallSection.Moldings)
				{
					MoldingManager.Instance.DestroyMolding(molding);
				}
				DisabledButVisibleVerticalSections.Remove(wallSection);
			}
			Object.Destroy(segmentWallObject.OutlineSection.SideA.MeshFilter.mesh);
			Object.Destroy(segmentWallObject.OutlineSection.SideB.MeshFilter.mesh);
			Object.Destroy(segmentWallObject.OutlineSection.Top.MeshFilter.mesh);
		}
		Object.Destroy(segment.gameObject);
	}

	public void RefreshConnectedSegmentsMeshes(SegmentObject segment)
	{
		foreach (SegmentObject connectedSegment in segment.NodeA.ConnectedSegments)
		{
			DirtyMeshes.AddUnique(connectedSegment);
		}
		foreach (SegmentObject connectedSegment2 in segment.NodeB.ConnectedSegments)
		{
			DirtyMeshes.AddUnique(connectedSegment2);
		}
	}

	public SegmentObject CreateSegmentObject(Player player, int wallHeight, int clusterId, int wallThickness)
	{
		SegmentObject segmentObject = CreateSegmentObject(player.CurrentSegmentType, wallHeight, clusterId, wallThickness, player.CurrentHoveredFloorLayer, player.CurrentWallHeightType, player.CurrentHalfWallHeight);
		if (player.CurrentSegmentType == SegmentTypes.Wall && player.CurrentWallHeightType == WallHeightType.Fence)
		{
			SegmentWallSectionObject segmentWallSectionObject = (segmentObject as SegmentWallObject).WallSections[0];
			segmentWallSectionObject.IsFence = true;
			segmentWallSectionObject.FenceGUID = player.SelectedFence;
			segmentWallSectionObject.FenceColors = player.SelectedColors;
		}
		return segmentObject;
	}

	public SegmentObject CreateSegmentObject(SegmentTypes segmentType, int wallHeight, int clusterId, int wallThickness, int currentLayer, WallHeightType wallHeightType, int halfWallHeight)
	{
		GameObject gameObject = new GameObject("Segment");
		switch (segmentType)
		{
		case SegmentTypes.Wall:
		{
			SegmentWallObject segmentWallObject = gameObject.AddComponent<SegmentWallObject>();
			segmentWallObject.Height = wallHeight;
			segmentWallObject.Thickness = wallThickness;
			segmentWallObject.Layer = currentLayer;
			segmentWallObject.Cluster = clusterId;
			AddWallSections(segmentWallObject, wallHeight, currentLayer, wallHeightType, halfWallHeight);
			return segmentWallObject;
		}
		case SegmentTypes.LotPerimeter:
			return AddLotPerimeterObjectData(gameObject);
		case SegmentTypes.Road:
			return AddRoadObjectData(gameObject);
		default:
			Debug.LogError("Creating segment with no type, should never happen");
			return null;
		}
	}

	private void AddWallSections(SegmentWallObject wall, int wallHeight, int currentLayer, WallHeightType currentWallHeightType, int currentHalfWallHeight)
	{
		wall.WallSections = new List<SegmentWallSectionObject>();
		bool wasManuallySplit = currentWallHeightType == WallHeightType.HalfWall;
		Color[] array = new Color[4]
		{
			Color.white,
			Color.white,
			Color.white,
			Color.white
		};
		switch (currentWallHeightType)
		{
		case WallHeightType.FullWall:
		case WallHeightType.Fence:
			wall.WallSections.Add(CreateWallSection(wall, 0, wallHeight, currentLayer, array, array, 0uL, 0uL));
			break;
		case WallHeightType.SeparatorWall:
			wall.WallSections.Add(CreateWallSection(wall, 0, wallHeight, currentLayer, array, array, 0uL, 0uL, isDisabled: true));
			break;
		case WallHeightType.HalfWall:
			wall.WallSections.Add(CreateWallSection(wall, 0, currentHalfWallHeight, currentLayer, array, array, 0uL, 0uL));
			wall.WallSections.Add(CreateWallSection(wall, currentHalfWallHeight, wallHeight, currentLayer, array, array, 0uL, 0uL, isDisabled: true));
			break;
		}
		foreach (SegmentWallSectionObject wallSection in wall.WallSections)
		{
			wallSection.WasManuallySplit = wasManuallySplit;
		}
		wall.OutlineSection = CreateWallSection(wall, 0, 1, currentLayer, array, array, 0uL, 0uL, isDisabled: true, isOutline: true);
		DirtyMaterials.AddUnique(wall);
	}

	public SegmentWallSectionObject CreateWallSection(SegmentWallObject wall, int startHeight, int endHeight, int currentLayer, Color[] sectionColorsA, Color[] sectionColorsB, ulong surfaceGUIDA = 0uL, ulong surfaceGUIDB = 0uL, bool isDisabled = false, bool isOutline = false)
	{
		GameObject gameObject = new GameObject("WallSection" + startHeight + "_" + endHeight);
		if (isOutline)
		{
			gameObject.name = "Outline";
		}
		gameObject.transform.SetParent(wall.transform);
		SegmentWallSectionObject segmentWallSectionObject = gameObject.AddComponent<SegmentWallSectionObject>();
		Surfaces surfaces = Settings.Get<Surfaces>();
		SwatchManager.Instance.GetFirstDefaultSwatchForGroup(surfaces.GetSurfaceByGUID(surfaces.DefaultWallSurface).DefaultSwatchGroup);
		if (surfaceGUIDA == 0L)
		{
			surfaceGUIDA = surfaces.DefaultWallSurface;
		}
		if (surfaceGUIDB == 0L)
		{
			surfaceGUIDB = surfaces.DefaultWallSurface;
		}
		SegmentWallSectionRenderer top = CreateWallPart(WallVerticalSectionPartSides.Top, segmentWallSectionObject, isOutline);
		SegmentWallSectionRenderer sideA = CreateWallPart(WallVerticalSectionPartSides.SideA, segmentWallSectionObject, isOutline);
		SegmentWallSectionRenderer sideB = CreateWallPart(WallVerticalSectionPartSides.SideB, segmentWallSectionObject, isOutline);
		SegmentWallSectionRenderer fence = CreateWallPart(WallVerticalSectionPartSides.Fence, segmentWallSectionObject, isOutline);
		SegmentWallSectionNavmeshCollider navmeshColliderSideA = CreateNavmeshCollliderPart(WallVerticalSectionPartSides.SideA, segmentWallSectionObject);
		SegmentWallSectionNavmeshCollider navmeshColliderSideB = CreateNavmeshCollliderPart(WallVerticalSectionPartSides.SideB, segmentWallSectionObject);
		segmentWallSectionObject.StartHeight = startHeight;
		segmentWallSectionObject.EndHeight = endHeight;
		segmentWallSectionObject.Wall = wall;
		segmentWallSectionObject.ColorsSideA = sectionColorsA;
		segmentWallSectionObject.ColorsSideB = sectionColorsB;
		segmentWallSectionObject.SurfaceSideAGUID = surfaceGUIDA;
		segmentWallSectionObject.SurfaceSideBGUID = surfaceGUIDB;
		segmentWallSectionObject.Fence = fence;
		segmentWallSectionObject.Top = top;
		segmentWallSectionObject.SideA = sideA;
		segmentWallSectionObject.SideB = sideB;
		segmentWallSectionObject.NavmeshColliderSideA = navmeshColliderSideA;
		segmentWallSectionObject.NavmeshColliderSideB = navmeshColliderSideB;
		segmentWallSectionObject.InstanceID = InstanceIDManager.Get();
		segmentWallSectionObject.Layer = currentLayer;
		if (isDisabled)
		{
			segmentWallSectionObject.gameObject.SetActive(value: false);
			segmentWallSectionObject.DisabledByUser = true;
		}
		return segmentWallSectionObject;
	}

	private SegmentWallSectionNavmeshCollider CreateNavmeshCollliderPart(WallVerticalSectionPartSides sideA, SegmentWallSectionObject wallSection)
	{
		GameObject obj = new GameObject("NavmeshCollider" + sideA);
		obj.transform.SetParent(wallSection.transform);
		obj.layer = UnityLayersManager.Instance.GameObjects.NavmeshOnly;
		return obj.AddComponent<SegmentWallSectionNavmeshCollider>();
	}

	private SegmentWallSectionRenderer CreateWallPart(WallVerticalSectionPartSides sideID, SegmentWallSectionObject wallSection, bool isOutline)
	{
		GameObject gameObject = new GameObject("WallPart" + sideID);
		gameObject.transform.SetParent(wallSection.transform);
		SegmentWallSectionRenderer segmentWallSectionRenderer = gameObject.AddComponent<SegmentWallSectionRenderer>();
		segmentWallSectionRenderer.Initialize();
		segmentWallSectionRenderer.WallSide = sideID;
		segmentWallSectionRenderer.WallSection = wallSection;
		ShadowCastingMode shadowCastingMode = ((!isOutline) ? ShadowCastingMode.On : ShadowCastingMode.Off);
		segmentWallSectionRenderer.MeshRenderer.receiveShadows = true;
		segmentWallSectionRenderer.MeshRenderer.shadowCastingMode = shadowCastingMode;
		RaycastTarget raycastTarget = gameObject.AddComponent<RaycastTarget>();
		raycastTarget.ColliderType = ColliderType.Wall;
		raycastTarget.RaycastObject = gameObject;
		return segmentWallSectionRenderer;
	}

	public List<int> SplitSegmentInTwo(SegmentTypes segmentType, NodeObject node, SegmentObject segment, int actionID, int currentFloorLayer, int playerIndex, bool autoSplit = false, bool createPartA = true, bool createPartB = true)
	{
		List<int> list = new List<int>();
		bool isCurved = segment.IsCurved;
		Vector3 controlPoint = Vector3.zero;
		Vector3 controlPoint2 = Vector3.zero;
		if (isCurved)
		{
			Vector3 position = segment.NodeA.Position;
			Vector3 position2 = segment.NodeB.Position;
			Vector3 position3 = node.Position;
			(float3, float3) obj = MathService.GetSplitBezierPoints(bezierValue: segment.CurveControlPoint, pointA: position, pointB: position2, splitPoint: position3);
			Vector3 vector = obj.Item1;
			Vector3 vector2 = obj.Item2;
			controlPoint = vector;
			controlPoint2 = vector2;
		}
		bool flag = segmentType == SegmentTypes.Wall;
		bool isOutline = false;
		int clusterID = -1;
		if (flag && segment.Cluster != -1)
		{
			clusterID = segment.Cluster;
		}
		int wallThickness = Settings.Get<Wall>().DefaultThickness;
		int wallHeight = WallHeightManager.Instance.GetWallHeight(segment.LotPlacedOnGUID, clusterID, currentFloorLayer);
		if (flag)
		{
			wallThickness = (segment as SegmentWallObject).Thickness;
			isOutline = (segment as SegmentWallObject).IsOutline;
		}
		List<SegmentWallSectionObject> list2 = new List<SegmentWallSectionObject>();
		List<(bool, bool, bool)> list3 = new List<(bool, bool, bool)>();
		List<bool> list4 = new List<bool>();
		List<List<MoldingData>> list5 = new List<List<MoldingData>>();
		if (flag)
		{
			List<SegmentWallSectionObject> wallSections = (segment as SegmentWallObject).WallSections;
			List<MoldingData> list6 = new List<MoldingData>();
			foreach (SegmentWallSectionObject item in wallSections)
			{
				list3.Add((item.gameObject.activeInHierarchy, item.DisabledByUser, item.DisabledButVisible));
				list2.Add(item);
				list4.Add(item.WasManuallySplit);
				foreach (MoldingObject molding in item.Moldings)
				{
					list6.Add(new MoldingData
					{
						IsOnSideA = molding.Data.IsOnSideA,
						MoldingSettingGUID = molding.Data.MoldingSettingGUID,
						Colors = molding.Data.Colors
					});
				}
				ItemManager.Instance.ItemOnWallInitialize.AddRange(item.ItemsOnThis);
				ItemManager.Instance.DirtyCheckIfItemStillOnWall.AddRange(item.ItemsOnThis);
				item.ItemsOnThis.Clear();
			}
			list5.Add(list6);
		}
		int num = 0;
		SegmentObject segmentObject = null;
		if (createPartA)
		{
			segmentObject = CreateSplitSegment(segment.NodeA, segment.NodeB, node, segment.NodeA, segmentType, currentFloorLayer, wallHeight, clusterID, wallThickness, list2, list3, list4, isOutline, list5, playerIndex, isCurved, controlPoint, actionID);
			segmentObject.PlacedAtHeight = segment.PlacedAtHeight;
			list.Add(segmentObject.InstanceID);
		}
		else
		{
			list.Add(-1);
			num = GetSegmentPartCost(segment, node, segment.NodeA);
			MoneyManager.Instance.ChangeMoney(num, 0, "SplitSegmentInTwo", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\NodeSegmentsZones\\Managers\\SegmentManager.cs", 376);
		}
		if (createPartB)
		{
			segmentObject = CreateSplitSegment(segment.NodeA, segment.NodeB, node, segment.NodeB, segmentType, currentFloorLayer, wallHeight, clusterID, wallThickness, list2, list3, list4, isOutline, list5, playerIndex, isCurved, controlPoint2, actionID);
			segmentObject.PlacedAtHeight = segment.PlacedAtHeight;
			list.Add(segmentObject.InstanceID);
		}
		else
		{
			list.Add(-1);
			num = GetSegmentPartCost(segment, node, segment.NodeB);
			MoneyManager.Instance.ChangeMoney(num, 0, "SplitSegmentInTwo", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\NodeSegmentsZones\\Managers\\SegmentManager.cs", 390);
		}
		SystemManager.Instance.RegisterMessage(new MessageDeleteSplitSegment
		{
			PlayerIndex = playerIndex,
			ActionID = actionID,
			AutoSplit = autoSplit,
			SegmentToSplit = segment,
			IsWall = flag,
			OldCost = num
		});
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		return list;
	}

	public List<SegmentObject> SplitSegmentInThree(SegmentTypes segmentType, NodeObject node1, NodeObject node2, SegmentObject segment, int actionID, int currentFloorLayer, int playerIndex, bool autoSplit = false, bool createMiddlePart = true)
	{
		List<SegmentObject> list = new List<SegmentObject>();
		bool isCurved = segment.IsCurved;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		Vector3 vector3 = Vector3.zero;
		Vector3 vector4 = Vector3.zero;
		Vector3 controlPoint = Vector3.zero;
		Vector3 position = segment.NodeA.Position;
		Vector3 position2 = segment.NodeB.Position;
		Vector3 localPosition = node1.transform.localPosition;
		Vector3 localPosition2 = node2.transform.localPosition;
		Vector3 vector5 = Vector3.zero;
		if (isCurved)
		{
			vector5 = segment.CurveControlPoint;
			(float3, float3) splitBezierPoints = MathService.GetSplitBezierPoints(position, position2, localPosition, vector5);
			Vector3 vector6 = splitBezierPoints.Item1;
			Vector3 vector7 = splitBezierPoints.Item2;
			vector = vector6;
			vector3 = vector7;
			(float3, float3) splitBezierPoints2 = MathService.GetSplitBezierPoints(position, position2, localPosition2, vector5);
			vector6 = splitBezierPoints2.Item1;
			Vector3 vector8 = splitBezierPoints2.Item2;
			vector2 = vector6;
			vector4 = vector8;
		}
		bool flag = segmentType == SegmentTypes.Wall;
		int clusterID = -1;
		if (flag && segment.Cluster != -1)
		{
			clusterID = segment.Cluster;
		}
		int wallThickness = Settings.Get<Wall>().DefaultThickness;
		bool isOutline = false;
		int wallHeight = WallHeightManager.Instance.GetWallHeight(segment.LotPlacedOnGUID, clusterID, currentFloorLayer);
		if (flag)
		{
			wallThickness = (segment as SegmentWallObject).Thickness;
			isOutline = (segment as SegmentWallObject).IsOutline;
		}
		List<SegmentWallSectionObject> list2 = new List<SegmentWallSectionObject>();
		List<(bool, bool, bool)> list3 = new List<(bool, bool, bool)>();
		List<bool> list4 = new List<bool>();
		List<List<MoldingData>> list5 = new List<List<MoldingData>>();
		if (flag)
		{
			List<SegmentWallSectionObject> wallSections = (segment as SegmentWallObject).WallSections;
			List<MoldingData> list6 = new List<MoldingData>();
			foreach (SegmentWallSectionObject item in wallSections)
			{
				list3.Add((item.gameObject.activeInHierarchy, item.DisabledByUser, item.DisabledButVisible));
				list2.Add(item);
				list4.Add(item.WasManuallySplit);
				foreach (MoldingObject molding in item.Moldings)
				{
					list6.Add(new MoldingData
					{
						IsOnSideA = molding.Data.IsOnSideA,
						MoldingSettingGUID = molding.Data.MoldingSettingGUID,
						Colors = molding.Data.Colors
					});
				}
				ItemManager.Instance.ItemOnWallInitialize.AddRange(item.ItemsOnThis);
				ItemManager.Instance.DirtyCheckIfItemStillOnWall.AddRange(item.ItemsOnThis);
				item.ItemsOnThis.Clear();
			}
			list5.Add(list6);
		}
		float num = Vector3.Distance(localPosition, position);
		float num2 = Vector3.Distance(localPosition2, position);
		float num3 = Vector3.Distance(localPosition, position2);
		float num4 = Vector3.Distance(localPosition2, position2);
		NodeObject nodeObject = ((num < num2) ? node1 : node2);
		Vector3 controlPoint2 = ((num < num2) ? vector : vector2);
		NodeObject nodeObject2 = ((num3 < num4) ? node1 : node2);
		Vector3 controlPoint3 = ((num3 < num4) ? vector3 : vector4);
		SegmentObject segmentObject = CreateSplitSegment(segment.NodeA, segment.NodeB, nodeObject, segment.NodeA, segmentType, currentFloorLayer, wallHeight, clusterID, wallThickness, list2, list3, list4, isOutline, list5, playerIndex, isCurved, controlPoint2, actionID);
		segmentObject.PlacedAtHeight = segment.PlacedAtHeight;
		list.Add(segmentObject);
		if (isCurved)
		{
			Vector3 localPosition3 = nodeObject.transform.localPosition;
			Vector3 localPosition4 = nodeObject2.transform.localPosition;
			Vector3 nodeE = ((num < num2) ? localPosition4 : localPosition3);
			Vector3 nodeE2 = ((num < num2) ? localPosition3 : localPosition4);
			controlPoint = GetMiddleControlPoint(vector5, position, position2, nodeE, nodeE2);
		}
		int num5 = 0;
		if (createMiddlePart)
		{
			segmentObject = CreateSplitSegment(nodeObject, nodeObject2, node1, node2, segmentType, currentFloorLayer, wallHeight, clusterID, wallThickness, list2, list3, list4, isOutline, list5, playerIndex, isCurved, controlPoint, actionID);
			segmentObject.PlacedAtHeight = segment.PlacedAtHeight;
			list.Add(segmentObject);
		}
		else
		{
			num5 = GetSegmentPartCost(segment, node1, node2);
			MoneyManager.Instance.ChangeMoney(num5, 0, "SplitSegmentInThree", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\NodeSegmentsZones\\Managers\\SegmentManager.cs", 497);
		}
		segmentObject = CreateSplitSegment(segment.NodeA, segment.NodeB, nodeObject2, segment.NodeB, segmentType, currentFloorLayer, wallHeight, clusterID, wallThickness, list2, list3, list4, isOutline, list5, playerIndex, isCurved, controlPoint3, actionID);
		segmentObject.PlacedAtHeight = segment.PlacedAtHeight;
		list.Add(segmentObject);
		SystemManager.Instance.RegisterMessage(new MessageDeleteSplitSegment
		{
			PlayerIndex = playerIndex,
			ActionID = actionID,
			AutoSplit = autoSplit,
			SegmentToSplit = segment,
			IsWall = flag,
			OldCost = num5
		});
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		return list;
	}

	public SegmentWallSectionObject GetWallSectionFromNodesAndStartHeight(List<NodeObject> nodes, int height)
	{
		if (nodes == null)
		{
			return null;
		}
		SegmentObject wallFromNodes = GetWallFromNodes(nodes);
		if (wallFromNodes == null || wallFromNodes.SegmentType != SegmentTypes.Wall)
		{
			return null;
		}
		foreach (SegmentWallSectionObject wallSection in (wallFromNodes as SegmentWallObject).WallSections)
		{
			if (wallSection.StartHeight == height)
			{
				return wallSection;
			}
		}
		return null;
	}

	public SegmentObject GetWallFromNodes(List<NodeObject> nodes)
	{
		foreach (SegmentObject segmentsInOwnLot in GetSegmentsInOwnLots())
		{
			if (nodes.Contains(segmentsInOwnLot.NodeA) && nodes.Contains(segmentsInOwnLot.NodeB))
			{
				return segmentsInOwnLot;
			}
		}
		return null;
	}

	public static int GetSegmentPartCost(SegmentObject segment, NodeObject nodeA, NodeObject nodeB)
	{
		return MoneyManager.GetWallCostFromWall(segment as SegmentWallObject);
	}

	private Vector3 GetMiddleControlPoint(Vector3 bezier, Vector3 nodeA, Vector3 nodeB, Vector3 nodeE, Vector3 nodeE2)
	{
		Vector3 zero = Vector3.zero;
		zero = MathService.GetSplitBezierPoints(nodeA, nodeB, nodeE, bezier).Item2;
		return MathService.GetSplitBezierPoints(nodeE, nodeB, nodeE2, zero).Item1;
	}

	private SegmentObject CreateSplitSegment(NodeObject segmentNodeA, NodeObject segmentNodeB, NodeObject nodeA, NodeObject nodeB, SegmentTypes segmentType, int currentFloorLayer, int wallHeight, int clusterID, int wallThickness, List<SegmentWallSectionObject> verticalSections, List<(bool, bool, bool)> disabledStatuses, List<bool> wallSplitStatuses, bool isOutline, List<List<MoldingData>> moldings, int playerIndex, bool isCurvedWall, Vector3 controlPoint, int actionID)
	{
		GameObject gameObject = new GameObject("Segment");
		bool flippedSide = false;
		if (segmentNodeA == nodeB || segmentNodeB == nodeA)
		{
			flippedSide = true;
		}
		SegmentObject segmentObject = AddSplitSegmentComponent(segmentType, gameObject, currentFloorLayer, wallHeight, clusterID, wallThickness, verticalSections, disabledStatuses, wallSplitStatuses, isOutline, moldings, flippedSide);
		segmentObject.LotPlacedOnGUID = segmentNodeA.LotPlacedOnGUID;
		segmentObject.InstanceID = InstanceIDManager.Get();
		segmentObject.NodeA = nodeA;
		segmentObject.NodeB = nodeB;
		segmentObject.Position = nodeA.Position;
		if (isCurvedWall)
		{
			segmentObject.IsCurved = true;
			segmentObject.CurveControlPoint = controlPoint;
		}
		segmentObject.IsSnappable = true;
		AllSegments.Add(segmentObject);
		AddLotSegment(segmentObject.LotPlacedOnGUID, segmentObject);
		DirtyPoints.Add(segmentObject);
		DirtyMeshes.AddUnique(segmentObject);
		UndoRedoManager.Instance.AddAction(new CreateSegmentAction
		{
			ActionID = actionID,
			Segment = segmentObject
		}, playerIndex);
		return segmentObject;
	}

	private SegmentObject AddSplitSegmentComponent(SegmentTypes segmentType, GameObject gameObject, int currentLayer, int wallHeight, int clusterId, int wallThickness, List<SegmentWallSectionObject> sections, List<(bool, bool, bool)> disabledStatuses, List<bool> wallSplitStatuses, bool isOutline, List<List<MoldingData>> moldings, bool flippedSide)
	{
		switch (segmentType)
		{
		case SegmentTypes.Wall:
		{
			SegmentWallObject segmentWallObject = gameObject.AddComponent<SegmentWallObject>();
			segmentWallObject.Height = wallHeight;
			segmentWallObject.Thickness = wallThickness;
			segmentWallObject.Layer = currentLayer;
			segmentWallObject.Cluster = clusterId;
			for (int i = 0; i < sections.Count; i++)
			{
				SegmentWallSectionObject segmentWallSectionObject = sections[i];
				Color[] sectionColorsA = (flippedSide ? segmentWallSectionObject.ColorsSideB : segmentWallSectionObject.ColorsSideA);
				Color[] sectionColorsB = (flippedSide ? segmentWallSectionObject.ColorsSideA : segmentWallSectionObject.ColorsSideB);
				ulong surfaceGUIDA = (flippedSide ? segmentWallSectionObject.SurfaceSideBGUID : segmentWallSectionObject.SurfaceSideAGUID);
				ulong surfaceGUIDB = (flippedSide ? segmentWallSectionObject.SurfaceSideAGUID : segmentWallSectionObject.SurfaceSideBGUID);
				SegmentWallSectionObject segmentWallSectionObject2 = CreateWallSection(segmentWallObject, segmentWallSectionObject.StartHeight, segmentWallSectionObject.EndHeight, currentLayer, sectionColorsA, sectionColorsB, surfaceGUIDA, surfaceGUIDB);
				if (segmentWallSectionObject.IsFence)
				{
					segmentWallSectionObject2.IsFence = true;
					segmentWallSectionObject2.FenceGUID = segmentWallSectionObject.FenceGUID;
					segmentWallSectionObject2.FenceColors = segmentWallSectionObject.FenceColors;
				}
				segmentWallSectionObject2.WasManuallySplit = wallSplitStatuses[i];
				segmentWallSectionObject2.gameObject.SetActive(disabledStatuses[i].Item1);
				segmentWallSectionObject2.DisabledByUser = disabledStatuses[i].Item2;
				segmentWallSectionObject2.DisabledButVisible = disabledStatuses[i].Item3;
				DirtyDisabledButVisibleVerticalSections.AddUnique(segmentWallSectionObject2);
				if (moldings.Count > i && moldings[i].Count > 0)
				{
					foreach (MoldingData item in moldings[i])
					{
						MoldingData data = new MoldingData
						{
							IsOnSideA = (flippedSide ? (!item.IsOnSideA) : item.IsOnSideA),
							MoldingSettingGUID = item.MoldingSettingGUID,
							Colors = item.Colors
						};
						MoldingManager.Instance.CreateMolding(segmentWallSectionObject2, data);
					}
				}
				if (i == 0)
				{
					segmentWallObject.OutlineSection = CreateWallSection(segmentWallObject, segmentWallSectionObject.StartHeight, 1, currentLayer, sectionColorsA, sectionColorsB, surfaceGUIDA, surfaceGUIDB, segmentWallSectionObject.IsFence, isOutline: true);
				}
				segmentWallObject.WallSections.Add(segmentWallSectionObject2);
			}
			segmentWallObject.IsOutline = isOutline;
			return segmentWallObject;
		}
		case SegmentTypes.LotPerimeter:
			return AddLotPerimeterObjectData(gameObject);
		case SegmentTypes.Road:
			return AddRoadObjectData(gameObject);
		default:
			Debug.LogError("Split segment with no type, shouldn't happen");
			return null;
		}
	}

	private SegmentObject AddLotPerimeterObjectData(GameObject gameObject)
	{
		HybridReferences instance = HybridReferences.Instance;
		SegmentLotPerimeterObject segmentLotPerimeterObject = gameObject.AddComponent<SegmentLotPerimeterObject>();
		segmentLotPerimeterObject.Layer = 0;
		segmentLotPerimeterObject.MeshRenderer = gameObject.AddComponent<MeshRenderer>();
		segmentLotPerimeterObject.MeshFilter = gameObject.AddComponent<MeshFilter>();
		RaycastTarget raycastTarget = gameObject.AddComponent<RaycastTarget>();
		raycastTarget.ColliderType = ColliderType.Wall;
		raycastTarget.RaycastObject = gameObject;
		segmentLotPerimeterObject.MeshRenderer.material = new Material(instance.LotSegmentMaterial);
		segmentLotPerimeterObject.MeshRenderer.receiveShadows = false;
		segmentLotPerimeterObject.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		segmentLotPerimeterObject.MeshFilter.mesh = instance.LotSegmentMesh;
		return segmentLotPerimeterObject;
	}

	private SegmentObject AddRoadObjectData(GameObject gameObject)
	{
		HybridReferences instance = HybridReferences.Instance;
		SegmentRoadObject segmentRoadObject = gameObject.AddComponent<SegmentRoadObject>();
		segmentRoadObject.Layer = 0;
		segmentRoadObject.MeshRenderer = gameObject.AddComponent<MeshRenderer>();
		segmentRoadObject.MeshFilter = gameObject.AddComponent<MeshFilter>();
		segmentRoadObject.MeshRenderer.material = new Material(instance.RoadMaterial);
		segmentRoadObject.MeshRenderer.receiveShadows = false;
		segmentRoadObject.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		segmentRoadObject.MeshFilter.mesh = instance.RoadMesh;
		return segmentRoadObject;
	}

	public void ResetLotVisibility(ulong lotGUID = 0uL)
	{
		List<SegmentObject> list = null;
		list = ((lotGUID != 0L) ? GetLotSegments(lotGUID) : GetSegmentsInOwnLots());
		foreach (SegmentObject item in list)
		{
			bool flag = false;
			if (item.InvisibleBecauseOfWallMode)
			{
				item.InvisibleBecauseOfWallMode = false;
				flag = true;
			}
			if (item.InvisibleBecauseOfCamera)
			{
				item.InvisibleBecauseOfCamera = false;
				flag = true;
			}
			if (flag)
			{
				DirtyVisibilities.Add(item);
			}
		}
	}

	public void ChangeLotPerimeterVisibility(HybridPlayer player)
	{
		if (!player.IsInTownMap() || player.Player.IsInIntro)
		{
			foreach (SegmentObject allSegment in AllSegments)
			{
				if (allSegment.SegmentType == SegmentTypes.LotPerimeter)
				{
					SegmentLotPerimeterObject segmentLotPerimeterObject = allSegment as SegmentLotPerimeterObject;
					if (!segmentLotPerimeterObject.InvisibleBecauseOfLotSelection)
					{
						segmentLotPerimeterObject.InvisibleBecauseOfLotSelection = true;
						DirtyVisibilities.Add(segmentLotPerimeterObject);
					}
				}
			}
		}
		bool flag = player.Player.State != GameStates.LiveMode && player.Player.State != GameStates.CharacterCreator && player.Player.State != GameStates.Photo && player.Player.State != GameStates.PrefabEditor;
		if (player.Player.IsEditingTown)
		{
			foreach (SegmentObject allSegment2 in AllSegments)
			{
				if (allSegment2.SegmentType == SegmentTypes.LotPerimeter)
				{
					SegmentLotPerimeterObject segmentLotPerimeterObject2 = allSegment2 as SegmentLotPerimeterObject;
					segmentLotPerimeterObject2.InvisibleBecauseOfLotSelection = false;
					DirtyVisibilities.Add(segmentLotPerimeterObject2);
				}
			}
			return;
		}
		if (!(player.IsInTownMap() || flag) || player.Player.IsInIntro)
		{
			return;
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
			if ((!HouseholdManager.Instance.HasCurrentHousehold || lotPerimeterZoneObject.HouseholdOwnerGUID != HouseholdManager.Instance.CurrentHouseholdGUID) && !player.IsInTownMap())
			{
				continue;
			}
			foreach (ZoneSegment segment in lotPerimeterZoneObject.Segments)
			{
				SegmentLotPerimeterObject segmentLotPerimeterObject3 = segment.Segment as SegmentLotPerimeterObject;
				segmentLotPerimeterObject3.InvisibleBecauseOfLotSelection = false;
				DirtyVisibilities.Add(segmentLotPerimeterObject3);
			}
		}
	}

	public void SetSegmentActive(bool isActive, SegmentObject segment, int playerIndex)
	{
		if (segment == null)
		{
			return;
		}
		segment.gameObject.SetActive(isActive);
		NodeObject nodeA = segment.NodeA;
		NodeObject nodeB = segment.NodeB;
		nodeA.IsSnappable = isActive;
		nodeB.IsSnappable = isActive;
		if (isActive)
		{
			nodeA.ConnectedSegments.AddUnique(segment);
			nodeB.ConnectedSegments.AddUnique(segment);
		}
		else
		{
			nodeA.ConnectedSegments.Remove(segment);
			nodeB.ConnectedSegments.Remove(segment);
		}
		if (segment.SegmentType == SegmentTypes.Wall)
		{
			SegmentWallObject segmentWallObject = segment as SegmentWallObject;
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				ItemManager.Instance.DirtyItemOnWall.AddRange(wallSection.ItemsOnThis);
				if (wallSection.gameObject.activeInHierarchy == !isActive)
				{
					wallSection.gameObject.SetActive(isActive && !wallSection.DisabledByUser);
				}
			}
			segmentWallObject.RefreshOutlineStatus();
		}
		PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.SegmentSelected = null;
		RefreshConnectedSegmentsMeshes(segment);
		DirtyPoints.AddUnique(segment);
		DirtyMeshes.AddUnique(segment);
		DirtyMaterials.AddUnique(segment);
		DirtyVisibilities.AddUnique(segment);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(segment);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}

	public void CheckMergeSegment(NodeObject node, int playerIndex, int actionID)
	{
		if (node.ConnectedSegments.Count > 2)
		{
			return;
		}
		SegmentObject[] array = new SegmentObject[node.ConnectedSegments.Count];
		node.ConnectedSegments.CopyTo(array);
		for (int i = 0; i < array.Length; i++)
		{
			SegmentObject segmentObject = array[i];
			List<Vector3> segmentPoints = segmentObject.SegmentPoints;
			Vector3 vector = segmentPoints[0] - segmentPoints[segmentPoints.Count - 1];
			for (int j = i + 1; j < array.Length; j++)
			{
				SegmentObject segmentObject2 = array[j];
				if (segmentObject == segmentObject2)
				{
					continue;
				}
				List<Vector3> segmentPoints2 = segmentObject2.SegmentPoints;
				Vector3 vector2 = segmentPoints2[0] - segmentPoints2[segmentPoints2.Count - 1];
				if (!MathService.AreDirectionsParralel(vector, vector2))
				{
					continue;
				}
				if (segmentObject.SegmentType == SegmentTypes.Wall)
				{
					SegmentWallObject segmentWallObject = segmentObject as SegmentWallObject;
					SegmentWallObject segmentWallObject2 = segmentObject2 as SegmentWallObject;
					if (segmentWallObject.WallSections.Count != segmentWallObject2.WallSections.Count || segmentWallObject.WallSections[segmentWallObject.WallSections.Count - 1].IsFence != segmentWallObject2.WallSections[segmentWallObject2.WallSections.Count - 1].IsFence || segmentWallObject.WallSections[segmentWallObject.WallSections.Count - 1].FenceGUID != segmentWallObject2.WallSections[segmentWallObject2.WallSections.Count - 1].FenceGUID)
					{
						continue;
					}
				}
				node.gameObject.SetActive(value: false);
				UndoRedoManager.Instance.AddAction(new DisableNodeAction
				{
					Node = node,
					ActionID = actionID
				}, playerIndex);
				NodeObject nodeA = ((segmentObject.NodeA == node) ? segmentObject.NodeB : segmentObject.NodeA);
				NodeObject nodeB = ((segmentObject2.NodeA == node) ? segmentObject2.NodeB : segmentObject2.NodeA);
				UndoRedoManager.Instance.AddAction(new DeleteSegmentAction
				{
					ActionID = actionID,
					Segment = segmentObject
				}, playerIndex);
				UndoRedoManager.Instance.AddAction(new DeleteSegmentAction
				{
					ActionID = actionID,
					Segment = segmentObject2
				}, playerIndex);
				CreateMergedSegment(segmentObject.SegmentType, nodeA, nodeB, segmentObject, actionID, segmentObject.Layer, playerIndex);
				SetSegmentActive(isActive: false, segmentObject, playerIndex);
				SetSegmentActive(isActive: false, segmentObject2, playerIndex);
				SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
			}
		}
	}

	private void CreateMergedSegment(SegmentTypes segmentType, NodeObject nodeA, NodeObject nodeB, SegmentObject segment, int actionID, int currentFloorLayer, int playerIndex)
	{
		bool isCurved = segment.IsCurved;
		Vector3 zero = Vector3.zero;
		_ = Vector3.zero;
		bool flag = segmentType == SegmentTypes.Wall;
		bool isOutline = false;
		int clusterID = -1;
		if (flag && segment.Cluster != -1)
		{
			clusterID = segment.Cluster;
		}
		int wallThickness = Settings.Get<Wall>().DefaultThickness;
		int wallHeight = WallHeightManager.Instance.GetWallHeight(segment.LotPlacedOnGUID, clusterID, currentFloorLayer);
		if (flag)
		{
			wallThickness = (segment as SegmentWallObject).Thickness;
			isOutline = (segment as SegmentWallObject).IsOutline;
		}
		List<SegmentWallSectionObject> list = new List<SegmentWallSectionObject>();
		List<(bool, bool, bool)> list2 = new List<(bool, bool, bool)>();
		List<bool> list3 = new List<bool>();
		List<List<MoldingData>> list4 = new List<List<MoldingData>>();
		Vector3 sideCheckNormal = Vector3.zero;
		if (flag)
		{
			List<SegmentWallSectionObject> wallSections = (segment as SegmentWallObject).WallSections;
			List<MoldingData> list5 = new List<MoldingData>();
			foreach (SegmentWallSectionObject item in wallSections)
			{
				if (!item.IsFence && item != null && item.SideA != null && item.SideA.Mesh != null && item.SideA.Mesh.normals.Length != 0)
				{
					sideCheckNormal = item.SideA.Mesh.normals[0];
				}
				list2.Add((item.gameObject.activeInHierarchy, item.DisabledByUser, item.DisabledButVisible));
				list.Add(item);
				list3.Add(item.WasManuallySplit);
				foreach (MoldingObject molding in item.Moldings)
				{
					list5.Add(new MoldingData
					{
						IsOnSideA = molding.Data.IsOnSideA,
						MoldingSettingGUID = molding.Data.MoldingSettingGUID,
						Colors = molding.Data.Colors
					});
				}
			}
			list4.Add(list5);
		}
		SegmentObject segmentObject = CreateSplitSegment(nodeA, nodeB, nodeA, nodeB, segmentType, currentFloorLayer, wallHeight, clusterID, wallThickness, list, list2, list3, isOutline, list4, playerIndex, isCurved, zero, actionID);
		segmentObject.PlacedAtHeight = segment.PlacedAtHeight;
		if (flag)
		{
			SegmentWallObject obj = segmentObject as SegmentWallObject;
			obj.WaitingForSideCheck = true;
			foreach (SegmentWallSectionObject wallSection in obj.WallSections)
			{
				if (!wallSection.IsFence)
				{
					wallSection.SideCheckNormal = sideCheckNormal;
				}
			}
		}
		nodeA.ConnectedSegments.Add(segmentObject);
		nodeB.ConnectedSegments.Add(segmentObject);
	}

	public bool IsOnSameFacade(SegmentWallSectionObject wallSection, SegmentWallSectionObject otherWallSection)
	{
		Vector3 position = wallSection.Wall.NodeA.Position;
		Vector3 position2 = wallSection.Wall.NodeB.Position;
		Vector3 position3 = otherWallSection.Wall.NodeA.Position;
		Vector3 position4 = otherWallSection.Wall.NodeB.Position;
		Vector3 vector = position - position2;
		if (Vector3.Distance(position3, MathService.GetClosestPointOnInfiniteLine(position, vector, position3)) < 0.001f && Vector3.Distance(position4, MathService.GetClosestPointOnInfiniteLine(position2, vector, position4)) < 0.001f)
		{
			return true;
		}
		return false;
	}

	public void CreateOrUpdateWallMaterial(MeshRenderer renderer, float wallLengthDiff, ulong[] surfaces, bool isSelected, bool isHovered, bool isFlashingRed, bool isDisabledButVisible, SegmentWallSectionObject wallSection, Surfaces surfaceSettings, Wall wallSettings, Color[] colors = null)
	{
		if (surfaces == null || surfaces.Length == 0)
		{
			return;
		}
		Surface surfaceByGUID = surfaceSettings.GetSurfaceByGUID(surfaces[0]);
		if (surfaceByGUID != null)
		{
			float x = wallSection.Wall.Length + wallLengthDiff;
			float y = (float)(wallSection.EndHeight - wallSection.StartHeight) * wallSettings.StepHeight;
			MaterialBuilder materialBuilder = MaterialBuilder.Init().IsHovered(isHovered).IsFlashingRed(isFlashingRed)
				.IsDisabledButVisible(isDisabledButVisible)
				.WithLightingMethod(surfaceSettings.DefaultLightingMethod);
			bool flag = !isFlashingRed && !isDisabledButVisible && !surfaceByGUID.WallYStretching && surfaceByGUID.LeftBorder == 0f && surfaceByGUID.RightBorder == 0f && surfaceByGUID.BottomBorder == 0f && surfaceByGUID.TopBorder == 0f && surfaceSettings.EnableMaterialBatching;
			if (flag)
			{
				x = (y = 10000f);
			}
			Material material = ((surfaceByGUID.ColorZoneMap != 0L) ? materialBuilder.WithSurfaces(new List<ulong>
			{
				surfaces[0],
				surfaces[0],
				surfaces[0],
				surfaces[0]
			}).WithColorZoneDefinition(ZoneDefinition.ColorZoneMapNew).WithColorZoneMap(surfaceByGUID.ColorZoneMap, surfaceByGUID.ColorZoneMapTiling)
				.WithColors(colors)
				.TilesInCenter(!surfaceByGUID.WallYStretching)
				.WithWallSize(new Vector2(x, y))
				.WithNineSlice(new Vector4(surfaceByGUID.LeftBorder, surfaceByGUID.RightBorder, surfaceByGUID.BottomBorder, surfaceByGUID.TopBorder))
				.IsWall()
				.UpdateMaterial(renderer, flag) : ((!wallSection.IsFence || colors.Length <= 1) ? materialBuilder.WithSurface(surfaces[0]).WithColorZoneDefinition(ZoneDefinition.OneZoneNew).WithColor(colors[0])
				.TilesInCenter(!surfaceByGUID.WallYStretching)
				.IsWall()
				.WithWallSize(new Vector2(x, y))
				.WithNineSlice(new Vector4(surfaceByGUID.LeftBorder, surfaceByGUID.RightBorder, surfaceByGUID.BottomBorder, surfaceByGUID.TopBorder))
				.UpdateMaterial(renderer, flag) : materialBuilder.WithSurfaces(new List<ulong>(surfaces)).WithColorZoneDefinition(ZoneDefinition.VertexZones).WithColors(colors)
				.WithTilingScaling(Vector2.one)
				.UpdateMaterial(renderer, flag)));
			renderer.material = material;
		}
	}

	public void ToggleWallColliders(bool fullCollider, ulong lotGUID = 0uL)
	{
		List<SegmentObject> list = new List<SegmentObject>();
		list = ((lotGUID != 0L) ? GetLotSegments(lotGUID) : GetSegmentsInOwnLots());
		foreach (SegmentObject item in list)
		{
			if (item == null || item.SegmentType != SegmentTypes.Wall || item.IsCurved)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection in ((SegmentWallObject)item).WallSections)
			{
				if (!(wallSection.SideA == null) && !(wallSection.SideA.MeshCollider == null) && !(wallSection.SideB == null) && !(wallSection.SideB.MeshCollider == null))
				{
					if (fullCollider)
					{
						wallSection.SideA.MeshCollider.sharedMesh = wallSection.SideA.Mesh;
						wallSection.SideB.MeshCollider.sharedMesh = wallSection.SideB.Mesh;
					}
					else
					{
						wallSection.SideA.MeshCollider.sharedMesh = wallSection.SideA.MeshWithHoles;
						wallSection.SideB.MeshCollider.sharedMesh = wallSection.SideB.MeshWithHoles;
					}
				}
			}
		}
	}

	public void GetWallColliderStates(ulong lotGUID = 0uL)
	{
		List<SegmentObject> list = new List<SegmentObject>();
		list = ((lotGUID != 0L) ? GetLotSegments(lotGUID) : GetSegmentsInOwnLots());
		foreach (SegmentObject item in list)
		{
			if (item.SegmentType != SegmentTypes.Wall || item.IsCurved)
			{
				continue;
			}
			SegmentWallObject segmentWallObject = (SegmentWallObject)item;
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				if (!(wallSection == null))
				{
					bool flag = false;
					bool flag2 = false;
					if (wallSection.SideA != null && wallSection.SideA.MeshCollider != null && wallSection.SideA.MeshCollider.sharedMesh == wallSection.SideA.Mesh)
					{
						flag = true;
					}
					if (wallSection.SideB != null && wallSection.SideB.MeshCollider != null && wallSection.SideB.MeshCollider.sharedMesh == wallSection.SideB.Mesh)
					{
						flag2 = true;
					}
					if (flag && flag2)
					{
						segmentWallObject.CurrentColliderState = true;
					}
					else
					{
						segmentWallObject.CurrentColliderState = false;
					}
				}
			}
		}
	}

	public void RevertWallColliders(ulong lotGUID = 0uL)
	{
		List<SegmentObject> list = new List<SegmentObject>();
		list = ((lotGUID != 0L) ? GetLotSegments(lotGUID) : GetSegmentsInOwnLots());
		foreach (SegmentObject item in list)
		{
			if (item.SegmentType != SegmentTypes.Wall || item.IsCurved)
			{
				continue;
			}
			SegmentWallObject segmentWallObject = (SegmentWallObject)item;
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				if (!(wallSection.SideA == null) && !(wallSection.SideA.MeshCollider == null) && !(wallSection.SideB == null) && !(wallSection.SideB.MeshCollider == null))
				{
					if (segmentWallObject.CurrentColliderState)
					{
						wallSection.SideA.MeshCollider.sharedMesh = wallSection.SideA.Mesh;
						wallSection.SideB.MeshCollider.sharedMesh = wallSection.SideB.Mesh;
					}
					else
					{
						wallSection.SideA.MeshCollider.sharedMesh = wallSection.SideA.MeshWithHoles;
						wallSection.SideB.MeshCollider.sharedMesh = wallSection.SideB.MeshWithHoles;
					}
				}
			}
		}
	}

	public bool GetSegmentVisibilityStatus(Vector3 cameraPosition, bool fromAToB, List<Vector3> segmentPoints)
	{
		int count = segmentPoints.Count;
		if (count == 2)
		{
			return GetPointsVisibilityStatus(cameraPosition, fromAToB, segmentPoints[0], segmentPoints[count - 1]);
		}
		if (GetPointsVisibilityStatus(cameraPosition, fromAToB, segmentPoints[0], segmentPoints[1]) && GetPointsVisibilityStatus(cameraPosition, fromAToB, segmentPoints[count - 2], segmentPoints[count - 1]))
		{
			return GetPointsVisibilityStatus(cameraPosition, fromAToB, segmentPoints[0], segmentPoints[count - 1]);
		}
		return false;
	}

	private bool GetPointsVisibilityStatus(Vector3 cameraPosition, bool fromAToB, Vector3 pointAPosition, Vector3 pointBPosition)
	{
		Vector3 vector = (fromAToB ? pointBPosition : pointAPosition);
		Vector3 vector2 = (fromAToB ? pointAPosition : pointBPosition);
		float z = vector2.x - vector.x;
		float num = vector2.z - vector.z;
		return Vector3.Dot(new Vector3(0f - num, 0f, z), cameraPosition - (vector + vector2) / 2f) > 0f;
	}

	public void RefreshSegments(SegmentObject segment)
	{
		List<NodeObject> list = new List<NodeObject> { segment.NodeA, segment.NodeB };
		List<SegmentObject> list2 = new List<SegmentObject> { segment };
		List<SegmentObject> segmentsInOwnLots = GetSegmentsInOwnLots();
		foreach (SegmentObject item in segmentsInOwnLots)
		{
			if (item.SegmentType == segment.SegmentType && item.Layer == segment.Layer && item.Cluster == segment.Cluster && (item.ReplacingSegment == segment || item.NodeA == segment.NodeA || item.NodeA == segment.NodeB || item.NodeB == segment.NodeA || item.NodeB == segment.NodeB))
			{
				list2.AddUnique(item);
				list.AddUnique(item.NodeA);
				list.AddUnique(item.NodeB);
			}
		}
		foreach (SegmentObject item2 in segmentsInOwnLots)
		{
			if (list2.Contains(item2))
			{
				continue;
			}
			foreach (NodeObject item3 in list)
			{
				if (item2.NodeA == item3 || item2.NodeB == item3)
				{
					list2.AddUnique(item2);
				}
			}
		}
		if (segment.SegmentType == SegmentTypes.Wall)
		{
			List<ZoneObject> list3 = new List<ZoneObject>();
			foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
			{
				if (zonesInOwnLot.SegmentType != segment.SegmentType || zonesInOwnLot.Layer != segment.Layer)
				{
					continue;
				}
				foreach (ZoneSegment segment2 in zonesInOwnLot.Segments)
				{
					if (list2.Contains(segment2.Segment))
					{
						list3.AddUnique(zonesInOwnLot);
						break;
					}
				}
			}
			foreach (ZoneObject item4 in list3)
			{
				foreach (ZoneWallPlatformObject platform in (item4 as ZoneWallObject).Platforms)
				{
					ItemManager.Instance.ItemOnFloorInitializeNextFrame.AddRange(platform.ItemsOnThis);
					ItemManager.Instance.DirtyCheckIfItemStillOnFloor.AddRange(platform.ItemsOnThis);
				}
			}
		}
		foreach (SegmentObject item5 in list2)
		{
			DirtyPoints.AddUnique(item5);
			DirtyMeshes.AddUnique(item5);
			PathfindingManager.Instance.DirtyObjectLists.AddDirty(item5);
			if (item5.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection in (item5 as SegmentWallObject).WallSections)
			{
				if (wallSection.ItemsOnThis.Count != 0)
				{
					if (item5 == segment)
					{
						ItemManager.Instance.DirtyItemOnWall.AddRange(wallSection.ItemsOnThis);
						continue;
					}
					ItemManager.Instance.ItemOnWallInitialize.AddRange(wallSection.ItemsOnThis);
					ItemManager.Instance.DirtyCheckIfItemStillOnWall.AddRange(wallSection.ItemsOnThis);
				}
			}
		}
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(segment.LotPlacedOnGUID);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}

	public Vector3 GetWallNormalToward(SegmentWallObject wall, Vector3 referencePoint)
	{
		Vector3 vector = Vector3.Normalize(wall.SegmentPoints[1] - wall.SegmentPoints[0]);
		Vector3 normalized = new Vector3(vector.z, 0f, 0f - vector.x).normalized;
		Vector3 vector2 = (wall.NodeA.Position + wall.NodeB.Position) / 2f;
		Vector3 a = vector2 - normalized * 2f;
		Vector3 a2 = vector2 + normalized * 2f;
		Vector3 b = referencePoint;
		a.y = b.y;
		a2.y = b.y;
		if (Vector3.Distance(a, b) < Vector3.Distance(a2, b))
		{
			return -normalized;
		}
		return normalized;
	}

	public bool IsWallExterior(SegmentWallObject wall, Items itemSetting, BuildModeCatalogTags tagSetting)
	{
		bool flag = false;
		foreach (SegmentWallSectionObject wallSection in wall.WallSections)
		{
			if (wallSection.gameObject.activeInHierarchy)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		List<ZoneObject> list = new List<ZoneObject>();
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(wall.LotPlacedOnGUID))
		{
			if (lotZone.SegmentType != SegmentTypes.Wall || lotZone.Layer != wall.Layer || lotZone.Cluster != wall.Cluster)
			{
				continue;
			}
			foreach (ZoneSegment segment in lotZone.Segments)
			{
				if (!(segment.Segment != wall))
				{
					list.AddUnique(lotZone);
				}
			}
		}
		if (list.Count == 0)
		{
			wall.OutsideSide = WallVerticalSectionPartSides.Top;
			return true;
		}
		if (list.Count == 1)
		{
			CheckRendererSides(list[0], 1);
			return true;
		}
		foreach (ZoneObject item in list)
		{
			bool flag2 = false;
			foreach (ZoneSegment segment2 in item.Segments)
			{
				SegmentWallObject segmentWallObject = segment2.Segment as SegmentWallObject;
				if (segmentWallObject == wall)
				{
					continue;
				}
				if (segmentWallObject.IsFence())
				{
					flag2 = true;
					break;
				}
				bool flag3 = false;
				foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
				{
					if (!wallSection2.gameObject.activeInHierarchy)
					{
						flag3 = true;
						break;
					}
					List<ItemObjectRoot> itemsOnThis = wallSection2.ItemsOnThis;
					if (itemsOnThis == null)
					{
						continue;
					}
					foreach (ItemObjectRoot item2 in itemsOnThis)
					{
						CatalogueItem itemByGUID = itemSetting.GetItemByGUID(item2.CatalogueGUID);
						if (itemByGUID == null || itemByGUID.Tag == null)
						{
							continue;
						}
						UlongAndGuid[] array = itemByGUID.Tag;
						foreach (UlongAndGuid ulongAndGuid in array)
						{
							BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(ulongAndGuid);
							if (tagByGUID != null && tagByGUID.MakesWallNotFull)
							{
								flag3 = true;
								break;
							}
						}
						if (flag3)
						{
							break;
						}
					}
					if (flag3)
					{
						break;
					}
				}
				if (flag3)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				CheckRendererSides(item, -1);
				return true;
			}
		}
		return false;
		void CheckRendererSides(ZoneObject zone, int flip)
		{
			Vector3 vector = Vector3.Normalize(wall.SegmentPoints[1] - wall.SegmentPoints[0]);
			Vector3 normalized = new Vector3(vector.z, 0f, 0f - vector.x).normalized;
			Vector3 vector2 = (wall.NodeA.Position + wall.NodeB.Position) / 2f;
			Vector3 a = vector2 - normalized * 2f * flip;
			Vector3 a2 = vector2 + normalized * 2f * flip;
			Vector3 averagePosition = zone.AveragePosition;
			a.y = averagePosition.y;
			a2.y = averagePosition.y;
			bool flag4 = Vector3.Distance(a, averagePosition) < Vector3.Distance(a2, averagePosition);
			wall.OutsideSide = (flag4 ? WallVerticalSectionPartSides.SideA : WallVerticalSectionPartSides.SideB);
		}
	}

	public float GetDistanceToSegment(SegmentObject segment, Vector3 position)
	{
		Vector3 vector = segment.NodeB.Position - segment.NodeA.Position;
		float num = Vector3.Dot(position - segment.NodeA.Position, vector);
		float num2 = segment.Length * segment.Length;
		if (num2 == 0f)
		{
			return Vector3.Distance(position, segment.NodeA.Position);
		}
		float value = num / num2;
		value = Mathf.Clamp01(value);
		Vector3 b = segment.NodeA.Position + vector * value;
		return Vector3.Distance(position, b);
	}
}
