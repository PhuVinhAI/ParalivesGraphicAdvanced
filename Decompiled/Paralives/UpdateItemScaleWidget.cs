using Setting;
using UnityEngine;

public class UpdateItemScaleWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetScale = Settings.Get<Widgets>().WidgetScale;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetScale.GUID);
		if (widget == null)
		{
			return;
		}
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMovementRotationScale.GUID) as MovementRotationScaleWidget;
		if (player.ItemInPlacement != null || player.ItemInResize != null || player.ItemInRotation != null || movementRotationScaleWidget != null || player.ItemSelected == null || !player.ItemSelected.IsScalable || !player.ItemSelected.gameObject.activeInHierarchy)
		{
			Object.Destroy(widget.MeshRenderer.material);
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetScale.GUID);
			return;
		}
		ItemObjectRoot itemSelected = player.ItemSelected;
		ItemCubeTransform cubeTransform = itemSelected.CubeTransform;
		_ = itemSelected.transform;
		Vector3 zero = Vector3.zero;
		bool isWallItem = itemSelected.IsWallItem;
		bool isCeilingItem = itemSelected.IsCeilingItem;
		zero = ((!isWallItem) ? ((Vector3)Settings.Get<Widgets>().WidgetScale.WidgetVisuals[0].Offset) : ((Vector3)Settings.Get<Widgets>().WidgetScaleWallItem.WidgetVisuals[0].Offset));
		Vector3 localPosition = cubeTransform.LocalPosition;
		Vector3 up = Vector3.up;
		if (isCeilingItem)
		{
			up *= -1f;
		}
		float num = 1f;
		if (widgetScale.WidgetVisuals[0].IsSameScaleWithZoomLevel)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			num = Vector3.Distance(player.ItemSelected.Item.transform.position, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
		}
		zero *= num;
		WidgetProfile obj = (isWallItem ? Settings.Get<Widgets>().WidgetScaleWallItem : Settings.Get<Widgets>().WidgetScale);
		WidgetVisualData widgetVisualData = obj.WidgetVisuals[0];
		widget.transform.localScale = widgetVisualData.Scale * num;
		zero += widget.transform.localScale / 2f;
		float num2 = (itemSelected.IsWallItem ? (cubeTransform.FinalSize.y / 2f) : cubeTransform.FinalSize.y);
		localPosition += up * (num2 + zero.y);
		widget.transform.localPosition = localPosition;
		if (obj.WidgetVisuals[0].IsBillboard)
		{
			Transform mainCameraTransform = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).MainCameraTransform;
			widget.transform.rotation = Quaternion.LookRotation(mainCameraTransform.forward, Vector3.up);
		}
	}
}
