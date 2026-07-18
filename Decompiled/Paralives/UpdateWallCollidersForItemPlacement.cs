public class UpdateWallCollidersForItemPlacement : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.PlayerActionsAreAllowed && player.ItemInPlacementPreviousFrame != player.ItemInPlacement && (player.ItemInPlacement == null || player.ItemInPlacement.Item.IsWallItem))
		{
			SegmentManager.Instance.ToggleWallColliders(player.ItemInPlacement != null, 0uL);
			player.ItemInPlacementPreviousFrame = player.ItemInPlacement;
		}
	}
}
