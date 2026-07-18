using System.Collections.Generic;
using Setting;
using UnityEngine;

public class AlignmentLineService : MonoBehaviour
{
	public static void DrawAligmentLine(int playerID, ItemAlignmentLine line, int axis, bool IsOnWall)
	{
		WidgetProfile widgetAlignmentLine = Settings.Get<Widgets>().WidgetAlignmentLine;
		if (!widgetAlignmentLine.IsVisible)
		{
			return;
		}
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(playerID, widgetAlignmentLine.GUID);
		if (widgets == null || widgets.Count < axis)
		{
			return;
		}
		ItemAlignmentLineWidget obj = widgets[axis] as ItemAlignmentLineWidget;
		Vector3 point = line.StartPoint - line.Direction * 100f;
		Vector3 point2 = line.StartPoint + line.Direction * 100f;
		obj.Point1 = point;
		obj.Point2 = point2;
		obj.IsOnWall = IsOnWall;
		obj.DottedLine = line.AlignmentPosition != AlignmentPositions.Middle;
		Player player = PlayerManager.Instance.GetHybridPlayer(playerID).Player;
		if (player.SegmentUsedForAlignment[axis] != null)
		{
			OutlineManager.Instance.UpdateOutlineOn(player.SegmentUsedForAlignment[axis], isHovered: false, isSelected: false, isBulldozed: false, isUsedForAlignment: false);
		}
		if (player.ItemUsedForAlignment[axis] != null)
		{
			foreach (ItemMeshReference child in player.ItemUsedForAlignment[axis].GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
		player.SegmentUsedForAlignment[axis] = line.Wall;
		player.ItemUsedForAlignment[axis] = line.Item;
		if (!(line.Item != null))
		{
			return;
		}
		foreach (ItemMeshReference child2 in line.Item.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.AddUnique(child2);
		}
	}

	public static void DrawFiniteLine(int player, ItemAlignmentLine line, int axis, bool IsOnWall)
	{
		WidgetProfile widgetAlignmentLine = Settings.Get<Widgets>().WidgetAlignmentLine;
		if (widgetAlignmentLine.IsVisible)
		{
			List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player, widgetAlignmentLine.GUID);
			if (widgets != null && widgets.Count > axis)
			{
				ItemAlignmentLineWidget obj = widgets[axis] as ItemAlignmentLineWidget;
				obj.Point1 = line.StartPoint;
				obj.Point2 = line.Direction;
				obj.IsOnWall = IsOnWall;
				obj.DottedLine = line.AlignmentPosition != AlignmentPositions.Middle;
			}
		}
	}

	public static void HideAlignmentLine(int playerID, int axis)
	{
		WidgetProfile widgetAlignmentLine = Settings.Get<Widgets>().WidgetAlignmentLine;
		if (!widgetAlignmentLine.IsVisible)
		{
			return;
		}
		if (axis != 2)
		{
			Player player = PlayerManager.Instance.GetHybridPlayer(playerID).Player;
			if (player.SegmentUsedForAlignment[axis] != null)
			{
				OutlineManager.Instance.UpdateOutlineOn(player.SegmentUsedForAlignment[axis], isHovered: false, isSelected: false, isBulldozed: false, isUsedForAlignment: false);
			}
			if (player.ItemUsedForAlignment[axis] != null)
			{
				foreach (ItemMeshReference child in player.ItemUsedForAlignment[axis].GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child);
				}
			}
			player.SegmentUsedForAlignment[axis] = null;
			player.ItemUsedForAlignment[axis] = null;
		}
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(playerID, widgetAlignmentLine.GUID);
		if (widgets != null && widgets.Count > axis)
		{
			ItemAlignmentLineWidget obj = widgets[axis] as ItemAlignmentLineWidget;
			obj.Point1 = Vector3.zero;
			obj.Point2 = Vector3.zero;
		}
	}
}
