using Setting;

public class ChangeToSpecificWorkOutfitProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(characterByGUID, characterByGUID.Data.OccupationIndexToGoTo);
		if (occupationByIndex == null || (occupationByIndex.OutfitType != 0L && occupationByIndex.WorkOutfit != 0L))
		{
			return _errorResult;
		}
		OccupationsManager.Instance.ChangeToWorkOutfit(characterByGUID, occupationByIndex.GUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Change to Work outfit";
	}
}
