using Setting;
using UnityEngine;

public class UpdateConnectedItemOnSegmentEvent : ParaMessageSystem<MessageUpdateConnectItemOnSegment>
{
	public override void UpdateMessage(MessageUpdateConnectItemOnSegment message)
	{
		SegmentWallObject segmentWallObject = message.SegmentToChange as SegmentWallObject;
		if (segmentWallObject == null)
		{
			return;
		}
		Wall wall = Settings.Get<Wall>();
		float halfThicknessChangeInSize = (float)message.ThicknessChange * wall.ThicknessUnits / 2f;
		foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
		{
			float wallThicknessSize = (float)wallSection.Wall.Thickness * wall.ThicknessUnits;
			float wallDefaultThicknessSize = (float)wall.DefaultThickness * wall.ThicknessUnits;
			foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
			{
				if (itemsOnThi.CenterToWallThickness)
				{
					UpdateItemInWall(itemsOnThi, wallThicknessSize, wallDefaultThicknessSize);
				}
				else
				{
					UpdateItemOnWall(itemsOnThi, halfThicknessChangeInSize);
				}
			}
		}
	}

	private void UpdateItemInWall(ItemObjectRoot item, float wallThicknessSize, float wallDefaultThicknessSize)
	{
		float num = item.OriginalSize.z - wallDefaultThicknessSize;
		item.CubeTransform.Size = new Vector3(item.CubeTransform.Size.x, item.CubeTransform.Size.y, wallThicknessSize + num);
		foreach (ItemCubeTransform child in item.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
			ItemManager.Instance.DirtySizes.AddUnique(child);
		}
	}

	private void UpdateItemOnWall(ItemObjectRoot item, float halfThicknessChangeInSize)
	{
		Vector3 vector = item.transform.rotation * Vector3.forward * halfThicknessChangeInSize;
		item.PlacedOnData.Offset += vector;
		ItemManager.Instance.DirtyItemOnWall.AddUnique(item);
		foreach (ItemCubeTransform child in item.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
			ItemManager.Instance.DirtySizes.AddUnique(child);
		}
	}
}
