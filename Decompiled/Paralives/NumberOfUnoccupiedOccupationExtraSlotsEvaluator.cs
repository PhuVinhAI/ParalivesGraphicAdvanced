using Setting;

public class NumberOfUnoccupiedOccupationExtraSlotsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return false;
		}
		int num = Settings.Get<Occupations>().GetMaxNumberOfExtraSlots(character, data.OccupationIndex) - characterOccupationDataByIndex.Extras.Count;
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return 0f;
		}
		return Settings.Get<Occupations>().GetMaxNumberOfExtraSlots(character, data.OccupationIndex) - characterOccupationDataByIndex.Extras.Count;
	}
}
