using Setting;

public class ChangePlatformPreviewEvent : ParaMessageSystem<MessageChangePlatformPreview>
{
	public override void UpdateMessage(MessageChangePlatformPreview message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ZoneWallPlatformObject zoneWallPlatformObject = ((player.PlatformSelected != null) ? player.PlatformSelected : player.PlatformSelectedPreviousFrame);
		if (zoneWallPlatformObject == null)
		{
			return;
		}
		Swatch previewSwatch = message.PreviewSwatch;
		if (zoneWallPlatformObject.PreviewColors == null || previewSwatch == null || (!previewSwatch.HasSameColors(zoneWallPlatformObject.PreviewColors) && !previewSwatch.HasSameColors(zoneWallPlatformObject.Colors)))
		{
			if (message.PreviewSwatch == null)
			{
				zoneWallPlatformObject.PreviewColors = null;
			}
			else
			{
				zoneWallPlatformObject.PreviewColors = previewSwatch.GetColors();
			}
			ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(zoneWallPlatformObject);
		}
	}
}
