using Setting;
using UnityEngine;

public class UpdateItemOnTerrain : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		foreach (ItemObjectRoot item3 in instance.ItemOnTerrainInitialize)
		{
			if (!(item3 == null) && !(item3.SegmentSnappedTo != null))
			{
				float num = 0f;
				if (item3.ItemOffset != null)
				{
					num = item3.ItemOffset.Offset.y;
				}
				Transform transform = item3.transform;
				Vector3 up = transform.up;
				RaycastHit item = RaycastSystem.Cast(transform.localPosition - up, up, 1f, includeTerrain: true, includeFloor: false, includeWalls: false, includeObjects: false).hit;
				item3.PlacedOnData = new ItemObjectPlacedOn
				{
					TerrainFrames = 50,
					Offset = new Vector3(0f, item.point.y + num, 0f)
				};
				instance.DirtyItemOnTerrain.Add(item3);
			}
		}
		instance.ItemOnTerrainInitialize.Clear();
		bool flag = true;
		foreach (ItemObjectRoot item4 in instance.DirtyItemOnTerrain)
		{
			if (item4 == null || item4.IsAnimated)
			{
				continue;
			}
			Transform transform2 = item4.transform;
			Vector3 up2 = transform2.up;
			_ = item4.CubeTransform;
			RaycastHit item2 = RaycastSystem.Cast(transform2.localPosition + up2 * 1000f, -up2, 2000f, includeTerrain: true, includeFloor: false, includeWalls: false, includeObjects: false).hit;
			_ = item2.point;
			if (item4.PlacedOnData != null)
			{
				UpdateItem(item4, item2.point.y, item4.PlacedOnData.Offset);
				if (item4.PlacedOnData.TerrainFrames > 0)
				{
					flag = false;
				}
				item4.PlacedOnData.TerrainFrames--;
			}
		}
		if (flag)
		{
			instance.DirtyItemOnTerrain.Clear();
		}
	}

	private void UpdateItem(ItemObjectRoot item, float hitY, Vector3 offset)
	{
		if (item.IsCeilingItem)
		{
			Wall wall = Settings.Get<Wall>();
			hitY += (float)wall.DefaultWallHeightSteps * wall.StepHeight;
		}
		item.CubeTransform.LocalPosition.y = hitY + offset.y;
		item.transform.localPosition = CubeTransformService.GetAnchoredLocalPosition(item.Item, item.CubeTransform);
		foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnItem.Add(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
		{
			ItemManager.Instance.DirtyItemAttachedToItem.Add(itemsAttachedToThi);
		}
	}
}
