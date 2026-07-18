using System.Collections.Generic;
using Setting;

public class AddPremadeLotAction : UndoRedoAction
{
	public List<ObjectToMove> LotInMovement;

	public ulong LotGUID;

	public override void Undo()
	{
		SettingItem(active: false);
	}

	public override void Redo()
	{
		SettingItem(active: true);
	}

	public void SettingItem(bool active)
	{
		foreach (ObjectToMove item3 in LotInMovement)
		{
			item3.Transform.gameObject.SetActive(active);
			if (item3.Node != null)
			{
				NodeManager instance = NodeManager.Instance;
				if (active)
				{
					instance.AllNodes.Add(item3.Node);
					instance.AddLotNode(LotGUID, item3.Node);
				}
				else
				{
					instance.AllNodes.Remove(item3.Node);
					instance.RemoveNodeFromLot(item3.Node);
				}
			}
			if (item3.Segment != null)
			{
				SegmentManager instance2 = SegmentManager.Instance;
				SegmentWallObject segmentWallObject = item3.Segment as SegmentWallObject;
				if (active)
				{
					instance2.AllSegments.Add(segmentWallObject);
					instance2.AddLotSegment(LotGUID, segmentWallObject);
					WallHeightManager.Instance.SetWallHeight(segmentWallObject.LotPlacedOnGUID, segmentWallObject.Cluster, segmentWallObject.Layer, segmentWallObject.Height);
				}
				else
				{
					instance2.AllSegments.Remove(segmentWallObject);
					instance2.RemoveSegmentFromLot(segmentWallObject);
					WallHeightManager.Instance.RemoveWallHeight(segmentWallObject.LotPlacedOnGUID, segmentWallObject.Cluster, segmentWallObject.Layer);
				}
			}
			if (item3.Zone != null)
			{
				ZoneManager instance3 = ZoneManager.Instance;
				ZoneWallObject zoneWallObject = item3.Zone as ZoneWallObject;
				if (active)
				{
					instance3.AllZones.Add(zoneWallObject);
					instance3.AddLotZone(LotGUID, zoneWallObject);
				}
				else
				{
					instance3.AllZones.Remove(item3.Zone);
					instance3.GlobalZones.Remove(item3.Zone);
					instance3.RemoveZoneFromLot(item3.Zone);
				}
			}
			if (!(item3.Item != null))
			{
				continue;
			}
			ItemManager instance4 = ItemManager.Instance;
			ItemObjectRoot item = item3.Item;
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(LotGUID);
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
			if (itemByGUID.Tag != null)
			{
				UlongAndGuid[] tag = itemByGUID.Tag;
				foreach (UlongAndGuid ulongAndGuid in tag)
				{
					if (ulongAndGuid == 0uL)
					{
						continue;
					}
					if (active)
					{
						if (lotByGUID.ItemsByTag.ContainsKey(ulongAndGuid))
						{
							lotByGUID.ItemsByTag[ulongAndGuid].Add(item);
							continue;
						}
						lotByGUID.ItemsByTag.Add(ulongAndGuid, new List<ItemObjectRoot> { item });
					}
					else if (lotByGUID.ItemsByTag.ContainsKey(ulongAndGuid) && lotByGUID.ItemsByTag[ulongAndGuid].Contains(item))
					{
						lotByGUID.ItemsByTag[ulongAndGuid].Remove(item);
					}
				}
			}
			if (active)
			{
				instance4.AllItems.AddUnique(item);
				instance4.AddLotItem(LotGUID, item);
				if (item.UsageLevels != null && item.UsageLevels.Count > 0)
				{
					lotByGUID.ItemsWithUsageLevel.AddUnique(item);
				}
				foreach (ItemMeshReference child in item.GetChildren<ItemMeshReference>())
				{
					instance4.DirtyMaterials.Add(child);
				}
				foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
				{
					instance4.DirtyItemOnItem.Add(itemsOnThi);
				}
				foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
				{
					ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
				}
				PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(item);
				instance4.RefreshItem(item);
			}
			else
			{
				instance4.AllItems.Remove(item);
				instance4.RemoveLotItem(item);
				if (lotByGUID.ItemsWithUsageLevel.Contains(item))
				{
					lotByGUID.ItemsWithUsageLevel.Remove(item);
				}
				ItemLocatorManager.Instance.TryRemovingItem(item);
				ItemSlotManager.Instance.TryRemoveItemFromSlotList(item);
			}
		}
		BuildModeRefreshManager.IsClusterStateRefreshed = false;
		BuildModeRefreshManager.IsZoneStateRefreshed = false;
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(LotGUID);
		TerrainManager.Instance.UpdateLotTerrain(LotGUID);
	}
}
