using Setting;
using UnityEngine;

public class UpdateVisualNodeCircle : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.PlaceSegment || player.CatalogueOpened)
		{
			return;
		}
		NodeSegment nodeSegment = Settings.Get<NodeSegment>();
		float visualNodeOpaqueDistance = nodeSegment.VisualNodeOpaqueDistance;
		float visualNodeTransparentDistance = nodeSegment.VisualNodeTransparentDistance;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCursor.GUID);
		if (widget == null)
		{
			return;
		}
		Vector3 localPosition = widget.Transform.localPosition;
		foreach (WidgetVisual widget2 in WidgetManager.Instance.GetWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCircle.GUID))
		{
			float num = Vector3.Distance(widget2.Transform.position, localPosition);
			float value = (num - visualNodeOpaqueDistance) / (visualNodeTransparentDistance - visualNodeOpaqueDistance);
			value = Mathf.Clamp(value, 0f, 1f);
			Color color = widget2.MeshRenderer.material.color;
			if (num > 0.02f)
			{
				color.a = 1f - value;
			}
			else
			{
				color.a = 2f;
			}
			widget2.MeshRenderer.material.SetColor("_Color", color);
		}
	}
}
