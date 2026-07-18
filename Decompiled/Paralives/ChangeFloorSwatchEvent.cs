using System.Collections.Generic;
using Setting;

public class ChangeFloorSwatchEvent : ParaMessageSystem<MessageChangeFloorSwatch>
{
	public override void UpdateMessage(MessageChangeFloorSwatch message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ZoneWallPlatformObject zoneWallPlatformObject = ((message.Platform != null && message.Platform == player.PlatformSelectedPreviousFrame) ? message.Platform : player.PlatformSelectedPreviousFrame);
		if (zoneWallPlatformObject == null)
		{
			return;
		}
		Swatch swatch = message.Swatch;
		if (zoneWallPlatformObject.Colors == null)
		{
			zoneWallPlatformObject.Colors = swatch.GetColors();
		}
		zoneWallPlatformObject.PreviewColors = null;
		List<NodeObject> list = new List<NodeObject>();
		foreach (ZoneSegment segment in zoneWallPlatformObject.WallZone.Segments)
		{
			list.Add(segment.FirstNode);
		}
		if (swatch != null && !swatch.HasSameColors(zoneWallPlatformObject.Colors))
		{
			UndoRedoManager.Instance.AddAction(new ChangePlatformColorAction
			{
				Platform = zoneWallPlatformObject,
				OldColors = zoneWallPlatformObject.Colors,
				NewColors = swatch.GetColors(),
				OldSurfaceGUID = zoneWallPlatformObject.SurfaceGUID,
				NewSurfaceGUID = zoneWallPlatformObject.SurfaceGUID,
				Nodes = list,
				Height = zoneWallPlatformObject.Height
			}, message.PlayerIndex);
		}
		zoneWallPlatformObject.Colors = swatch.GetColors();
		ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(zoneWallPlatformObject);
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(zoneWallPlatformObject.WallZone.LotPlacedOnGUID);
	}
}
