public class NumberOfDaysOfSeniorityEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return 0f;
		}
		return (ParaTime.TotalMinutes - characterOccupationDataByIndex.StartTimestamp) / 1440f;
	}
}
