using Setting;
using UnityEngine;

public class ChangeSegmentSwatchEvent : ParaMessageSystem<MessageChangeSegmentSwatch>
{
	public override void UpdateMessage(MessageChangeSegmentSwatch message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		SegmentObject segmentObject = ((player.SegmentSelected != null && player.SegmentSelected == player.SegmentSelectedPreviousFrame) ? player.SegmentSelected : player.SegmentSelectedPreviousFrame);
		if (segmentObject == null)
		{
			return;
		}
		SegmentWallSectionObject segmentWallSectionObject = ((SegmentWallObject)segmentObject).WallSections[player.SegmentSectionSelectedIndex];
		if (segmentWallSectionObject == null)
		{
			return;
		}
		segmentWallSectionObject.PreviewColors = null;
		Swatch swatch = message.Swatch;
		if (segmentWallSectionObject.IsFence)
		{
			Color[] fenceColors = segmentWallSectionObject.FenceColors;
			if (fenceColors == null || fenceColors.Length == 0)
			{
				segmentWallSectionObject.FenceColors = swatch.GetColors();
			}
			if (!swatch.HasSameColors(segmentWallSectionObject.FenceColors))
			{
				UndoRedoManager.Instance.AddAction(new ChangeSegmentSwatchAction
				{
					WallSection = segmentWallSectionObject,
					OldColors = segmentWallSectionObject.FenceColors,
					NewColors = swatch.GetColors(),
					IsFence = true
				}, player.PlayerIndex);
			}
			segmentWallSectionObject.FenceColors = swatch.GetColors();
		}
		else
		{
			Color[] array = (message.SideA ? segmentWallSectionObject.ColorsSideA : segmentWallSectionObject.ColorsSideB);
			if (array == null || array.Length == 0)
			{
				segmentWallSectionObject.IsPreviewingA = (segmentWallSectionObject.IsPreviewingB = false);
				if (message.SideA)
				{
					segmentWallSectionObject.ColorsSideA = swatch.GetColors();
				}
				else
				{
					segmentWallSectionObject.ColorsSideB = swatch.GetColors();
				}
			}
			if (message.SideA)
			{
				if (swatch != null && !swatch.HasSameColors(segmentWallSectionObject.ColorsSideA))
				{
					UndoRedoManager.Instance.AddAction(new ChangeSegmentSwatchAction
					{
						WallSection = segmentWallSectionObject,
						OldColors = segmentWallSectionObject.ColorsSideA,
						NewColors = swatch.GetColors(),
						IsFence = false,
						SideA = true
					}, player.PlayerIndex);
				}
				segmentWallSectionObject.ColorsSideA = swatch.GetColors();
			}
			else
			{
				if (swatch != null && !swatch.HasSameColors(segmentWallSectionObject.ColorsSideB))
				{
					UndoRedoManager.Instance.AddAction(new ChangeSegmentSwatchAction
					{
						WallSection = segmentWallSectionObject,
						OldColors = segmentWallSectionObject.ColorsSideB,
						NewColors = swatch.GetColors(),
						IsFence = false,
						SideA = false
					}, player.PlayerIndex);
				}
				segmentWallSectionObject.ColorsSideB = swatch.GetColors();
			}
		}
		SegmentManager.Instance.DirtyMaterials.AddUnique(segmentWallSectionObject.Wall);
	}
}
