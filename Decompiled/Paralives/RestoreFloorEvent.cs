using System.Collections.Generic;

public class RestoreFloorEvent : ParaMessageSystem<MessageRestoreFloor>
{
	public override void UpdateMessage(MessageRestoreFloor message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ZoneWallPlatformObject zoneWallPlatformObject = message.Platform;
		if (zoneWallPlatformObject == null && player.PlatformSelected != null)
		{
			zoneWallPlatformObject = player.PlatformSelected;
		}
		if (zoneWallPlatformObject == null)
		{
			return;
		}
		ZoneWallObject wallZone = zoneWallPlatformObject.WallZone;
		List<NodeObject> list = new List<NodeObject>();
		foreach (ZoneSegment segment in wallZone.Segments)
		{
			list.Add(segment.FirstNode);
		}
		UndoRedoManager.Instance.AddAction(new RestorePlatformAction
		{
			Platform = zoneWallPlatformObject,
			Nodes = list,
			Height = zoneWallPlatformObject.Height,
			IsCeiling = zoneWallPlatformObject.IsCeiling
		}, message.PlayerIndex);
		zoneWallPlatformObject.DisabledButVisible = false;
		zoneWallPlatformObject.DisabledByUser = false;
		zoneWallPlatformObject.gameObject.SetActive(value: true);
		ZoneManager.Instance.DirtyPlatformMaterials.Add(zoneWallPlatformObject);
		ZoneManager.Instance.DirtyDisabledButVisiblePlatforms.Remove(zoneWallPlatformObject);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(zoneWallPlatformObject.WallZone.LotPlacedOnGUID);
	}
}
