using Setting;

public class UpdateOutline : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!Settings.Get<Cursors>().EnableMouseOverEffects)
		{
			return;
		}
		OutlineManager instance = OutlineManager.Instance;
		if ((bool)player.SegmentSelected && player.SegmentSelected is SegmentWallObject segmentWallObject)
		{
			if (segmentWallObject.WallSections.Count <= player.SegmentSectionSelectedIndex)
			{
				return;
			}
			SegmentWallSectionObject wallSection = segmentWallObject.WallSections[player.SegmentSectionSelectedIndex];
			instance.UpdateOutlineOn(wallSection, isHovered: false, isSelected: true, isBulldozed: false, isUsedForAlignment: false);
		}
		else
		{
			if ((bool)player.PlatformSelected)
			{
				ZoneWallPlatformObject platformSelected = player.PlatformSelected;
				if ((object)platformSelected != null)
				{
					instance.UpdateOutlineOn(platformSelected, isHovered: false, isSelected: true, isBulldozed: false, isUsedForAlignment: false);
					goto IL_00e1;
				}
			}
			if (player.SegmentUsedForAlignment[0] != null)
			{
				instance.UpdateOutlineOn(player.SegmentUsedForAlignment[0], isHovered: false, isSelected: false, isBulldozed: false, isUsedForAlignment: true);
			}
			else if (player.SegmentUsedForAlignment[1] != null)
			{
				instance.UpdateOutlineOn(player.SegmentUsedForAlignment[1], isHovered: false, isSelected: false, isBulldozed: false, isUsedForAlignment: true);
			}
			else
			{
				instance.SelectedLineRendererTarget = null;
				instance.SelectedLineRenderer.enabled = false;
			}
		}
		goto IL_00e1;
		IL_00e1:
		if (player.SegmentUsedForAlignment[0] == null && player.SegmentUsedForAlignment[1] == null)
		{
			instance.AlignmentLineRendererTarget = null;
			instance.AlignmentLineRenderer.enabled = false;
		}
		if (!CheckHovers(player, instance))
		{
			instance.HoverLineRendererTarget = null;
			instance.HoverLineRenderer.enabled = false;
		}
	}

	private bool CheckHovers(Player player, OutlineManager outlineManager)
	{
		if ((bool)player.MoldingHovered && player.State != GameStates.Bulldozer)
		{
			return UpdateWallOutline(player, outlineManager, player.MoldingHovered.WallSection.Wall, player.MoldingHovered.WallSection, isUsedForAlignment: false);
		}
		if ((bool)player.SegmentHovered && player.SegmentHovered is SegmentWallObject segmentWallObject)
		{
			bool isUsedForAlignment = player.SegmentHovered == player.SegmentUsedForAlignment[0] || player.SegmentHovered == player.SegmentUsedForAlignment[1];
			if (segmentWallObject.WallSections.Count <= player.SegmentSectionHoveredIndex)
			{
				return true;
			}
			if (player.SegmentSelected == player.SegmentHovered)
			{
				return false;
			}
			SegmentWallSectionObject hoveredWallSection = segmentWallObject.WallSections[player.SegmentSectionHoveredIndex];
			return UpdateWallOutline(player, outlineManager, segmentWallObject, hoveredWallSection, isUsedForAlignment);
		}
		if ((bool)player.PlatformHovered)
		{
			ZoneWallPlatformObject platformHovered = player.PlatformHovered;
			if ((object)platformHovered != null)
			{
				if (player.PlatformSelected == player.PlatformHovered)
				{
					return true;
				}
				switch (player.State)
				{
				case GameStates.Bulldozer:
					outlineManager.UpdateOutlineOn(platformHovered, isHovered: false, isSelected: false, isBulldozed: true, isUsedForAlignment: false);
					break;
				case GameStates.Painting:
					if (player.PaintCategory == PaintCategory.Floors)
					{
						outlineManager.UpdateOutlineOn(platformHovered, isHovered: true, isSelected: false, isBulldozed: false, isUsedForAlignment: false);
						break;
					}
					return false;
				case GameStates.ReplaceWallWithFence:
					return true;
				default:
					outlineManager.UpdateOutlineOn(platformHovered, isHovered: true, isSelected: false, isBulldozed: false, isUsedForAlignment: false);
					break;
				}
				return true;
			}
		}
		return false;
	}

	private bool UpdateWallOutline(Player player, OutlineManager outlineManager, SegmentWallObject hoveredWallSegment, SegmentWallSectionObject hoveredWallSection, bool isUsedForAlignment)
	{
		switch (player.State)
		{
		case GameStates.Bulldozer:
			if (InputManager.Shift)
			{
				if (hoveredWallSection.DisabledButVisible)
				{
					return false;
				}
				outlineManager.UpdateOutlineOn(hoveredWallSection, isHovered: false, isSelected: false, isBulldozed: true, isUsedForAlignment);
			}
			else
			{
				outlineManager.UpdateOutlineOn(hoveredWallSegment, isHovered: false, isSelected: false, isBulldozed: true, isUsedForAlignment);
			}
			break;
		case GameStates.Painting:
			if (player.PaintCategory == PaintCategory.Walls && !hoveredWallSection.IsFence)
			{
				outlineManager.UpdateOutlineOn(hoveredWallSection, isHovered: true, isSelected: false, isBulldozed: false, isUsedForAlignment);
				break;
			}
			return false;
		case GameStates.ReplaceWallWithFence:
		{
			SegmentWallSectionObject wallSection = hoveredWallSegment.WallSections[hoveredWallSegment.WallSections.Count - 1];
			outlineManager.UpdateOutlineOn(wallSection, isHovered: true, isSelected: false, isBulldozed: false, isUsedForAlignment);
			break;
		}
		case GameStates.Molding:
			outlineManager.UpdateOutlineOn(hoveredWallSection, isHovered: true, isSelected: false, isBulldozed: false, isUsedForAlignment);
			break;
		default:
			outlineManager.UpdateOutlineOn(hoveredWallSegment, isHovered: true, isSelected: false, isBulldozed: false, isUsedForAlignment);
			break;
		}
		return true;
	}
}
