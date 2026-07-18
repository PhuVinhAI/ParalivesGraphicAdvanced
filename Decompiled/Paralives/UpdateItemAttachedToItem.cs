using System.Collections.Generic;
using UnityEngine;

public class UpdateItemAttachedToItem : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		foreach (ItemObjectRoot item in instance.DirtyItemAttachedToItem)
		{
			if (item.ItemAttachedTo == null || !item.ItemAttachedTo.gameObject.activeInHierarchy)
			{
				SystemManager.Instance.RegisterMessage(new MessageDeleteItem
				{
					CombineWithLastUndoRedo = true,
					PlayerIndex = 0,
					ItemToDelete = item
				});
				continue;
			}
			Dictionary<ulong, ItemObjectChairSlot> itemChairSlots = item.ItemAttachedTo.ItemChairSlots;
			if (itemChairSlots.ContainsKey(item.ChairSlotPlacedOn) && !(itemChairSlots[item.ChairSlotPlacedOn] == null) && itemChairSlots[item.ChairSlotPlacedOn].isActiveAndEnabled && itemChairSlots[item.ChairSlotPlacedOn].ItemInSlotInstanceID == item.InstanceID)
			{
				Transform transform = itemChairSlots[item.ChairSlotPlacedOn].transform;
				item.transform.position = transform.position;
				item.CubeTransform.LocalPosition = item.transform.position;
				item.transform.rotation = transform.rotation;
				item.CubeTransform.LocalRotation = transform.transform.eulerAngles;
				LerpBasedOnState componentInChildren = item.GetComponentInChildren<LerpBasedOnState>();
				if ((bool)componentInChildren)
				{
					componentInChildren.RefreshDefaultPosition();
				}
				item.Layer = item.ItemAttachedTo.Layer;
				ItemManager.UpdateItemInvisibleBecauses(PlayerManager.Instance.Players[0], item);
			}
		}
		instance.DirtyItemAttachedToItem.Clear();
		for (int num = instance.DirtyItemAttachedToItemWaitForFrames.Count - 1; num >= 0; num--)
		{
			ItemWithFrameCounter itemWithFrameCounter = instance.DirtyItemAttachedToItemWaitForFrames[num];
			if (--itemWithFrameCounter.FramesToWait <= 0)
			{
				instance.DirtyItemAttachedToItem.AddUnique(itemWithFrameCounter.Root);
				instance.DirtyItemAttachedToItemWaitForFrames.Remove(itemWithFrameCounter);
			}
		}
	}
}
