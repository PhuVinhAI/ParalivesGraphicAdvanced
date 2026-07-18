using Setting;

public class ChangeVisibleLayerEvent : ParaMessageSystem<MessageChangeVisibleLayer>
{
	public override void UpdateMessage(MessageChangeVisibleLayer message)
	{
		PlayerManager instance = PlayerManager.Instance;
		Player player = instance.GetHybridPlayer(message.PlayerIndex).Player;
		player.CameraCurrentCharacterFollowTarget = 0uL;
		int num = (message.LayerUp ? 1 : (-1));
		if (message.LayerUp)
		{
			Settings.Get<Audio>().TimeAndCamera.AudioCameraFloorUp.Play();
		}
		else
		{
			Settings.Get<Audio>().TimeAndCamera.AudioCameraFloorDown.Play();
		}
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			if ((lot.LoadingFromImpostor || !(lot.ImpostorObject != null)) && SegmentManager.Instance.GetLotSegments(lot.GUID).Count != 0)
			{
				int lotLayer = player.GetLotLayer(lot.GUID);
				instance.SetPlayerCameraLayer(player, lotLayer + num, lot.GUID);
			}
		}
		TerrainManager.Instance.SetAllTerrain3DMeshesDirty();
	}
}
