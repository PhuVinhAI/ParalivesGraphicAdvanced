using UnityEngine;

public class ChangeOutfitProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(characterByGUID);
		if (currentOutfit == null)
		{
			Debug.LogError("Outfit for type was null");
			return _errorResult;
		}
		if (currentOutfit.GUID == characterByGUID.GetCurrentCharacterModel().TemporaryOutfit.GUID || currentOutfit.OutfitType != outcome.OutfitType)
		{
			SaveDataCharacterOutfit randomOutfitOfType = OutfitManager.Instance.GetRandomOutfitOfType(characterByGUID, currentOutfit.OutfitLifeStage, outcome.OutfitType);
			if (randomOutfitOfType != null)
			{
				OutfitManager.Instance.ChangeCurrentOutfit(characterByGUID, randomOutfitOfType.GUID);
			}
			else
			{
				ulong firstOutfitOfType = OutfitManager.Instance.GetFirstOutfitOfType(characterByGUID, currentOutfit.OutfitLifeStage, outcome.OutfitType);
				OutfitManager.Instance.ChangeCurrentOutfit(characterByGUID, firstOutfitOfType);
			}
		}
		return _normalResult;
	}
}
