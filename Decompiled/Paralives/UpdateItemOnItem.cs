using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class UpdateItemOnItem : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		foreach (ItemObjectRoot item4 in instance.ItemOnItemInitialize)
		{
			if (!(item4 == null))
			{
				ItemObjectRoot itemPlacedOn = item4.ItemPlacedOn;
				Vector3 localPosition = itemPlacedOn.transform.localPosition;
				Quaternion localRotation = itemPlacedOn.transform.localRotation;
				Vector3 finalSize = itemPlacedOn.CubeTransform.FinalSize;
				item4.PlacedOnData = new ItemObjectPlacedOn
				{
					Offset = item4.CubeTransform.LocalPosition - localPosition,
					RotationDifference = math.mul(math.inverse(localRotation), item4.transform.localRotation),
					InitialRotation = localRotation,
					OriginalSize = finalSize.y
				};
			}
		}
		instance.ItemOnItemInitialize.Clear();
		Player player = PlayerManager.Instance.Players[0];
		foreach (ItemObjectRoot item5 in instance.DirtyItemOnItem)
		{
			if (item5.ItemPlacedOn == null || !item5.ItemPlacedOn.gameObject.activeInHierarchy)
			{
				SystemManager.Instance.RegisterMessage(new MessageDeleteItem
				{
					CombineWithLastUndoRedo = true,
					PlayerIndex = 0,
					ItemToDelete = item5
				});
			}
			else if (item5.PlacedOnData == null)
			{
				instance.ItemOnItemInitialize.Add(item5);
			}
			else if (item5.PlacementSlotPlacedOn != 0L)
			{
				Dictionary<ulong, ItemObjectPlacementSlot> itemPlacementSlots = item5.ItemPlacedOn.ItemPlacementSlots;
				if (!itemPlacementSlots.ContainsKey(item5.PlacementSlotPlacedOn) || itemPlacementSlots[item5.PlacementSlotPlacedOn] == null || !itemPlacementSlots[item5.PlacementSlotPlacedOn].isActiveAndEnabled || itemPlacementSlots[item5.PlacementSlotPlacedOn].ItemOnInstanceID != item5.InstanceID)
				{
					continue;
				}
				if (itemPlacementSlots[item5.PlacementSlotPlacedOn] == null)
				{
					item5.PlacementSlotPlacedOn = 0uL;
					item5.ItemPlacedOn.ItemsOnThis.Remove(item5);
					item5.ItemPlacedOn = null;
					SystemManager.Instance.RegisterMessage(new MessageDeleteItem
					{
						CombineWithLastUndoRedo = true,
						PlayerIndex = 0,
						ItemToDelete = item5
					});
					continue;
				}
				item5.ItemPlacedOn.ItemPlacementSlots[item5.PlacementSlotPlacedOn].UpdateItemTransformOnSlot(item5);
				ItemCubeTransform cubeTransform = item5.CubeTransform;
				ItemObjectPlacedOn placedOnData = item5.PlacedOnData;
				Quaternion localRotation2 = item5.ItemPlacedOn.transform.localRotation;
				item5.Layer = item5.ItemPlacedOn.Layer;
				ItemManager.UpdateItemInvisibleBecauses(player, item5);
				foreach (ItemObjectRoot itemsOnThi in item5.ItemsOnThis)
				{
					_ = itemsOnThi;
					UpdateItem(player, item5, item5.ItemPlacedOn, cubeTransform, placedOnData, placedOnData.RotationDifference * localRotation2);
				}
			}
			else
			{
				Quaternion localRotation3 = item5.ItemPlacedOn.transform.localRotation;
				ItemCubeTransform cubeTransform2 = item5.CubeTransform;
				ItemObjectPlacedOn placedOnData2 = item5.PlacedOnData;
				_ = item5.transform.localRotation;
				UpdateItem(player, item5, item5.ItemPlacedOn, cubeTransform2, placedOnData2, placedOnData2.RotationDifference * localRotation3);
			}
		}
		instance.DirtyItemOnItem.Clear();
		foreach (ItemObjectRoot checkItemOnItemSize in instance.CheckItemOnItemSizes)
		{
			Transform transform = checkItemOnItemSize.transform;
			Vector3 vector = transform.up * 0.1f;
			(float3, float3, ColliderType, GameObject[] gameObjects) tuple = RaycastSystem.CastAll(transform.localPosition + vector, -vector, 0.2f, includeTerrain: false, includeFloor: false, includeWalls: false);
			ColliderType item = tuple.Item3;
			GameObject[] item2 = tuple.gameObjects;
			bool flag = false;
			if (item == ColliderType.Object)
			{
				GameObject[] array = item2;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].GetComponent<ItemObjectRoot>() == checkItemOnItemSize.ItemPlacedOn)
					{
						flag = true;
					}
				}
			}
			bool isPositionIllegal = checkItemOnItemSize.IsPositionIllegal;
			if (flag)
			{
				checkItemOnItemSize.IsPositionIllegal = false;
			}
			else
			{
				checkItemOnItemSize.IsPositionIllegal = true;
			}
			if (checkItemOnItemSize.IsPositionIllegal == isPositionIllegal)
			{
				continue;
			}
			foreach (ItemMeshReference child in checkItemOnItemSize.GetChildren<ItemMeshReference>())
			{
				instance.DirtyMaterials.AddUnique(child);
			}
		}
		for (int num = instance.DirtyItemOnItemToItemWaitForFrames.Count - 1; num >= 0; num--)
		{
			ItemWithFrameCounter itemWithFrameCounter = instance.DirtyItemOnItemToItemWaitForFrames[num];
			if (--itemWithFrameCounter.FramesToWait <= 0)
			{
				instance.DirtyItemOnItem.AddUnique(itemWithFrameCounter.Root);
				instance.DirtyItemOnItemToItemWaitForFrames.Remove(itemWithFrameCounter);
			}
		}
	}

	private void UpdateItem(Player player, ItemObjectRoot item, ItemObjectRoot itemPlacedOn, ItemCubeTransform cubeTransform, ItemObjectPlacedOn data, Quaternion newRotation)
	{
		Vector3 localPosition = itemPlacedOn.transform.localPosition;
		Vector3 finalSize = itemPlacedOn.CubeTransform.FinalSize;
		Quaternion localRotation = itemPlacedOn.transform.localRotation;
		item.transform.rotation = Quaternion.Euler(item.transform.eulerAngles.x, newRotation.eulerAngles.y, item.transform.eulerAngles.z);
		Vector3 vector = MathService.RotatePointAroundPivot(data.Offset, float3.zero, math.mul(localRotation, math.inverse(data.InitialRotation)));
		cubeTransform.LocalPosition = localPosition + vector + new Vector3(0f, finalSize.y - data.OriginalSize, 0f) / 2f;
		item.transform.localPosition = CubeTransformService.GetAnchoredLocalPosition(item.Item, cubeTransform);
		item.Layer = itemPlacedOn.Layer;
		ItemManager.UpdateItemInvisibleBecauses(player, item);
		foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
		{
			if (itemsOnThi == item)
			{
				if (Application.isEditor)
				{
					Debug.LogError("Item " + item?.name + " is somehow on itself, continuing to avoid infinite loop...");
				}
			}
			else
			{
				UpdateItem(player, itemsOnThi, item, itemsOnThi.CubeTransform, itemsOnThi.PlacedOnData, newRotation * itemsOnThi.PlacedOnData.RotationDifference);
			}
		}
	}
}
