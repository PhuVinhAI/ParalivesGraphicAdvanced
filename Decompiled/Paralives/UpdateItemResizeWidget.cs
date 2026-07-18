using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateItemResizeWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetResize = Settings.Get<Widgets>().WidgetResize;
		WidgetProfile widgetResizeWallItem = Settings.Get<Widgets>().WidgetResizeWallItem;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetResize.GUID);
		if (widgets == null)
		{
			return;
		}
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMovementRotationScale.GUID) as MovementRotationScaleWidget;
		bool flag = false;
		foreach (ItemResizeWidget item in widgets)
		{
			item.MeshRenderer.enabled = player.ItemInResize == null || player.ItemInResize.ResizeSide == item.Side;
			if (player.ItemInScale != null || player.ItemInRotation != null || player.ItemInPlacement != null || movementRotationScaleWidget != null || player.ItemSelected == null || !player.ItemSelected.IsResizable || !player.ItemSelected.gameObject.activeInHierarchy || (player.ItemSelected.MinSizes == player.ItemSelected.MaxSizes && player.ItemSelected.HasMaxSize) || player.ItemSelected.InstanceID != item.InstanceID)
			{
				Object.Destroy(item.MeshRenderer.material);
				flag = true;
				continue;
			}
			ItemObjectRoot itemSelected = player.ItemSelected;
			Transform transform = itemSelected.transform;
			Vector3 finalSize = itemSelected.CubeTransform.FinalSize;
			Vector3 zero = Vector3.zero;
			zero = ((!itemSelected.IsWallItem) ? ((Vector3)widgetResize.WidgetVisuals[0].Offset) : ((Vector3)widgetResizeWallItem.WidgetVisuals[0].Offset));
			float num = 1f;
			if (widgetResize.WidgetVisuals[0].IsSameScaleWithZoomLevel)
			{
				HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
				num = Vector3.Distance(player.ItemSelected.Item.transform.position, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
			}
			zero *= num;
			Vector3 localPosition = transform.localPosition;
			Vector3 vector = (itemSelected.IsWallItem ? Vector3.zero : (transform.up * finalSize.y * 0.5f));
			Vector3 vector2 = Vector3.zero;
			if (item.Side == WidgetSide.Right)
			{
				localPosition += transform.right * (finalSize.x * 0.5f + zero.x) + vector;
				vector2 = (itemSelected.IsWallItem ? new Vector3(90f, -90f, 90f) : new Vector3(90f, -90f, 0f));
			}
			else if (item.Side == WidgetSide.Left)
			{
				localPosition += transform.right * (0f - (finalSize.x * 0.5f + zero.x)) + vector;
				vector2 = (itemSelected.IsWallItem ? new Vector3(90f, 90f, -90f) : new Vector3(90f, 90f, 0f));
			}
			else if (item.Side == WidgetSide.Up)
			{
				vector2 = new Vector3(-180f, 0f, 0f);
				localPosition += transform.up * (finalSize.y * 0.5f + zero.y) + vector;
			}
			else if (item.Side == WidgetSide.Down)
			{
				if (itemSelected.IsCeilingItem)
				{
					localPosition += -transform.up * (finalSize.y + zero.y);
				}
				else
				{
					localPosition += -transform.up * (finalSize.y * 0.5f + zero.y) + vector;
				}
			}
			else if (item.Side == WidgetSide.Front)
			{
				vector2 = new Vector3(90f, 180f, 0f);
				localPosition += transform.forward * (finalSize.z * 0.5f + zero.z) + vector;
			}
			else if (item.Side == WidgetSide.Back)
			{
				vector2 = new Vector3(90f, 0f, 0f);
				localPosition += transform.forward * (0f - (finalSize.z * 0.5f + zero.z)) + vector;
			}
			item.transform.localPosition = localPosition;
			Vector3 vector3 = new Vector3(widgetResize.WidgetVisuals[0].RotationEuler.x, widgetResize.WidgetVisuals[0].RotationEuler.y, widgetResize.WidgetVisuals[0].RotationEuler.z);
			item.transform.localEulerAngles = vector3 + transform.eulerAngles + vector2;
			Transform transform2 = item.transform;
			Vector3 localScale = (item.transform.localScale = (itemSelected.IsWallItem ? (widgetResizeWallItem.WidgetVisuals[0].Scale * num) : (widgetResize.WidgetVisuals[0].Scale * num)));
			transform2.localScale = localScale;
		}
		if (flag)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetResize.GUID);
		}
	}
}
