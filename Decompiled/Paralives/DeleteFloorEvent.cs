using System.Collections.Generic;
using Setting;

public class DeleteFloorEvent : ParaMessageSystem<MessageDeleteFloor>
{
	public override void UpdateMessage(MessageDeleteFloor message)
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
		int num = 0;
		if (zoneWallPlatformObject.Height != 0 && !zoneWallPlatformObject.IsCeiling)
		{
			num = MoneyManager.GetPlatformCost(wallZone.SurfaceArea);
			MoneyManager.Instance.ChangeMoney(num, message.PlayerIndex, "UpdateMessage", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Zones\\MessageDeleteFloor.cs", 27);
		}
		List<NodeObject> list = new List<NodeObject>();
		foreach (ZoneSegment segment in wallZone.Segments)
		{
			list.Add(segment.FirstNode);
		}
		UndoRedoManager.Instance.AddAction(new DeletePlatformAction
		{
			Platform = zoneWallPlatformObject,
			Nodes = list,
			Height = zoneWallPlatformObject.Height,
			MoneyChange = num,
			IsCeiling = zoneWallPlatformObject.IsCeiling
		}, message.PlayerIndex);
		zoneWallPlatformObject.gameObject.SetActive(value: false);
		zoneWallPlatformObject.DisabledByUser = true;
		Settings.Get<Audio>().BuildMode.AudioFloorDelete.Play();
		PlayerManager.Instance.Players[0].ShakeCamera(Settings.Get<CameraShake>().CameraShakeProfileDeleteFloor);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(zoneWallPlatformObject.WallZone.LotPlacedOnGUID);
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.IsDummy || !character.IsVisualLoaded || character.Data.OnZoneWallPlatformObject != zoneWallPlatformObject)
			{
				continue;
			}
			HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(new List<AssetCharacter> { character }, zoneWallPlatformObject.WallZone.LotPlacedOnGUID);
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				item.State = AssetCharacterDataInteractionState.ToBeDeleted;
			}
		}
	}
}
