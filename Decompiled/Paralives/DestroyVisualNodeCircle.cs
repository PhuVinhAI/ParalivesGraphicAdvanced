using System.Collections.Generic;
using Setting;
using UnityEngine;

public class DestroyVisualNodeCircle : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		bool num = player.State == GameStates.PlaceSegment && !player.CatalogueOpened;
		ulong gUID = Settings.Get<Widgets>().WidgetNodeCircle.GUID;
		if (!num)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, gUID);
			return;
		}
		float visualNodeTransparentDistance = Settings.Get<NodeSegment>().VisualNodeTransparentDistance;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCursor.GUID);
		if (widget == null)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, gUID);
			return;
		}
		Vector3 localPosition = widget.Transform.localPosition;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, gUID);
		bool flag = false;
		for (int i = 0; i < widgets.Count; i++)
		{
			VisualNodeCircleWidget visualNodeCircleWidget = (VisualNodeCircleWidget)widgets[i];
			if (visualNodeCircleWidget.Node != null)
			{
				int lotLayer = player.GetLotLayer(visualNodeCircleWidget.Node.LotPlacedOnGUID);
				if (visualNodeCircleWidget.Layer != lotLayer || !visualNodeCircleWidget.Node.IsSnappable || !visualNodeCircleWidget.Node.gameObject.activeInHierarchy || Vector3.Distance(visualNodeCircleWidget.transform.localPosition, localPosition) > visualNodeTransparentDistance)
				{
					flag = true;
					Object.Destroy(visualNodeCircleWidget.MeshRenderer.material);
					WidgetManager.Instance.DestroyWidget(player.PlayerIndex, gUID, i);
				}
			}
		}
		if (flag)
		{
			WidgetManager.Instance.CleanWidgetArray(player.PlayerIndex, gUID);
		}
	}
}
