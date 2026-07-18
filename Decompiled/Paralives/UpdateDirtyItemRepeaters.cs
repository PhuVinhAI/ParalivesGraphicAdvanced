using System;
using System.Collections.Generic;
using UnityEngine;

public class UpdateDirtyItemRepeaters : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemCubeTransform dirtySize in ItemManager.Instance.DirtySizes)
		{
			if (!(dirtySize == null))
			{
				ItemObjectRepeater component = dirtySize.GetComponent<ItemObjectRepeater>();
				if (component != null)
				{
					ItemManager.Instance.DirtyRepeaters.AddUnique(component);
				}
			}
		}
		foreach (ItemObjectRepeater dirtyRepeater in ItemManager.Instance.DirtyRepeaters)
		{
			if (dirtyRepeater == null)
			{
				continue;
			}
			ItemObjectRoot root = dirtyRepeater.Item.Root;
			GameObject objectToRepeat = dirtyRepeater.GetObjectToRepeat();
			if (objectToRepeat == null || dirtyRepeater.ObjectToRepeat == 0L)
			{
				if (objectToRepeat != null)
				{
					objectToRepeat.SetActive(value: true);
				}
				dirtyRepeater.ClearRepeatedItems();
				root.ClearCachedLists();
				continue;
			}
			objectToRepeat.SetActive(value: false);
			ItemCubeTransform component2 = dirtyRepeater.GetComponent<ItemCubeTransform>();
			_ = dirtyRepeater.transform.rotation;
			Vector3 vector = component2.FinalSize - dirtyRepeater.PaddingMin - dirtyRepeater.PaddingMax;
			if (!dirtyRepeater.HasSizeChanged(vector))
			{
				continue;
			}
			ItemManager instance = ItemManager.Instance;
			Vector3 repeats = new Vector3(Mathf.FloorToInt(vector.x / dirtyRepeater.RepeatingSize.x), Mathf.FloorToInt(vector.y / dirtyRepeater.RepeatingSize.y), Mathf.FloorToInt(vector.z / dirtyRepeater.RepeatingSize.z));
			Vector3 parentHalfSize = vector * 0.5f;
			float num = 0f;
			if (dirtyRepeater.RepeatingPositioning == RepeatingPositioning.Circular)
			{
				_ = dirtyRepeater.Item.Root.GetChildItemObject(dirtyRepeater.ObjectToRepeat).CubeTransform;
				num = (float)Math.PI * 2f * parentHalfSize.x / (2f * dirtyRepeater.RepeatingSize.z + dirtyRepeater.RepeatingSize.x);
				num = Mathf.CeilToInt(num);
				repeats = new Vector3(num, 0f, 0f);
			}
			List<GameObject> repeatedObjects = dirtyRepeater.GetRepeatedObjects();
			bool flag = dirtyRepeater.HasRepeatsChanged(repeats);
			if (flag)
			{
				root.ResetNbSlots(dirtyRepeater.Item.GUID);
				root.ResetNbChairSlots(dirtyRepeater.Item.GUID);
				root.ResetNbPlacementSlots(dirtyRepeater.Item.GUID);
				root.ClearCachedLists();
				dirtyRepeater.ClearRepeatedItems();
			}
			if (dirtyRepeater.RepeatingSize.x <= 0f)
			{
				repeats.x = 1f;
			}
			if (dirtyRepeater.RepeatingSize.y <= 0f)
			{
				repeats.y = 1f;
			}
			if (dirtyRepeater.RepeatingSize.z <= 0f)
			{
				repeats.z = 1f;
			}
			Transform transform = objectToRepeat.transform;
			ItemCubeTransform component3 = objectToRepeat.GetComponent<ItemCubeTransform>();
			if (instance.DirtyCubeTransforms.Contains(component3))
			{
				transform.localPosition = component3.LocalPosition;
				instance.DirtyCubeTransforms.Remove(component3);
			}
			if (dirtyRepeater.RepeatingPositioning == RepeatingPositioning.Circular)
			{
				ItemCubeTransform cubeTransform = dirtyRepeater.Item.Root.GetChildItemObject(dirtyRepeater.ObjectToRepeat).CubeTransform;
				float num2 = 360f / Mathf.Clamp(num, 0f, 360f);
				int num3 = 0;
				for (float num4 = 0f; num4 < 360f; num4 += num2)
				{
					Vector3 vector2 = new Vector3(Mathf.Sin((num4 + dirtyRepeater.RepeatingAngleOffset) * ((float)Math.PI / 180f)), 0f, Mathf.Cos((num4 + dirtyRepeater.RepeatingAngleOffset) * ((float)Math.PI / 180f))) * dirtyRepeater.AnchorToRadius;
					vector2.y = cubeTransform.LocalPosition.y;
					Vector3 vector3 = new Vector3(0f, num4 + dirtyRepeater.PointingAngleOffset + dirtyRepeater.RepeatingAngleOffset, 0f);
					Vector3 vector4 = Quaternion.Euler(vector3) * (dirtyRepeater.CircularPadding / (dirtyRepeater.AffectedByParentScale ? 1f : root.CubeTransform.LocalScale.x));
					vector2 += vector4;
					if (!flag)
					{
						ItemCubeTransform cubeTransform2 = repeatedObjects[num3].GetComponent<ItemObject>().CubeTransform;
						cubeTransform2.LocalRotation = vector3;
						cubeTransform2.LocalPosition = vector2;
						if (!dirtyRepeater.AffectedByParentScale)
						{
							cubeTransform2.LocalScale = new Vector3(cubeTransform.LocalScale.x / root.CubeTransform.LocalScale.x, cubeTransform.LocalScale.y / root.CubeTransform.LocalScale.y, cubeTransform.LocalScale.z / root.CubeTransform.LocalScale.z);
						}
						instance.DirtyCubeTransforms.AddUnique(cubeTransform2);
						num3++;
					}
					else
					{
						CreateRepeatedObject(objectToRepeat, dirtyRepeater, root, transform, vector2, vector3, instance, Mathf.RoundToInt(num4), 0, 0);
					}
				}
				continue;
			}
			int num5 = 0;
			Vector3 localPosition = transform.localPosition;
			for (int i = 0; (float)i < repeats.x; i++)
			{
				for (int j = 0; (float)j < repeats.y; j++)
				{
					for (int k = 0; (float)k < repeats.z; k++)
					{
						(float, float, float) positions = GetPositions(localPosition, dirtyRepeater, parentHalfSize, vector, repeats, i, j, k);
						float item = positions.Item1;
						float item2 = positions.Item2;
						float item3 = positions.Item3;
						Vector3 vector5 = new Vector3(item, item2, item3);
						if (!flag)
						{
							ItemCubeTransform cubeTransform3 = repeatedObjects[num5].GetComponent<ItemObject>().CubeTransform;
							cubeTransform3.LocalPosition = vector5;
							instance.DirtyCubeTransforms.AddUnique(cubeTransform3);
							num5++;
						}
						else
						{
							CreateRepeatedObject(objectToRepeat, dirtyRepeater, root, transform, vector5, objectToRepeat.transform.eulerAngles, instance, i, j, k);
						}
					}
				}
			}
		}
		ItemManager.Instance.DirtyRepeaters.Clear();
	}

	private (float, float, float) GetPositions(Vector3 position, ItemObjectRepeater repeater, Vector3 parentHalfSize, Vector3 repeaterSize, Vector3 repeats, int x, int y, int z)
	{
		float num = position.x;
		float num2 = position.y;
		float num3 = position.z;
		if (repeater.RepeatingPositioning == RepeatingPositioning.Popping)
		{
			if (repeater.RepeatingSize.x > 0f)
			{
				num += 0f - parentHalfSize.x + (repeater.PaddingMin.x - repeater.PaddingMax.x) * 0.5f + (float)x * repeater.RepeatingSize.x + repeater.RepeatingSize.x * 0.5f;
			}
			if (repeater.RepeatingSize.y > 0f)
			{
				num2 += 0f - parentHalfSize.y + repeater.PaddingMin.y * 0.5f + (float)y * repeater.RepeatingSize.y + repeater.RepeatingSize.y * 0.5f;
			}
			if (repeater.RepeatingSize.z > 0f)
			{
				num3 += 0f - parentHalfSize.z + repeater.PaddingMin.z * 0.5f + (float)z * repeater.RepeatingSize.z + repeater.RepeatingSize.z * 0.5f;
			}
		}
		if (repeater.RepeatingPositioning == RepeatingPositioning.Anchored)
		{
			if (repeater.RepeatingSize.x > 0f)
			{
				num += 0f - parentHalfSize.x + (float)x * (repeaterSize.x / repeats.x) + (1f - repeater.Anchor.x) * (repeaterSize.x / repeats.x);
			}
			if (repeater.RepeatingSize.y > 0f)
			{
				num2 += 0f - parentHalfSize.y + (float)y * (repeaterSize.y / repeats.y) + (1f - repeater.Anchor.y) * (repeaterSize.y / repeats.y);
			}
			if (repeater.RepeatingSize.z > 0f)
			{
				num3 += 0f - parentHalfSize.z + (float)z * (repeaterSize.z / repeats.z) + (1f - repeater.Anchor.z) * (repeaterSize.z / repeats.z);
			}
		}
		return (num, num2, num3);
	}

	private void CreateRepeatedObject(GameObject objectToRepeat, ItemObjectRepeater repeater, ItemObjectRoot root, Transform objectTransform, Vector3 newPosition, Vector3 newRotation, ItemManager itemManager, int x, int y, int z)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(objectToRepeat);
		repeater.AddRepeatedObject(gameObject);
		gameObject.transform.SetParent(objectTransform.parent);
		gameObject.SetActive(value: true);
		gameObject.name = objectToRepeat.name + "_" + x + "_" + y + "_" + z;
		ItemObject component = gameObject.GetComponent<ItemObject>();
		gameObject.AddComponent<ItemRepeated>().ParentRepeatedObject = component;
		component.Root = root;
		component.CubeTransform = component.GetComponent<ItemCubeTransform>();
		component.CubeTransform.LocalPosition = newPosition;
		if (repeater.RepeatingPositioning == RepeatingPositioning.Circular)
		{
			component.CubeTransform.LocalRotation = newRotation;
		}
		if (!repeater.AffectedByParentScale)
		{
			component.CubeTransform.LocalScale = new Vector3(objectToRepeat.transform.localScale.x / root.CubeTransform.LocalScale.x, objectToRepeat.transform.localScale.y / root.CubeTransform.LocalScale.y, objectToRepeat.transform.localScale.z / root.CubeTransform.LocalScale.z);
		}
		ItemObjectComponent[] componentsInChildren = component.GetComponentsInChildren<ItemObjectComponent>();
		foreach (ItemObjectComponent obj in componentsInChildren)
		{
			obj.Item = obj.GetComponent<ItemObject>();
			obj.Item.Root = root;
			obj.Item.CubeTransform = component.CubeTransform;
			if (obj is ItemCubeTransform item)
			{
				itemManager.DirtyCubeTransforms.AddUnique(item);
				itemManager.DirtySizes.AddUnique(item);
			}
			if (obj is ItemMeshReference itemMeshReference)
			{
				itemManager.DirtyMeshes.AddUnique(itemMeshReference);
				if (itemMeshReference.GetComponent<ItemObjectMirror>() == null && itemMeshReference.GetComponent<ItemObjectPicture>() == null)
				{
					itemManager.DirtyMaterials.AddUnique(itemMeshReference);
				}
			}
			if (obj is ItemObjectText item2)
			{
				itemManager.DirtyTexts.AddUnique(item2);
			}
			if (obj is ItemObjectPicture item3)
			{
				itemManager.DirtyPictures.AddUnique(item3);
			}
			if (obj is ItemObjectSlot itemObjectSlot)
			{
				itemObjectSlot.GUID = root.GetSlotGUID(repeater.Item.GUID);
				root.IncrementNbSlots(repeater.Item.GUID);
			}
			if (obj is ItemObjectPlacementSlot itemObjectPlacementSlot)
			{
				itemObjectPlacementSlot.GUID = root.GetPlacementSlotGUID(repeater.Item.GUID);
				root.IncrementNbPlacementSlots(repeater.Item.GUID);
				if (AssetManager.Instance.GetAsset(root.LotPlacedOnGUID) is AssetLot assetLot)
				{
					assetLot.ItemPlacementSlots.AddUnique(itemObjectPlacementSlot);
				}
				itemObjectPlacementSlot.ItemOnInstanceID = root.GetPlacementSlotAssignedInstanceID(repeater.Item.GUID, itemObjectPlacementSlot.GUID);
				itemObjectPlacementSlot.RepeaterGUID = repeater.Item.GUID;
			}
			if (obj is ItemObjectChairSlot itemObjectChairSlot)
			{
				itemObjectChairSlot.GUID = root.GetChairSlotGUID(repeater.Item.GUID);
				root.IncrementNbChairSlots(repeater.Item.GUID);
				if (AssetManager.Instance.GetAsset(root.LotPlacedOnGUID) is AssetLot assetLot2)
				{
					assetLot2.ItemChairSlots.AddUnique(itemObjectChairSlot);
				}
				itemObjectChairSlot.ItemInSlotInstanceID = root.GetChairSlotAssignedInstanceID(repeater.Item.GUID, itemObjectChairSlot.GUID);
				itemObjectChairSlot.RepeaterGUID = repeater.Item.GUID;
			}
			if (obj is ItemObjectNavMeshLink itemObjectNavMeshLink)
			{
				itemObjectNavMeshLink.SetDirty();
			}
		}
	}
}
