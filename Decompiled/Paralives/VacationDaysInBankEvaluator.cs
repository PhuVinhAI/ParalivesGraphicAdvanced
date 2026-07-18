public class VacationDaysInBankEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return false;
		}
		return ComparaisonService.Compare(requirement.Rule, characterOccupationDataByIndex.NumberOfVacationDaysAvailable, requirement.Value);
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.Occupations == null || data.OccupationIndex >= character.Data.Occupations.Count)
		{
			return 0f;
		}
		return character.Data.Occupations[data.OccupationIndex].NumberOfVacationDaysAvailable;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character's Vacation Days Are " + requirement.Rule.ToString() + " " + requirement.Value;
	}
}
