using UnityEngine;

public class StartOffsetItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (InputManager.Shift && InputManager.Instance.IsPointerOverUI(0))
		{
			player.StartedShiftOffsetOverUI = true;
		}
		if (!InputManager.Shift || InputManager.Instance.IsPointerOverUI(0) || player.StartedShiftOffsetOverUI)
		{
			return;
		}
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement == null || itemInPlacement.IsInOffset)
		{
			return;
		}
		ItemObjectRoot item = itemInPlacement.Item;
		if (!item.IsWallItem)
		{
			Transform transform = item.transform;
			ItemCubeTransform cubeTransform = item.CubeTransform;
			itemInPlacement.IsInOffset = true;
			if (item.ItemOffset == null)
			{
				item.ItemOffset = new ItemObjectOffset
				{
					OriginalPosition = cubeTransform.LocalPosition
				};
			}
			else
			{
				item.ItemOffset.OriginalPosition = cubeTransform.LocalPosition - transform.rotation * item.ItemOffset.Offset;
			}
		}
	}
}
