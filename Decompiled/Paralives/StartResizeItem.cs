using System.Collections.Generic;
using UnityEngine;

public class StartResizeItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInResize != null || player.ItemSelected == null || !PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down || InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			return;
		}
		int playerIndex = player.PlayerIndex;
		var (raycastHit, _, gameObject) = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(playerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true);
		if (gameObject == null)
		{
			return;
		}
		ItemResizeWidget component = gameObject.GetComponent<ItemResizeWidget>();
		if (component == null)
		{
			return;
		}
		WidgetSide side = component.Side;
		ItemObjectRoot root = player.ItemSelected.Item.Root;
		root.PlacedOnData = null;
		if (side == WidgetSide.Up)
		{
			root.ManuallyResized = true;
		}
		Vector2 zero = Vector2.zero;
		Vector2 dynamicPictureSize = Vector2.zero;
		foreach (KeyValuePair<ulong, ItemObjectPictures> itemPicture in root.ItemPictures)
		{
			Texture2D texture = AssetManager.Instance.GetTexture(itemPicture.Value.AssetPicture);
			if (texture != null)
			{
				dynamicPictureSize = new Vector2(texture.width, texture.height);
			}
		}
		player.ItemInResize = new ItemObjectInResize
		{
			Item = root,
			ResizeSide = side,
			StartPlanePosition = raycastHit.point,
			OriginalItemSize = root.CubeTransform.Size,
			OriginalPosition = root.CubeTransform.LocalPosition,
			DynamicPictureSize = dynamicPictureSize,
			DynamicPicturePadding = zero
		};
		foreach (ItemObjectChairSlot value in root.ItemChairSlots.Values)
		{
			if (value != null && value.isActiveAndEnabled)
			{
				player.ItemInResize.ChairSlots.Add(value);
			}
		}
		foreach (ItemObjectPlacementSlot value2 in root.ItemPlacementSlots.Values)
		{
			if (value2 != null && value2.isActiveAndEnabled)
			{
				player.ItemInResize.PlacementSlots.Add(value2);
			}
		}
	}
}
