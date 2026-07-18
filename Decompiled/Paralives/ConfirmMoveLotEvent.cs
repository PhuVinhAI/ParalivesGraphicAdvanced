using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ConfirmMoveLotEvent : ParaMessageSystem<MessageConfirmMoveLot>
{
	private bool CheckIfItemIsInLot(ItemObjectRoot item, Player player)
	{
		Items items = Settings.Get<Items>();
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(player.ItemSelected.LotPlacedOnGUID);
		if (lotPerimeterZoneObjectByGUID == null)
		{
			return false;
		}
		foreach (ObjectToMove item2 in player.InitialMoveLotData.LotInMovement)
		{
			if (item2.Node != null && !MathService.ZoneObjectContainsPoint(lotPerimeterZoneObjectByGUID, item2.Node.Position))
			{
				return false;
			}
			if (!(item2.Item != null))
			{
				continue;
			}
			CatalogueItem itemByGUID = items.GetItemByGUID(item.CatalogueGUID);
			ItemCubeTransform cubeTransform = item.CubeTransform;
			List<Vector3> itemPoints = cubeTransform.GetItemPoints(item.transform.rotation);
			List<Vector3> points = lotPerimeterZoneObjectByGUID.GetPoints();
			if (MathService.PointCollectionContainsPoint(points, cubeTransform.LocalPosition))
			{
				bool flag = false;
				if (!itemByGUID.OnlyCheckPivotAndNotBoundsForPlacement())
				{
					flag = MathService.SquareIntersectsWithZone(itemPoints, points);
				}
				if (flag)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override void UpdateMessage(MessageConfirmMoveLot message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (!CheckIfItemIsInLot(player.ItemSelected, player))
		{
			UI.Get<UIFloatingText>(message.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_EverythingMustStayOnLot"), player.ItemSelected.CubeTransform.LocalPosition);
			return;
		}
		Settings.Get<Audio>().BuildMode.AudioItemPlacement.Play();
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		List<ItemObjectRoot> list2 = new List<ItemObjectRoot>();
		List<ItemObjectRoot> list3 = new List<ItemObjectRoot>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ulong lotPlacedOnGUID = player.ItemSelected.LotPlacedOnGUID;
		if (player.InitialMoveLotData != null && player.InitialMoveLotData.IsPremade)
		{
			if (player.InitialMoveLotData.Cost > 0)
			{
				MoneyManager.Instance.ChangeMoney(-player.InitialMoveLotData.Cost, 0, "UpdateMessage", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\BuildMode\\MessageConfirmMoveLot.cs", 67);
			}
			NodeManager instance = NodeManager.Instance;
			SegmentManager instance2 = SegmentManager.Instance;
			ZoneManager instance3 = ZoneManager.Instance;
			ItemManager instance4 = ItemManager.Instance;
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotPlacedOnGUID);
			foreach (ObjectToMove item2 in player.InitialMoveLotData.LotInMovement)
			{
				if (item2.Node != null)
				{
					NodeObject node = item2.Node;
					instance.RemoveNodeFromLot(node);
					node.LotPlacedOnGUID = lotPlacedOnGUID;
					node.InstanceID = InstanceIDManager.Get();
					instance.AddLotNode(lotPlacedOnGUID, node);
				}
				if (item2.Segment != null)
				{
					SegmentObject segment = item2.Segment;
					instance2.RemoveSegmentFromLot(segment);
					instance2.DirtyPoints.AddUnique(segment);
					instance2.DirtyMeshes.AddUnique(segment);
					instance2.DirtyVerticalSections.AddUnique(segment);
					instance2.DirtyMaterials.AddUnique(segment);
					segment.LotPlacedOnGUID = lotPlacedOnGUID;
					segment.InstanceID = InstanceIDManager.Get();
					SegmentWallObject segmentWallObject = (SegmentWallObject)segment;
					foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
					{
						wallSection.InstanceID = InstanceIDManager.Get();
					}
					instance2.AddLotSegment(lotPlacedOnGUID, segmentWallObject);
					PathfindingManager.Instance.DirtyObjectLists.AddDirty(segment);
				}
				if (item2.Zone != null)
				{
					ZoneObject zone = item2.Zone;
					instance3.RemoveZoneFromLot(zone);
					zone.LotPlacedOnGUID = lotPlacedOnGUID;
					zone.InstanceID = InstanceIDManager.Get();
					foreach (ZoneWallPlatformObject platform in ((ZoneWallObject)item2.Zone).Platforms)
					{
						platform.InstanceID = InstanceIDManager.Get();
					}
					instance3.AddLotZone(lotPlacedOnGUID, zone, fromLoad: true);
					PathfindingManager.Instance.DirtyObjectLists.AddDirty(zone as ZoneWallObject);
				}
				if (!(item2.Item != null))
				{
					continue;
				}
				ItemObjectRoot item = item2.Item;
				item.LotPlacedOnGUID = lotPlacedOnGUID;
				int num = InstanceIDManager.Get();
				dictionary.Add(item.InstanceID, num);
				instance4.AddLotItem(lotPlacedOnGUID, item);
				if (ItemLocatorManager.Instance.ItemsWithLocators.ContainsKey(item.InstanceID))
				{
					ItemLocatorManager.Instance.ItemsWithLocators.Remove(item.InstanceID);
					ItemLocatorManager.Instance.ItemsWithLocators.Add(num, item);
				}
				if (ItemSlotManager.Instance.ItemsWithSlots.ContainsKey(item.InstanceID))
				{
					ItemSlotManager.Instance.ItemsWithSlots.Remove(item.InstanceID);
					ItemSlotManager.Instance.ItemsWithSlots.Add(num, item);
				}
				item.InstanceID = num;
				if (item.UsageLevels != null && item.UsageLevels.Count > 0)
				{
					lotByGUID.ItemsWithUsageLevel.AddUnique(item);
				}
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
				if (itemByGUID.Tag != null)
				{
					UlongAndGuid[] tag = itemByGUID.Tag;
					foreach (UlongAndGuid ulongAndGuid in tag)
					{
						if (!(ulongAndGuid == 0uL))
						{
							if (lotByGUID.ItemsByTag.ContainsKey(ulongAndGuid))
							{
								lotByGUID.ItemsByTag[ulongAndGuid].AddUnique(item);
								continue;
							}
							lotByGUID.ItemsByTag.Add(ulongAndGuid, new List<ItemObjectRoot> { item });
						}
					}
				}
				if (item.ItemRopeAInstanceID > 0 && item.ItemRopeBInstanceID > 0)
				{
					list.Add(item);
				}
				if (item.GetChildren<ItemObjectPlacementSlot>().Count > 0)
				{
					list3.AddUnique(item);
				}
				if (item.GetChildren<ItemObjectChairSlot>().Count > 0)
				{
					list2.AddUnique(item);
				}
				instance4.DirtyVisibilities.AddUnique(item);
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(item);
			}
			foreach (ItemObjectRoot item3 in list)
			{
				if (dictionary.ContainsKey(item3.ItemRopeAInstanceID))
				{
					item3.ItemRopeAInstanceID = dictionary[item3.ItemRopeAInstanceID];
				}
				if (dictionary.ContainsKey(item3.ItemRopeBInstanceID))
				{
					item3.ItemRopeBInstanceID = dictionary[item3.ItemRopeBInstanceID];
				}
			}
			foreach (ItemObjectRoot item4 in list3)
			{
				foreach (ItemObjectPlacementSlot child in item4.GetChildren<ItemObjectPlacementSlot>())
				{
					lotByGUID.ItemPlacementSlots.AddUnique(child);
					if (child.ItemOnInstanceID != -1 && dictionary.ContainsKey(child.ItemOnInstanceID))
					{
						child.ItemOnInstanceID = dictionary[child.ItemOnInstanceID];
					}
				}
			}
			foreach (ItemObjectRoot item5 in list2)
			{
				foreach (ItemObjectChairSlot child2 in item5.GetChildren<ItemObjectChairSlot>())
				{
					lotByGUID.ItemChairSlots.AddUnique(child2);
					if (child2.ItemInSlotInstanceID != -1 && dictionary.ContainsKey(child2.ItemInSlotInstanceID))
					{
						child2.ItemInSlotInstanceID = dictionary[child2.ItemInSlotInstanceID];
					}
				}
			}
			AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(player.LotInMovement);
			assetLot.LotItems.Clear();
			assetLot.ItemsWithUsageLevel.Clear();
			assetLot.ItemsByTag.Clear();
			assetLot.ItemInstanceOnFire.Clear();
			assetLot.ItemPlacementSlots.Clear();
			assetLot.ItemChairSlots.Clear();
			if (lotByGUID.PremadeLoadedGUID == 0L)
			{
				lotByGUID.PremadeLoadedGUID = assetLot.GUID;
			}
			else
			{
				lotByGUID.MultiplePremadesLoaded = true;
			}
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotByGUID.GUID);
			instance3.RemoveLotZone(player.LotInMovement);
			instance2.RemoveLotSegment(player.LotInMovement);
			instance.RemoveLotNode(player.LotInMovement);
			HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Remove(player.LotInMovement);
			BuildModeRefreshManager.IsClusterStateRefreshed = false;
			BuildModeRefreshManager.IsZoneStateRefreshed = false;
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
			BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
			UndoRedoManager.Instance.CleanupActionsBetweenIDs(message.PlayerIndex, player.InitialMoveLotData.FirstID, player.InitialMoveLotData.LastID + 1);
			UndoRedoManager.Instance.AddAction(new AddPremadeLotAction
			{
				LotInMovement = new List<ObjectToMove>(player.InitialMoveLotData.LotInMovement),
				LotGUID = lotPlacedOnGUID,
				ActionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex),
				MoneyChange = ((player.InitialMoveLotData.Cost > 0) ? (-player.InitialMoveLotData.Cost) : 0)
			}, player.PlayerIndex);
		}
		TerrainManager.Instance.UpdateLotTerrain(lotPlacedOnGUID);
		if (player.ItemSelected != null)
		{
			ItemManager.Instance.DestroyItem(player.ItemSelected);
		}
		player.ItemSelected = null;
		player.InitialMoveLotData = null;
		player.LotInMovement = 0uL;
		player.FirstSegmentForGrid = null;
		player.LotInMovementList.Clear();
		UI.Get<UISelected>(player.PlayerIndex).Hide();
	}
}
