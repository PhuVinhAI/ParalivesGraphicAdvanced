using Setting;

public class UpdateCharacterCreatorScene : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		ulong num = 0uL;
		if (player.State == GameStates.CharacterCreator)
		{
			ulong selectedCharacterGUID = player.GetSelectedCharacterGUID();
			AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
			if (character != null && CharacterManager.Instance.GetCharacterCreatorVisual(selectedCharacterGUID) != null)
			{
				CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
				ulong currentCharacterModelGUID = character.Data.CurrentCharacterModelGUID;
				CharacterCreatorCameraItem cameraSettingsByModelID = characterCreatorCamera.GetCameraSettingsByModelID(currentCharacterModelGUID);
				LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(PlayerManager.Instance.Players[player.PlayerIndex].LimitedCharacterCreatorAccess);
				num = ((characterCreatorCamera.GetEditInPlaceInfo(cameraSettingsByModelID).editsInPlace || (limitedCreatorAccessByGUID != null && limitedCreatorAccessByGUID.EditInPlace)) ? 0 : cameraSettingsByModelID.EditionSpecialLot);
			}
		}
		if (num != 0L)
		{
			SpecialLots specialLots = Settings.Get<SpecialLots>();
			SpecialLot specialLotByGUID = specialLots.GetSpecialLotByGUID(num);
			if (LotManager.Instance.CurrentSpecialLot == null || LotManager.Instance.CurrentSpecialLot.GUID != specialLotByGUID.AssetLot)
			{
				GameLoadingManager.Instance.CreateRequest(specialLotByGUID, specialLots.LotPosition);
				LotManager.Instance.SpecialLotIsCharacterCreator = true;
			}
		}
		else if (LotManager.Instance.SpecialLotIsCharacterCreator)
		{
			LotManager.Instance.UnloadSpecialLot();
		}
	}
}
