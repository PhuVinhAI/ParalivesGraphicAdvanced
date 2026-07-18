using Setting;

public class NumberOfExpertisesWithLevelEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.OccupationExpertises == null)
		{
			return 0f;
		}
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
		if (occupationByIndex == null || occupationByIndex.Unlockables == null)
		{
			return 0f;
		}
		int num = 0;
		PossibleUnlockable[] unlockables = occupationByIndex.Unlockables;
		foreach (PossibleUnlockable possibleUnlockable in unlockables)
		{
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == possibleUnlockable.Unlockable && ComparaisonService.Compare(requirement.Rule, occupationExpertise.Level, requirement.Value))
				{
					num++;
				}
			}
		}
		return num;
	}
}
