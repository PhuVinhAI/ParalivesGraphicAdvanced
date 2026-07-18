using Setting;

public class IncreaseExpertiseLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(outcome.Occupation);
		int maxLevel = 0;
		if (occupationByGUID.Unlockables != null)
		{
			PossibleUnlockable[] unlockables = occupationByGUID.Unlockables;
			foreach (PossibleUnlockable possibleUnlockable in unlockables)
			{
				if (possibleUnlockable.Unlockable == outcome.Unlockable)
				{
					maxLevel = possibleUnlockable.MaxLevel;
				}
			}
		}
		foreach (AssetCharacterOccupationUnlockableData occupationExpertise in characterByGUID.Data.OccupationExpertises)
		{
			if (occupationExpertise.OccupationUnlockable == outcome.Unlockable)
			{
				OccupationsManager.Instance.LevelUpUnlockable(characterByGUID, occupationExpertise, maxLevel);
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Unlockable == 0L)
		{
			return "Increase expertise level for [No Unlockable Set]";
		}
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(outcome.Unlockable);
		if (occupationUnlockableByGUID == null)
		{
			return "Increase expertise level for [Null]";
		}
		return "Increase expertise level for " + occupationUnlockableByGUID.DisplayName;
	}
}
