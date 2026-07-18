using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class DuplicateFloorEvent : ParaMessageSystem<MessageDuplicateFloor>
{
	public override void UpdateMessage(MessageDuplicateFloor message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(message.PlayerIndex);
		ZoneWallObject wallZone = message.Platform.WallZone;
		ulong lotPlacedOnGUID = wallZone.LotPlacedOnGUID;
		int cluster = wallZone.Cluster;
		int num = wallZone.Layer + 1;
		NodeManager instance = NodeManager.Instance;
		List<NodeObject> lotNodes = instance.GetLotNodes(lotPlacedOnGUID);
		List<NodeObject> list = new List<NodeObject>();
		foreach (NodeObject item in lotNodes)
		{
			if (!(item == null) && item.isActiveAndEnabled)
			{
				if (item.Layer == num && item.Cluster == cluster)
				{
					uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotDuplicateFloor"), message.Platform.WallZone.AveragePosition);
					return;
				}
				if (item.Layer == wallZone.Layer && item.Cluster == cluster)
				{
					list.Add(item);
				}
			}
		}
		int num2 = 0;
		SegmentManager instance2 = SegmentManager.Instance;
		List<SegmentObject> lotSegments = instance2.GetLotSegments(lotPlacedOnGUID);
		List<SegmentObject> list2 = new List<SegmentObject>();
		foreach (SegmentObject item2 in lotSegments)
		{
			if (item2 == null || !item2.isActiveAndEnabled || item2.Layer != wallZone.Layer || item2.Cluster != cluster)
			{
				continue;
			}
			list2.Add(item2);
			num2 += MoneyManager.GetWallCostFromWall(item2 as SegmentWallObject);
			foreach (SegmentWallSectionObject wallSection in ((SegmentWallObject)item2).WallSections)
			{
				foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
				{
					num2 += itemsOnThi.GetPrice();
				}
			}
		}
		ZoneManager instance3 = ZoneManager.Instance;
		List<ZoneObject> lotZones = instance3.GetLotZones(lotPlacedOnGUID);
		List<ZoneObject> list3 = new List<ZoneObject>();
		foreach (ZoneObject item3 in lotZones)
		{
			if (item3 == null || !item3.isActiveAndEnabled || item3.IsGlobal || item3.Layer != wallZone.Layer || item3.Cluster != cluster)
			{
				continue;
			}
			list3.Add(item3);
			foreach (ZoneWallPlatformObject platform2 in ((ZoneWallObject)item3).Platforms)
			{
				if (platform2.Height != 0)
				{
					num2 += MoneyManager.GetPlatformCost(item3.SurfaceArea);
				}
				foreach (ItemObjectRoot itemsOnThi2 in platform2.ItemsOnThis)
				{
					num2 += itemsOnThi2.GetPrice();
				}
			}
		}
		if (MoneyManager.Instance.CanPurchase(num2))
		{
			MoneyManager.Instance.ChangeMoney(-num2, message.PlayerIndex, "UpdateMessage", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Zones\\MessageDuplicateFloor.cs", 87);
			Dictionary<NodeObject, NodeObject> dictionary = new Dictionary<NodeObject, NodeObject>();
			List<NodeObject> list4 = new List<NodeObject>();
			foreach (NodeObject item4 in list)
			{
				NodeObject nodeObject = instance.CreateNodeObject(SegmentTypes.Wall, num);
				nodeObject.InstanceID = InstanceIDManager.Get();
				nodeObject.PlacementTime = Time.unscaledTime;
				nodeObject.PlacementPlayer = -1;
				nodeObject.LotPlacedOnGUID = lotPlacedOnGUID;
				nodeObject.Cluster = cluster;
				nodeObject.Position = item4.Position;
				nodeObject.IsLeaf = item4.IsLeaf;
				dictionary.Add(item4, nodeObject);
				instance.AllNodes.Add(nodeObject);
				instance.AddLotNode(lotPlacedOnGUID, nodeObject);
				list4.Add(nodeObject);
			}
			Dictionary<SegmentObject, SegmentObject> dictionary2 = new Dictionary<SegmentObject, SegmentObject>();
			List<SegmentObject> list5 = new List<SegmentObject>();
			List<ItemObjectRoot> list6 = new List<ItemObjectRoot>();
			foreach (SegmentObject item5 in list2)
			{
				SegmentWallObject segmentWallObject = (SegmentWallObject)item5;
				SegmentWallObject segmentWallObject2 = instance2.CreateSegmentObject(SegmentTypes.Wall, segmentWallObject.Height, cluster, segmentWallObject.Thickness, num, WallHeightType.FullWall, 0) as SegmentWallObject;
				segmentWallObject2.InstanceID = InstanceIDManager.Get();
				segmentWallObject2.LotPlacedOnGUID = lotPlacedOnGUID;
				segmentWallObject2.NodeA = dictionary[item5.NodeA];
				segmentWallObject2.NodeA.ConnectedSegments.Add(segmentWallObject2);
				segmentWallObject2.NodeB = dictionary[item5.NodeB];
				segmentWallObject2.NodeB.ConnectedSegments.Add(segmentWallObject2);
				segmentWallObject2.Position = segmentWallObject2.NodeA.Position;
				segmentWallObject2.PlacementPlayer = -1;
				segmentWallObject2.PlacementTime = Time.unscaledTime;
				segmentWallObject2.IsCurved = segmentWallObject.IsCurved;
				segmentWallObject2.CurveControlPoint = segmentWallObject.CurveControlPoint;
				segmentWallObject2.SegmentPoints = segmentWallObject.SegmentPoints.Copy();
				UnityEngine.Object.Destroy(segmentWallObject2.WallSections[0].gameObject);
				segmentWallObject2.WallSections.Clear();
				segmentWallObject2.WallSectionHeights.Clear();
				foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
				{
					SegmentWallSectionObject segmentWallSectionObject = instance2.CreateWallSection(segmentWallObject2, wallSection2.StartHeight, wallSection2.EndHeight, num, wallSection2.ColorsSideA, wallSection2.ColorsSideB, wallSection2.SurfaceSideAGUID, wallSection2.SurfaceSideBGUID, wallSection2.DisabledByUser);
					segmentWallSectionObject.WasManuallySplit = wallSection2.WasManuallySplit;
					segmentWallSectionObject.IsFence = wallSection2.IsFence;
					segmentWallSectionObject.FenceGUID = wallSection2.FenceGUID;
					segmentWallSectionObject.FenceColors = wallSection2.FenceColors;
					segmentWallObject2.WallSectionHeights.Add(segmentWallSectionObject.StartHeight);
					segmentWallObject2.WallSections.Add(segmentWallSectionObject);
					list6.AddRange(SpawnItemsOnObjects(wallSection2.ItemsOnThis, lotPlacedOnGUID, num, segmentWallObject, null, segmentWallSectionObject));
					foreach (MoldingObject molding in wallSection2.Moldings)
					{
						MoldingManager.Instance.CreateMolding(segmentWallSectionObject, new MoldingData
						{
							IsOnSideA = molding.Data.IsOnSideA,
							MoldingSettingGUID = molding.Data.MoldingSettingGUID,
							Colors = molding.Data.Colors
						});
					}
				}
				WallHeightManager.Instance.SetWallHeight(lotPlacedOnGUID, cluster, num, segmentWallObject2.Height);
				dictionary2.Add(item5, segmentWallObject2);
				instance2.AllSegments.Add(segmentWallObject2);
				instance2.AddLotSegment(lotPlacedOnGUID, segmentWallObject2);
				instance2.DirtyMaterials.AddUnique(segmentWallObject2);
				instance2.DirtyPoints.AddUnique(segmentWallObject2);
				instance2.DirtyMeshes.AddUnique(segmentWallObject2);
				instance2.DirtyVerticalSections.Add(segmentWallObject2);
				list5.Add(segmentWallObject2);
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(segmentWallObject2);
			}
			List<ZoneObject> list7 = new List<ZoneObject>();
			foreach (ZoneObject item6 in list3)
			{
				ZoneObject zoneObject = instance3.CreateZone(SegmentTypes.Wall, num);
				zoneObject.InstanceID = InstanceIDManager.Get();
				zoneObject.LotPlacedOnGUID = lotPlacedOnGUID;
				zoneObject.Cluster = cluster;
				zoneObject.PlacementPlayer = -1;
				zoneObject.PlacementTime = Time.unscaledTime;
				List<NodeObject> list8 = new List<NodeObject>();
				foreach (ZoneSegment segment in item6.Segments)
				{
					NodeObject nodeObject2 = dictionary[segment.FirstNode];
					list8.Add(nodeObject2);
					zoneObject.Segments.Add(new ZoneSegment
					{
						FirstNode = nodeObject2,
						FromAToB = segment.FromAToB,
						Segment = dictionary2[segment.Segment]
					});
				}
				zoneObject.Position = zoneObject.Segments[0].FirstNode.Position;
				zoneObject.AveragePosition = instance3.GetAveragePosition(list8);
				zoneObject.SurfaceArea = instance3.GetSurfaceArea(list8);
				ZoneWallObject zoneWallObject = (ZoneWallObject)zoneObject;
				ZoneWallObject zoneWallObject2 = (ZoneWallObject)item6;
				instance3.CreateWallZoneFromExistingPlatforms(zoneWallObject, zoneWallObject2.Platforms);
				for (int i = 0; i < zoneWallObject2.Platforms.Count; i++)
				{
					ZoneWallPlatformObject zoneWallPlatformObject = zoneWallObject2.Platforms[i];
					ZoneWallPlatformObject platform = zoneWallObject.Platforms[i];
					if (zoneWallPlatformObject.Height > 0)
					{
						num2 -= MoneyManager.GetPlatformCost(item6.SurfaceArea);
					}
					list6.AddRange(SpawnItemsOnObjects(zoneWallPlatformObject.ItemsOnThis, lotPlacedOnGUID, num, zoneWallObject.Segments[0].Segment as SegmentWallObject, null, null, platform, dictionary2));
				}
				instance3.AddLotZone(lotPlacedOnGUID, zoneObject);
				instance3.AllZones.AddUnique(zoneObject);
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(zoneWallObject);
				list7.Add(zoneObject);
			}
			int actionID = UndoRedoManager.Instance.GenerateID(message.PlayerIndex);
			List<DeleteZoneAction> list9 = new List<DeleteZoneAction>();
			foreach (ZoneObject item7 in list7)
			{
				list = new List<NodeObject>();
				List<(int, Color[], ulong, float, bool, bool, List<ItemObjectRoot>)> list10 = new List<(int, Color[], ulong, float, bool, bool, List<ItemObjectRoot>)>();
				List<(int, bool)> list11 = new List<(int, bool)>();
				wallZone = (ZoneWallObject)item7;
				foreach (ZoneSegment segment2 in wallZone.Segments)
				{
					list.Add(segment2.FirstNode);
				}
				foreach (ZoneWallPlatformObject platform3 in wallZone.Platforms)
				{
					if (!list11.Contains((platform3.Height, platform3.IsCeiling)))
					{
						list10.Add((platform3.Height, platform3.Colors, platform3.SurfaceGUID, platform3.FloorOrientation, platform3.IsCeiling, platform3.gameObject.activeInHierarchy, new List<ItemObjectRoot>()));
						list11.Add((platform3.Height, platform3.IsCeiling));
					}
				}
				list9.Add(new DeleteZoneAction(message.PlayerIndex)
				{
					ActionID = actionID,
					Nodes = list,
					Platforms = list10
				});
			}
			UndoRedoManager.Instance.AddAction(new DuplicateFloorAction
			{
				ActionID = actionID,
				MoneyChange = -num2,
				Segments = list5,
				Nodes = list4,
				Items = list6,
				OriginalPlatform = message.Platform,
				DeleteZoneActions = list9
			}, message.PlayerIndex);
			SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
			if (player.GetLotLayer(lotPlacedOnGUID) != num)
			{
				SystemManager.Instance.RegisterMessage(new MessageChangeVisibleLayer
				{
					LayerUp = true,
					PlayerIndex = message.PlayerIndex
				});
			}
			Settings.Get<Audio>().BuildMode.AudioFloorDuplicate.Play();
			player.PlatformSelected = null;
			player.PlatformToBeSelected = message.Platform;
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotPlacedOnGUID);
		}
		else
		{
			uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotAffordDuplicateFloor"), message.Platform.WallZone.AveragePosition);
		}
	}

	private List<ItemObjectRoot> SpawnItemsOnObjects(List<ItemObjectRoot> itemsOnThis, ulong lotGUID, int layer, SegmentWallObject segment, ItemObjectRoot itemObject = null, SegmentWallSectionObject wallSection = null, ZoneWallPlatformObject platform = null, Dictionary<SegmentObject, SegmentObject> segmentRelations = null)
	{
		ItemManager instance = ItemManager.Instance;
		float stepHeight = Settings.Get<Wall>().StepHeight;
		float segmentHeight = (float)segment.Height * stepHeight;
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		foreach (ItemObjectRoot itemsOnThi in itemsOnThis)
		{
			if (itemsOnThi == null || !itemsOnThi.isActiveAndEnabled)
			{
				continue;
			}
			ItemObjectRoot itemObjectRoot = SpawnItem(itemsOnThi, itemsOnThi.CatalogueGUID, lotGUID, layer, segmentHeight);
			if (itemsOnThi.SegmentSnappedTo != null && segmentRelations != null && segmentRelations.ContainsKey(itemsOnThi.SegmentSnappedTo))
			{
				itemObjectRoot.SegmentSnappedTo = segmentRelations[itemsOnThi.SegmentSnappedTo];
			}
			if (itemObject != null)
			{
				itemObjectRoot.ItemPlacedOn = itemObject;
				itemObject.ItemsOnThis.Add(itemObjectRoot);
				instance.ItemOnItemInitialize.Add(itemObjectRoot);
				foreach (ItemObjectPlacementSlot child in itemObject.GetChildren<ItemObjectPlacementSlot>())
				{
					if (child.GUID == itemsOnThi.PlacementSlotPlacedOn)
					{
						child.ItemOnInstanceID = itemObjectRoot.InstanceID;
						itemObjectRoot.PlacementSlotPlacedOn = child.GUID;
					}
				}
			}
			if (wallSection != null)
			{
				itemObjectRoot.WallSectionPlacedOn = wallSection;
				wallSection.ItemsOnThis.Add(itemObjectRoot);
				instance.ItemOnWallInitialize.Add(itemObjectRoot);
			}
			if (platform != null)
			{
				itemObjectRoot.FloorPlacedOn = platform;
				if (platform.IsCeiling)
				{
					itemObjectRoot.Layer++;
				}
				platform.ItemsOnThis.Add(itemObjectRoot);
				instance.ItemOnFloorInitializeNextFrame.Add(itemObjectRoot);
			}
			if (itemsOnThi.ItemsOnThis != null)
			{
				list.AddRange(SpawnItemsOnObjects(itemsOnThi.ItemsOnThis, lotGUID, layer, segment, itemObjectRoot, null, null, segmentRelations));
			}
			if (itemsOnThi.ItemsAttachedToThis != null)
			{
				list.AddRange(SpawnItemsAttachedToObjects(itemsOnThi.ItemsAttachedToThis, lotGUID, layer, itemObjectRoot, segmentHeight));
			}
			list.Add(itemObjectRoot);
		}
		return list;
	}

	private List<ItemObjectRoot> SpawnItemsAttachedToObjects(List<ItemObjectRoot> itemsAttachedToThis, ulong lotGUID, int layer, ItemObjectRoot itemAttachedTo, float segmentHeight)
	{
		List<ItemObjectRoot> result = new List<ItemObjectRoot>();
		foreach (ItemObjectRoot itemsAttachedToThi in itemsAttachedToThis)
		{
			if (itemsAttachedToThi == null || !itemsAttachedToThi.isActiveAndEnabled)
			{
				continue;
			}
			ItemObjectRoot itemObjectRoot = SpawnItem(itemsAttachedToThi, itemsAttachedToThi.CatalogueGUID, lotGUID, layer, segmentHeight);
			itemObjectRoot.ItemAttachedTo = itemAttachedTo;
			itemAttachedTo.ItemsAttachedToThis.AddUnique(itemObjectRoot);
			foreach (ItemObjectChairSlot child in itemAttachedTo.GetChildren<ItemObjectChairSlot>())
			{
				if (child.GUID == itemsAttachedToThi.ChairSlotPlacedOn)
				{
					child.ItemInSlotInstanceID = itemObjectRoot.InstanceID;
					itemObjectRoot.ChairSlotPlacedOn = child.GUID;
				}
			}
		}
		return result;
	}

	private ItemObjectRoot SpawnItem(ItemObjectRoot itemCopied, ulong catalogGUID, ulong lotGUID, int layer, float segmentHeight)
	{
		ItemManager instance = ItemManager.Instance;
		ItemObjectRoot itemObjectRoot = instance.SpawnItemGenericDuplicate(catalogGUID, lotGUID);
		itemObjectRoot.InstanceID = InstanceIDManager.Get();
		itemObjectRoot.CopyFrom(itemCopied);
		itemObjectRoot.Layer = layer;
		itemObjectRoot.CubeTransform.LocalPosition = itemCopied.CubeTransform.LocalPosition;
		itemObjectRoot.CubeTransform.LocalPosition.y = itemCopied.transform.position.y + segmentHeight + (itemCopied.IsWallItem ? 0f : SegmentManager.PLATFORM_OFFSET);
		itemObjectRoot.CubeTransform.LocalScale = itemCopied.CubeTransform.LocalScale;
		itemObjectRoot.CubeTransform.Size = itemCopied.CubeTransform.Size;
		itemObjectRoot.transform.rotation = itemCopied.transform.rotation;
		instance.DirtyCubeTransforms.Add(itemObjectRoot.CubeTransform);
		itemObjectRoot.SetupSkin(itemCopied.CurrentSkinGUID);
		itemObjectRoot.StateValues = itemCopied.StateValues.Copy();
		foreach (KeyValuePair<ulong, float> stateValue in itemObjectRoot.StateValues)
		{
			instance.DirtyStates.Add((itemObjectRoot, stateValue.Key, ItemStateEvent.OnEnter, stateValue.Value, false, true));
		}
		if (itemObjectRoot.TryGetComponent<ItemObjectFitToRoomHeight>(out var component))
		{
			instance.DirtyFitToRooms.Add(component);
		}
		ItemLocatorManager.Instance.TryAddItemToLocatorList(itemObjectRoot);
		ItemSlotManager.Instance.TryAddItemToSlotList(itemObjectRoot);
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.Add(itemObjectRoot);
		return itemObjectRoot;
	}
}
