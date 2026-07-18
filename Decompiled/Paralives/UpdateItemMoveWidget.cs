using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateItemMoveWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetItemMove = Settings.Get<Widgets>().WidgetItemMove;
		ItemMoveWidget itemMoveWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetItemMove.GUID) as ItemMoveWidget;
		if (itemMoveWidget == null)
		{
			return;
		}
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMovementRotationScale.GUID) as MovementRotationScaleWidget;
		Transform transform = itemMoveWidget.transform;
		if (player.ItemInRotation != null || player.ItemInResize != null || player.ItemInScale != null || movementRotationScaleWidget != null || player.ItemSelected == null)
		{
			Object.Destroy(itemMoveWidget.MeshRenderer.sharedMaterial);
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetItemMove.GUID);
			return;
		}
		ItemObjectRoot itemObjectRoot = (itemMoveWidget.CurrentItem = player.ItemSelected);
		Transform transform2 = itemObjectRoot.transform;
		WidgetProfile widgetItemFootprint = Settings.Get<Widgets>().WidgetItemFootprint;
		ItemFootprintWidget itemFootprintWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetItemFootprint.GUID) as ItemFootprintWidget;
		if (!widgetItemFootprint.IsVisible)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		float num = 1f;
		if (widgetItemMove.WidgetVisuals[0].IsSameScaleWithZoomLevel)
		{
			num = Vector3.Distance(player.ItemSelected.Item.transform.position, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
		}
		float3 float5 = num * widgetItemMove.WidgetVisuals[0].Offset;
		transform.localPosition = transform2.position;
		transform.localScale = widgetItemMove.WidgetVisuals[0].Scale * num;
		if (itemObjectRoot.IsWallItem)
		{
			transform.localPosition += (itemObjectRoot.CubeTransform.Size.y / 2f + itemObjectRoot.CubeTransform.LocalScale.y / 2f) * (transform2.rotation * new Vector3(0f, -1f, 0f));
			transform.localPosition += transform2.up * 0.2f;
		}
		else
		{
			transform.localPosition = new Vector3(transform.localPosition.x, itemFootprintWidget.transform.localPosition.y, transform.localPosition.z);
			transform.localPosition += (itemFootprintWidget.ItemSize.y / 2f + transform.localScale.y / 2f) * (transform2.rotation * new Vector3(0f, 0f, 1f));
		}
		transform.localPosition += new Vector3(float5.x, float5.y, float5.z);
		transform.localPosition += transform2.right * 0.3f * num;
		if (widgetItemMove.WidgetVisuals[0].IsBillboard)
		{
			itemMoveWidget.transform.rotation = Quaternion.LookRotation(hybridPlayer.MainCameraTransform.forward, Vector3.up);
		}
		if (hybridPlayer.ButtonConfirm.Down)
		{
			GameObject item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true).gameObject;
			if (!(item == null) && item.GetComponent<ItemMoveWidget>() != null)
			{
				player.ItemStartingPlacement = itemObjectRoot;
			}
		}
	}
}
