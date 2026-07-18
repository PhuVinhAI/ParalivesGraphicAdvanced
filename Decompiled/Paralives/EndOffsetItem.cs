using Unity.Mathematics;

public class EndOffsetItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (InputManager.Shift)
		{
			return;
		}
		player.StartedShiftOffsetOverUI = false;
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement != null && itemInPlacement.IsInOffset)
		{
			ItemObjectRoot item = itemInPlacement.Item;
			if (math.length(item.ItemOffset.Offset) == 0f)
			{
				item.ItemOffset = null;
			}
			itemInPlacement.IsInOffset = false;
		}
	}
}
