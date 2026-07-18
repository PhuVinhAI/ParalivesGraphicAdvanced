using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateItemAlignmentLinesWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetAlignmentLine = Settings.Get<Widgets>().WidgetAlignmentLine;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetAlignmentLine.GUID);
		if (widgets == null)
		{
			return;
		}
		bool flag = false;
		foreach (ItemAlignmentLineWidget item in widgets)
		{
			MeshRenderer meshRenderer = item.MeshRenderer;
			if (player.ItemInPlacement == null && player.ItemInResize == null)
			{
				Object.Destroy(meshRenderer.material);
				flag = true;
				continue;
			}
			if (!widgetAlignmentLine.IsVisible)
			{
				return;
			}
			float x = Vector3.Distance(item.Point1, item.Point2) / 2f;
			float y = widgetAlignmentLine.WidgetVisuals[0].Scale.y;
			float x2 = widgetAlignmentLine.WidgetVisuals[0].Scale.x;
			item.transform.localPosition = Vector3.Lerp(item.Point1, item.Point2, 0.5f) + new Vector3(0f, item.IsOnWall ? 0f : y, 0f);
			item.transform.localScale = new Vector3(x, x2, 0.01f);
			if (InputManager.Alt || item.Point1.Equals(item.Point2))
			{
				item.transform.localScale = Vector3.zero;
				continue;
			}
			item.transform.rotation = Quaternion.LookRotation(item.Point2 - item.Point1, new Vector3(0f, 1f, 0f)) * Quaternion.Euler(-90f, 90f, 0f);
			Color color = widgetAlignmentLine.WidgetVisuals[0].Color;
			if (item.DottedLine)
			{
				color.a = 0.75f;
			}
			meshRenderer.material.color = color;
		}
		if (flag)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetAlignmentLine.GUID);
		}
	}
}
