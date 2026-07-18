public class CancelResizeOrScaleItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		if ((!hybridPlayer.ButtonCancel.Down && !hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick) || (player.ItemInResize == null && player.ItemInScale == null))
		{
			return;
		}
		hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick = false;
		ItemObjectRoot itemObjectRoot = ((player.ItemInResize == null) ? player.ItemInScale.Item : player.ItemInResize.Item);
		if (player.ItemInResize != null)
		{
			itemObjectRoot.CubeTransform.Size = player.ItemInResize.OriginalItemSize;
			itemObjectRoot.CubeTransform.LocalPosition = player.ItemInResize.OriginalPosition;
		}
		else
		{
			itemObjectRoot.CubeTransform.LocalScale = player.ItemInScale.OriginalItemScale;
			itemObjectRoot.CubeTransform.Pivot = player.ItemInScale.OriginalPivot;
		}
		if (itemObjectRoot.IsPositionIllegal)
		{
			itemObjectRoot.IsPositionIllegal = false;
			foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
		foreach (ItemCubeTransform child2 in itemObjectRoot.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child2);
			ItemManager.Instance.DirtySizes.AddUnique(child2);
		}
		player.ItemInResize = null;
		player.ItemInScale = null;
		player.IsDoingCancelableAction = false;
	}
}
