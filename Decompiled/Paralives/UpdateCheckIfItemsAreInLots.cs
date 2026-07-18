using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCheckIfItemsAreInLots : ParaSystemBase
{
	private List<ulong> _ownedLots = new List<ulong>();

	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInPlacement == null && player.ItemInRotation == null && player.ItemInResize == null && player.ItemInScale == null)
		{
			return;
		}
		_ownedLots.Clear();
		if (player.IsEditingTown)
		{
			foreach (AssetLot lot in LotManager.Instance.Lots)
			{
				_ownedLots.Add(lot.GUID);
			}
		}
		else if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
			{
				_ownedLots.Add(ownedLot);
			}
		}
		if (player.ItemInPlacement != null)
		{
			if (player.ItemInPlacement.Item.IsWallItem && player.ItemInPlacement.LastColliderType == ColliderType.Wall && player.ItemInPlacement.LastCollidedObject != null && player.ItemInPlacement.LastCollidedObject.GetComponent<SegmentWallSectionObject>() != null)
			{
				ItemObjectRoot item = player.ItemInPlacement.Item;
				SegmentWallObject wall = player.ItemInPlacement.LastCollidedObject.GetComponent<SegmentWallSectionObject>().Wall;
				if (item.IsPositionIllegal)
				{
					foreach (ItemMeshReference child in item.GetChildren<ItemMeshReference>())
					{
						ItemManager.Instance.DirtyMaterials.AddUnique(child);
					}
				}
				item.IsPositionIllegal = false;
				item.LotPlacedOnGUID = wall.LotPlacedOnGUID;
			}
			else
			{
				CheckIfItemIsInLot(player.ItemInPlacement.Item, player);
			}
		}
		if (player.ItemInRotation != null && (!player.ItemInRotation.Item.IsWallItem || player.ItemInRotation.ColliderTypeOnStartRotation != ColliderType.Wall))
		{
			CheckIfItemIsInLot(player.ItemInRotation.Item, player);
		}
		if (player.ItemInResize != null)
		{
			CheckIfItemIsInLot(player.ItemInResize.Item, player);
		}
		if (player.ItemInScale != null)
		{
			CheckIfItemIsInLot(player.ItemInScale.Item, player);
		}
	}

	private void CheckIfItemIsInLot(ItemObjectRoot item, Player player)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		item.PreviousLotPlacedOnGUID = ((item.LotPlacedOnGUID == 0L) ? item.PreviousLotPlacedOnGUID : item.LotPlacedOnGUID);
		bool flag = false;
		ulong num = 0uL;
		if (item.IsWallItem && item.WallSectionPlacedOn != null)
		{
			num = item.WallSectionPlacedOn.Wall.LotPlacedOnGUID;
			flag = _ownedLots.Contains(num);
		}
		else
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
			ItemCubeTransform cubeTransform = item.CubeTransform;
			List<Vector3> itemPoints = cubeTransform.GetItemPoints(item.transform.rotation);
			item.LotPlacedOnGUID = 0uL;
			foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
			{
				if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
				{
					continue;
				}
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				if (!_ownedLots.Contains(lotPerimeterZoneObject.RealLotGUID))
				{
					continue;
				}
				List<Vector3> points = lotPerimeterZoneObject.GetPoints();
				if (MathService.PointCollectionContainsPoint(points, cubeTransform.LocalPosition))
				{
					bool flag2 = false;
					if (!itemByGUID.OnlyCheckPivotAndNotBoundsForPlacement())
					{
						flag2 = MathService.SquareIntersectsWithZone(itemPoints, points);
					}
					if (!flag2)
					{
						num = lotPerimeterZoneObject.RealLotGUID;
					}
					flag = flag || !flag2;
				}
			}
		}
		if (item.IsPositionIllegal != !flag)
		{
			foreach (ItemMeshReference child in item.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
		item.IsPositionIllegal = !flag;
		if (!item.IsPositionIllegal)
		{
			item.LotPlacedOnGUID = num;
		}
		if (item.IsPositionIllegal && InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			item.LotPlacedOnGUID = item.PreviousLotPlacedOnGUID;
		}
		if (!flag && PlayerManager.Instance.Players[0].IsEditingTown)
		{
			item.LotPlacedOnGUID = TownManager.Instance.CurrentTown.TownLotGUID;
			item.IsPositionIllegal = false;
		}
	}
}
