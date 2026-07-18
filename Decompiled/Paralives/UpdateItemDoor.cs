using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateItemDoor : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInPlacement == null || !player.ItemInPlacement.Item.IsWallItem || !player.ItemInPlacement.Item.SnapsToBottomOfWall || player.ItemInPlacement.LastColliderType != ColliderType.Wall || player.ItemInPlacement.LastCollidedObject == null)
		{
			return;
		}
		SegmentWallSectionObject component = player.ItemInPlacement.LastCollidedObject.GetComponent<SegmentWallSectionObject>();
		if (component == null)
		{
			return;
		}
		ItemCubeTransform cubeTransform = player.ItemInPlacement.Item.CubeTransform;
		List<SegmentWallSectionObject> wallSections = component.Wall.WallSections;
		Wall wall = Settings.Get<Wall>();
		SegmentWallSectionObject segmentWallSectionObject = wallSections[0];
		int num = 0;
		for (int i = 0; i < wallSections.Count; i++)
		{
			if (player.ItemInPlacement.LastCollidedObject == wallSections[i].gameObject)
			{
				segmentWallSectionObject = wallSections[i];
				num = i;
			}
		}
		if (segmentWallSectionObject.WasManuallySplit)
		{
			for (int num2 = num; num2 >= 0; num2--)
			{
				if (!wallSections[num2].WasManuallySplit || num2 == 0)
				{
					segmentWallSectionObject = wallSections[num2];
					num = num2;
				}
			}
		}
		float num3 = 0f;
		bool flag = false;
		SegmentWallSectionObject segmentWallSectionObject2 = segmentWallSectionObject;
		for (int j = num; j < wallSections.Count; j++)
		{
			SegmentWallSectionObject segmentWallSectionObject3 = wallSections[j];
			if (segmentWallSectionObject3.WasManuallySplit)
			{
				num3 += wall.StepHeight * (float)(segmentWallSectionObject3.EndHeight - segmentWallSectionObject3.StartHeight);
			}
			else
			{
				segmentWallSectionObject2 = segmentWallSectionObject3;
				num3 = wall.StepHeight * (float)(segmentWallSectionObject3.EndHeight - segmentWallSectionObject3.StartHeight);
			}
			flag = num3 > cubeTransform.FinalSize.y;
			if (flag)
			{
				break;
			}
		}
		float y = wallSections[0].transform.position.y;
		float num4 = 0f;
		num4 = (flag ? (y + wall.StepHeight * (float)segmentWallSectionObject2.StartHeight) : (y + wall.StepHeight * (float)component.StartHeight));
		Vector3 localPosition = cubeTransform.LocalPosition;
		localPosition.y = num4 + cubeTransform.FinalSize.y / 2f;
		cubeTransform.LocalPosition = localPosition;
	}
}
