using System.Collections.Generic;
using Setting;

public static class AssetUpdaters
{
	public static bool LogAssetUpdater;

	[AssetUpdater(10000, typeof(AssetCharacterVisual), false)]
	private static void UpdateCharacterEquipment(AssetData asset)
	{
		if (!(asset is AssetCharacterVisual))
		{
			return;
		}
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		AssetCharacter assetCharacter = null;
		foreach (AssetCharacter item in characters)
		{
			if (item.Visual.GUID == asset.GUID)
			{
				assetCharacter = item;
			}
		}
		if (assetCharacter != null)
		{
			AssetCharacterVisual obj = asset as AssetCharacterVisual;
			SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter);
			if (obj != null && currentCharacterModel != null)
			{
				OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
				OutfitManager.Instance.ChangeCurrentOutfitForLifeStage(assetCharacter, outfitLigeStageByLifeStage, emptyList: true);
				EquipmentManager.Instance.SetEquipments(assetCharacter, currentCharacterModel.CurrentlyEquiped);
				assetCharacter.IsSaveDirty = true;
				assetCharacter.Visual.IsSaveDirty = true;
			}
		}
	}

	[AssetUpdater(16739, typeof(AssetCharacter), true)]
	private static void UpdateCharacterSpeciesAndModel(AssetData asset)
	{
		if (asset is AssetCharacter)
		{
			AssetCharacter assetCharacter = asset as AssetCharacter;
			assetCharacter.Data.CurrentSpeciesGUID = assetCharacter.Visual.Data.CurrentSpeciesGUID;
			assetCharacter.Data.CurrentCharacterModelGUID = assetCharacter.Visual.Data.CurrentCharacterModelGUID;
		}
	}
}
