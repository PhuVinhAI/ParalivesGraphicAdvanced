public class UnlockableVariableScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null || characterOccupationDataByIndex.Extras == null)
		{
			return 0f;
		}
		foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
		{
			if (extra.OccupationUnlockable == data.UnlockableGUID)
			{
				return extra.Value;
			}
		}
		return 0f;
	}
}
