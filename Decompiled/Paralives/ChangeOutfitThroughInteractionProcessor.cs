public class ChangeOutfitThroughInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (data.Interaction.OutfitTypeGUID == 0L)
		{
			return _errorResult;
		}
		SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(characterByGUID);
		if (currentOutfit.OutfitType == data.Interaction.OutfitTypeGUID)
		{
			return _normalResult;
		}
		SaveDataCharacterOutfit randomOutfitOfType = OutfitManager.Instance.GetRandomOutfitOfType(characterByGUID, currentOutfit.OutfitLifeStage, data.Interaction.OutfitTypeGUID);
		if (randomOutfitOfType != null)
		{
			OutfitManager.Instance.ChangeCurrentOutfit(characterByGUID, randomOutfitOfType.GUID);
		}
		else
		{
			ulong firstOutfitOfType = OutfitManager.Instance.GetFirstOutfitOfType(characterByGUID, currentOutfit.OutfitLifeStage, data.Interaction.OutfitTypeGUID);
			OutfitManager.Instance.ChangeCurrentOutfit(characterByGUID, firstOutfitOfType);
		}
		return _normalResult;
	}
}
