using Setting;

public class ChangeSegmentSwatchPreviewEvent : ParaMessageSystem<MessageChangeSegmentSwatchPreview>
{
	public override void UpdateMessage(MessageChangeSegmentSwatchPreview message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		SegmentObject segmentObject = ((player.SegmentSelected != null) ? player.SegmentSelected : player.SegmentSelectedPreviousFrame);
		if (segmentObject == null)
		{
			return;
		}
		SegmentWallSectionObject segmentWallSectionObject = ((SegmentWallObject)segmentObject).WallSections[player.SegmentSectionSelectedIndex];
		if (segmentWallSectionObject == null)
		{
			return;
		}
		Swatch previewSwatch = message.PreviewSwatch;
		if (segmentWallSectionObject.PreviewColors != null && previewSwatch != null && previewSwatch.HasSameColors(segmentWallSectionObject.PreviewColors))
		{
			return;
		}
		if (segmentWallSectionObject.IsFence)
		{
			if (segmentWallSectionObject.FenceColors != null && segmentWallSectionObject.FenceColors.Length != 0 && previewSwatch != null && previewSwatch.HasSameColors(segmentWallSectionObject.FenceColors))
			{
				return;
			}
		}
		else
		{
			segmentWallSectionObject.IsPreviewingA = message.SideA;
			segmentWallSectionObject.IsPreviewingB = !message.SideA;
		}
		if (message.PreviewSwatch != null)
		{
			segmentWallSectionObject.PreviewColors = previewSwatch.GetColors();
		}
		else
		{
			segmentWallSectionObject.PreviewColors = null;
			segmentWallSectionObject.IsPreviewingA = false;
			segmentWallSectionObject.IsPreviewingB = false;
		}
		SegmentManager.Instance.DirtyMaterials.AddUnique(segmentWallSectionObject.Wall);
	}
}
