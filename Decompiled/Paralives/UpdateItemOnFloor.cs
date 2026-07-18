using UnityEngine;

public class UpdateItemOnFloor : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		if (ItemManager.Instance.ItemOnFloorInitialize.Count + ItemManager.Instance.ItemOnFloorInitializeNextFrame.Count == 0)
		{
			foreach (ItemObjectRoot item in ItemManager.Instance.DirtyCheckIfItemStillOnFloor)
			{
				CheckIfItemIsStillOnFloor(item);
			}
			ItemManager.Instance.DirtyCheckIfItemStillOnFloor.Clear();
		}
		foreach (ItemObjectRoot item2 in instance.ItemOnFloorInitialize)
		{
			if (item2 == null)
			{
				continue;
			}
			ZoneWallPlatformObject floorPlacedOn = item2.FloorPlacedOn;
			if (!(floorPlacedOn == null))
			{
				ZoneWallObject wallZone = floorPlacedOn.WallZone;
				Vector3 vector = new Vector3(wallZone.AveragePosition.x, floorPlacedOn.transform.position.y, wallZone.AveragePosition.z);
				Vector3 localPosition = item2.CubeTransform.LocalPosition;
				if (item2.ItemOffset != null)
				{
					localPosition -= item2.ItemOffset.Offset;
				}
				item2.PlacedOnData = new ItemObjectPlacedOn
				{
					Offset = localPosition - vector
				};
			}
		}
		instance.ItemOnFloorInitialize.Clear();
		foreach (ItemObjectRoot item3 in instance.DirtyItemOnFloor)
		{
			if (item3 == null || item3.IsAnimated)
			{
				continue;
			}
			ZoneWallPlatformObject floorPlacedOn2 = item3.FloorPlacedOn;
			if (floorPlacedOn2 != null && floorPlacedOn2.gameObject.activeInHierarchy && item3.PlacedOnData != null)
			{
				ZoneWallObject wallZone2 = floorPlacedOn2.WallZone;
				Vector3 vector2 = new Vector3(wallZone2.AveragePosition.x, floorPlacedOn2.transform.position.y, wallZone2.AveragePosition.z);
				Vector3 vector3 = Vector3.zero;
				if (item3.ItemOffset != null)
				{
					Vector3 offset = item3.ItemOffset.Offset;
					vector3 = item3.transform.rotation * offset;
				}
				item3.CubeTransform.LocalPosition = vector2 + item3.PlacedOnData.Offset + vector3;
				item3.transform.localPosition = CubeTransformService.GetAnchoredLocalPosition(item3.Item, item3.CubeTransform);
				foreach (ItemObjectRoot itemsOnThi in item3.ItemsOnThis)
				{
					instance.DirtyItemOnItem.Add(itemsOnThi);
				}
				foreach (ItemObjectRoot itemsAttachedToThi in item3.ItemsAttachedToThis)
				{
					ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
				}
			}
			else
			{
				CheckIfItemIsStillOnFloor(item3);
			}
		}
		instance.DirtyItemOnFloor.Clear();
		if (instance.ItemOnFloorInitializeNextFrame.Count <= 0)
		{
			return;
		}
		foreach (ItemObjectRoot item4 in instance.ItemOnFloorInitializeNextFrame)
		{
			instance.ItemOnFloorInitialize.Add(item4);
		}
		instance.ItemOnFloorInitializeNextFrame.Clear();
	}

	private void CheckIfItemIsStillOnFloor(ItemObjectRoot item)
	{
		if (!item.gameObject.activeInHierarchy)
		{
			return;
		}
		item.PlacedOnData = null;
		Vector3 vector = -item.transform.up;
		float distance = 2f;
		Vector3 origin = item.transform.localPosition - vector;
		if (item.ItemOffset != null)
		{
			distance = 2f + item.ItemOffset.Offset.y;
		}
		ZoneManager.Instance.TogglePlatformColliders(withHoles: false, item.LotPlacedOnGUID);
		(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.Cast(origin, vector, distance, includeTerrain: false, includeFloor: true, includeWalls: false, includeObjects: false, includeWidgets: false, includeInvisibleObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: true);
		ColliderType item2 = tuple.type;
		GameObject item3 = tuple.gameObject;
		ZoneManager.Instance.TogglePlatformColliders(withHoles: true, item.LotPlacedOnGUID);
		if (item2 == ColliderType.Floor)
		{
			ZoneWallPlatformObject wallZonePlatform = item3.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
			if (item.FloorPlacedOn != null)
			{
				item.FloorPlacedOn.ItemsOnThis.Remove(item);
			}
			item.FloorPlacedOn = wallZonePlatform;
			wallZonePlatform.ItemsOnThis.AddUnique(item);
			ItemManager.Instance.ItemOnFloorInitialize.AddUnique(item);
		}
		else
		{
			if (!(item != null) || !item.gameObject.activeInHierarchy)
			{
				return;
			}
			bool flag = false;
			if (HouseholdManager.Instance.HasCurrentHousehold && HouseholdManager.Instance.HasAtLeastOneLot)
			{
				foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
				{
					if (currentPlayerHouseholdLot.GUID == item.LotPlacedOnGUID)
					{
						flag = true;
					}
				}
			}
			SystemManager.Instance.RegisterMessage(new MessageDeleteItem
			{
				CombineWithLastUndoRedo = true,
				ItemToDelete = item,
				PlayerIndex = 0,
				GenerateUndoRedo = flag,
				GiveMoney = flag
			});
		}
	}
}
