public class SkillLevelAppropriateForOccupationRankScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.Occupations == null || character.Data.Occupations.Count <= data.OccupationIndex)
		{
			return 0f;
		}
		if (OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex) == null)
		{
			return 0f;
		}
		return OccupationsManager.Instance.GetMinimumScoreForAppropriateSkillLevel(character, data.OccupationIndex).score;
	}
}
