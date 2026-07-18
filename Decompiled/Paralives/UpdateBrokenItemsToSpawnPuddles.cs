using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateBrokenItemsToSpawnPuddles : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		Dictionary<ItemObjectRoot, float> updateBrokenItemsForPuddles = ItemManager.Instance.UpdateBrokenItemsForPuddles;
		ItemBrokenness itemBrokenness = Settings.Get<ItemBrokenness>();
		foreach (ItemObjectRoot item in new List<ItemObjectRoot>(updateBrokenItemsForPuddles.Keys))
		{
			if (item == null || item.gameObject == null || !item.gameObject.activeInHierarchy || !item.IsBroken)
			{
				updateBrokenItemsForPuddles.Remove(item);
				continue;
			}
			if (updateBrokenItemsForPuddles[item] >= itemBrokenness.PuddleSpawningFrequencyInMinutes)
			{
				updateBrokenItemsForPuddles[item] = 0f;
				SpawnWaterPuddle(itemBrokenness.WaterPuddleItemGUID, item);
			}
			updateBrokenItemsForPuddles[item] += ParaTime.DeltaMinute;
		}
	}

	private ItemObjectRoot SpawnWaterPuddle(ulong puddleItemGUID, ItemObjectRoot originItem)
	{
		ItemManager instance = ItemManager.Instance;
		if (originItem.FloorPlacedOn == null)
		{
			return null;
		}
		Vector3 puddleFinalSize = instance.PuddleFinalSize;
		Vector3 finalSize = originItem.CubeTransform.FinalSize;
		Transform transform = originItem.transform;
		Vector3 vector = transform.localPosition + transform.forward * finalSize.z;
		Vector3 vector2 = transform.localPosition + transform.forward * finalSize.z + puddleFinalSize.x * transform.right;
		Vector3 vector3 = transform.localPosition + transform.forward * finalSize.z + puddleFinalSize.x * -transform.right;
		Vector3[] array = new Vector3[3] { vector, vector2, vector3 };
		int num = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (instance.CheckOverlapBox(originItem, array[i], puddleFinalSize, inSameFloorRequirement: true))
			{
				num = i;
			}
			if (num != -1)
			{
				break;
			}
		}
		if (num == -1)
		{
			return null;
		}
		ItemObjectRoot itemObjectRoot = instance.SpawnItemGeneric(puddleItemGUID, originItem.LotPlacedOnGUID);
		itemObjectRoot.FloorPlacedOn = originItem.FloorPlacedOn;
		itemObjectRoot.Layer = originItem.Layer;
		itemObjectRoot.FloorPlacedOn.ItemsOnThis.Add(itemObjectRoot);
		itemObjectRoot.InstanceID = InstanceIDManager.Get();
		instance.ItemOnFloorInitialize.AddUnique(itemObjectRoot);
		itemObjectRoot.IsAnimated = true;
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(puddleItemGUID);
		Quaternion startingRotation = transform.rotation * Quaternion.Euler(new Vector3(0f, (float)Mathf.RoundToInt(Random.Range(0f, 359f) / 90f) * 90f, 0f));
		AnimationTween tweenByGUID = Settings.Get<AnimationTweens>().GetTweenByGUID(itemByGUID.ItemPlacementTweenOverride);
		instance.AnimatedItems.AddUnique(new ItemAnimation
		{
			Item = itemObjectRoot,
			Tween = tweenByGUID,
			StartingPosition = array[num],
			StartingRotation = startingRotation,
			StartingScale = itemObjectRoot.CubeTransform.LocalScale
		});
		Vector3 localScale = Vector3.one;
		AnimationProperty[] properties = tweenByGUID.Properties;
		foreach (AnimationProperty animationProperty in properties)
		{
			if (animationProperty.IsEase)
			{
				localScale = animationProperty.ScaleStart;
			}
		}
		ItemCubeTransform cubeTransform = itemObjectRoot.CubeTransform;
		Vector3 localPosition = (itemObjectRoot.transform.localPosition = array[num]);
		cubeTransform.LocalPosition = localPosition;
		ItemCubeTransform cubeTransform2 = itemObjectRoot.CubeTransform;
		localPosition = (itemObjectRoot.transform.localEulerAngles = startingRotation.eulerAngles);
		cubeTransform2.LocalRotation = localPosition;
		itemObjectRoot.transform.localScale = localScale;
		instance.DirtyCubeTransforms.Remove(itemObjectRoot.CubeTransform);
		return itemObjectRoot;
	}
}
