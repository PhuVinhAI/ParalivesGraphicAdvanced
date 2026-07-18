public class ChangeToSpecificOutfitProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		if (outcome.SpecificOutfit == 0L)
		{
			return _errorResult;
		}
		AssetOutfit assetOfType = AssetManager.Instance.GetAssetOfType<AssetOutfit>(outcome.SpecificOutfit);
		OutfitManager.Instance.EquipPremadeOutfitTemporary(characterByGUID, assetOfType);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Change to specific outfit";
	}
}
