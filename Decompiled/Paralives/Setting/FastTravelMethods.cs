using UnityEngine;

namespace Setting;

public class FastTravelMethods : SettingBase
{
	public FastTravelMethod[] AllFastTravelMethods;

	[Header("Dev")]
	public bool ItemsShowFastTravelDestinationSetup;

	public FastTravelMethod GetFastTravelMethodByGUID(ulong GUID)
	{
		FastTravelMethod[] allFastTravelMethods = AllFastTravelMethods;
		foreach (FastTravelMethod fastTravelMethod in allFastTravelMethods)
		{
			if (fastTravelMethod.GUID == GUID)
			{
				return fastTravelMethod;
			}
		}
		return null;
	}

	public void DoFastTravel(ulong[] characters, Vector3 position, bool moveCamera, bool zoomCamera, ulong audio)
	{
		foreach (SocialPlacementUnit item in SocialClusterManager.GetPositionsForCharactersByRuleAroundPoint(characters, position, 0uL, Settings.Get<SocialClusters>().GetPositionForCharactersRule).CharacterPlacement)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item.CharacterGUID);
			characterByGUID.Data.Position = item.Position;
			if (characterByGUID.Data.CurrentInteractionsInQueue.Count != 0)
			{
				characterByGUID.Data.CurrentInteractionsInQueue[0].Item = null;
				characterByGUID.Data.CurrentInteractionsInQueue[0].ItemInstanceID = -1;
				characterByGUID.Data.CurrentInteractionsInQueue[0].ItemInstanceIDLoaded = -2;
				characterByGUID.Data.CurrentInteractionsInQueue[0].Target = new InteractionTarget
				{
					WorldPosition = item.Position
				};
				characterByGUID.Data.CurrentInteractionsInQueue[0].ClickedWorldPosition = item.Position;
				characterByGUID.Data.CurrentInteractionsInQueue[0].MoveToItemLocatorData = null;
				characterByGUID.Data.CurrentInteractionsInQueue[0].TargetItem = ItemIDAndSlotOption.None;
				characterByGUID.Data.CurrentInteractionsInQueue[0].UsedItem = ItemIDAndSlotOption.None;
			}
		}
		HybridCameraFree freeCamera = PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera;
		if (moveCamera)
		{
			freeCamera.LookTarget.position = position;
			AssetCharacterData data = CharacterManager.Instance.GetCharacterByGUID(characters[0]).Data;
			bool flag = data.OnZoneWallObject != null;
			int layer = (flag ? (data.OnZoneWallObject.Layer + (data.OnZoneWallPlatformObject.IsCeiling ? 1 : 0)) : (-1));
			PlayerManager.Instance.SetPlayerCameraLayer(PlayerManager.Instance.HybridPlayer1.Player, layer, flag ? data.OnZoneWallObject.LotPlacedOnGUID : TownManager.Instance.CurrentTown.TownLotGUID);
		}
		if (zoomCamera)
		{
			freeCamera.TargetDistance = PlayerManager.Instance.HybridPlayer1.Player.CachedCameraTownMapZoom;
		}
		audio.Play();
	}

	public void EndFastTravel(ulong[] characters, int cost)
	{
		MoneyManager.Instance.ChangeMoney(-cost * characters.Length, 0, "EndFastTravel", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\AllSettingClasses\\FastTravelMethods.cs", 61);
	}
}
