public class StartScaleItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInScale != null || player.ItemSelected == null || !PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down || InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			return;
		}
		int playerIndex = player.PlayerIndex;
		var (raycastHit, _, gameObject) = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(playerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true);
		if (gameObject == null || gameObject.GetComponent<ItemScaleWidget>() == null)
		{
			return;
		}
		ItemObjectRoot root = player.ItemSelected.Item.Root;
		root.PlacedOnData = null;
		float num = root.CubeTransform.Size.x;
		if (root.CubeTransform.Size.y > num)
		{
			num = root.CubeTransform.Size.y;
		}
		else if (root.CubeTransform.Size.z > num)
		{
			num = root.CubeTransform.Size.z;
		}
		player.ItemInScale = new ItemObjectInScale
		{
			Item = root,
			StartPlanePosition = raycastHit.point,
			OriginalItemScale = root.CubeTransform.LocalScale,
			OriginalPivot = root.CubeTransform.Pivot,
			LongestSide = num
		};
		foreach (ItemObjectChairSlot value in root.ItemChairSlots.Values)
		{
			if (value != null && value.isActiveAndEnabled)
			{
				player.ItemInScale.ChairSlots.Add(value);
			}
		}
		foreach (ItemObjectPlacementSlot value2 in root.ItemPlacementSlots.Values)
		{
			if (value2 != null && value2.isActiveAndEnabled)
			{
				player.ItemInScale.PlacementSlots.Add(value2);
			}
		}
	}
}
