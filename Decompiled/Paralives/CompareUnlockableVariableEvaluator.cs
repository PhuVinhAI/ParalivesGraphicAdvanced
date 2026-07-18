public class CompareUnlockableVariableEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null || characterOccupationDataByIndex.Extras == null)
		{
			return false;
		}
		foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
		{
			if (extra.OccupationUnlockable == requirement.OccupationUnlockable)
			{
				return ComparaisonService.Compare(requirement.Rule, extra.Value, requirement.Value);
			}
		}
		return false;
	}
}
