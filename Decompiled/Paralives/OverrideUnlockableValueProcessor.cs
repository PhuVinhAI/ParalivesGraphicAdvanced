using Setting;

public class OverrideUnlockableValueProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return _errorResult;
		}
		foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
		{
			if (extra.OccupationUnlockable == outcome.Unlockable)
			{
				extra.Value = outcome.UnlockableValue;
				character.IsSaveDirty = true;
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(outcome.Unlockable);
		string arg = ((occupationUnlockableByGUID == null) ? "[No extra]" : occupationUnlockableByGUID.DisplayName);
		return $"Override {arg} value with {outcome.UnlockableValue}";
	}
}
