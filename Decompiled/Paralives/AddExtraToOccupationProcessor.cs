using Setting;

public class AddExtraToOccupationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(characterByGUID, data.OccupationIndex);
		if (characterByGUID == null || characterOccupationDataByIndex == null)
		{
			return _errorResult;
		}
		OccupationsManager.Instance.AddOrLevelUpUnlockable(characterByGUID, characterOccupationDataByIndex.Extras, outcome.Unlockable, data.OccupationIndex);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Unlockable == 0L)
		{
			return "Add unlockable [No Unlockable Set]";
		}
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(outcome.Unlockable);
		if (occupationUnlockableByGUID == null)
		{
			return "Add unlockable [Null]";
		}
		return "Add unlockable " + occupationUnlockableByGUID.DisplayName;
	}
}
