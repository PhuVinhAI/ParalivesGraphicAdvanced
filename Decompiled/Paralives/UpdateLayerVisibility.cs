using System.Collections.Generic;

public class UpdateLayerVisibility : ParaSystemBase
{
	private List<ItemObjectRoot> _itemsToUpdate = new List<ItemObjectRoot>();

	private List<SegmentObject> _segmentsToUpdate = new List<SegmentObject>();

	private List<ZoneObject> _zonesToUpdate = new List<ZoneObject>();

	public override void Update()
	{
		if (BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed)
		{
			return;
		}
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = true;
		BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
		Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
		if ((player.ItemInPlacement != null && player.ItemInPlacement.Item.IsLotMovementItem) || (player.ItemSelected != null && player.ItemSelected.IsLotMovementItem))
		{
			return;
		}
		_itemsToUpdate.Clear();
		_segmentsToUpdate.Clear();
		_zonesToUpdate.Clear();
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			if (lot.LoadingFromImpostor || !(lot.ImpostorObject != null))
			{
				if (lot.ReplacedByImpostor)
				{
					lot.ReplacedByImpostor = false;
					continue;
				}
				_itemsToUpdate.AddRange(lot.LotItems);
				_segmentsToUpdate.AddRange(SegmentManager.Instance.GetLotSegments(lot.GUID));
				_zonesToUpdate.AddRange(ZoneManager.Instance.GetLotZones(lot.GUID));
			}
		}
		ItemManager.Instance.DirtyVisibilities.Clear();
		foreach (ItemObjectRoot item4 in _itemsToUpdate)
		{
			if (BuildModeRefreshManager.ShouldSetLoadingFalse)
			{
				item4.InvisibleBecauseOfLotLoading = false;
			}
			ItemManager.UpdateItemInvisibleBecauses(player, item4);
		}
		SegmentManager.Instance.DirtyVisibilities.Clear();
		foreach (SegmentObject item5 in _segmentsToUpdate)
		{
			if (BuildModeRefreshManager.ShouldSetLoadingFalse)
			{
				item5.InvisibleBecauseOfLotLoading = false;
			}
			int layer = item5.Layer;
			if (layer == -1 || (player.SegmentInPlacement != null && player.SegmentInPlacement == item5))
			{
				continue;
			}
			int lotLayer = player.GetLotLayer(item5.LotPlacedOnGUID);
			var (flag, flag2) = GetVisibilityStatus(layer, lotLayer);
			if (flag)
			{
				item5.InvisibleBecauseOfLayers = false;
			}
			else
			{
				if (player.SegmentSelected == item5)
				{
					player.SegmentSelected = null;
				}
				item5.InvisibleBecauseOfLayers = true;
			}
			if (flag2)
			{
				item5.InvisibleBecauseOfWallMode = false;
				item5.InvisibleBecauseOfCamera = false;
			}
			SegmentManager.Instance.DirtyVisibilities.Add(item5);
		}
		if (BuildModeRefreshManager.ShouldRefreshAllZonesForHouseholdChange)
		{
			foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
			{
				allZone.CeilingInvisibleBecauseOfLayers = false;
				ZoneManager.Instance.DirtyVisibilities.AddUnique(allZone);
			}
			BuildModeRefreshManager.ShouldRefreshAllZonesForHouseholdChange = false;
		}
		ZoneManager.Instance.DirtyVisibilities.Clear();
		foreach (ZoneObject item6 in _zonesToUpdate)
		{
			if (BuildModeRefreshManager.ShouldSetLoadingFalse)
			{
				item6.CeilingInvisibleBecauseOfLotLoading = false;
				item6.InvisibleBecauseOfLotLoading = false;
			}
			int layer2 = item6.Layer;
			int lotLayer2 = player.GetLotLayer(item6.LotPlacedOnGUID);
			int layer3 = item6.Layer + 1;
			(bool isVisible, bool isBelow) visibilityStatus = GetVisibilityStatus(layer2, lotLayer2);
			bool item = visibilityStatus.isVisible;
			bool item2 = visibilityStatus.isBelow;
			bool item3 = GetVisibilityStatus(layer3, lotLayer2).isVisible;
			item6.CeilingInvisibleBecauseOfLayers = !item3;
			if (item)
			{
				item6.InvisibleBecauseOfLayers = false;
			}
			else
			{
				if (player.PlatformSelected != null && player.PlatformSelected.WallZone == item6)
				{
					player.PlatformSelected = null;
				}
				item6.InvisibleBecauseOfLayers = true;
			}
			if (item2)
			{
				item6.InvisibleBecauseOfWallMode = false;
				item6.InvisibleBecauseOfCamera = false;
			}
			ZoneManager.Instance.DirtyVisibilities.Add(item6);
		}
		if (BuildModeRefreshManager.LoadingImpostorSteps > 0)
		{
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		}
		else
		{
			BuildModeRefreshManager.ShouldSetLoadingFalse = false;
		}
	}

	private (bool isVisible, bool isBelow) GetVisibilityStatus(int layer, int currentLayer)
	{
		bool item = layer <= currentLayer;
		bool item2 = layer < currentLayer;
		return (isVisible: item, isBelow: item2);
	}
}
