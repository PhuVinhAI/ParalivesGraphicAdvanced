using Setting;

public class HasAtLeastOneExpertiseWithLevelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.OccupationExpertises == null)
		{
			return false;
		}
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
		if (occupationByIndex == null || occupationByIndex.Unlockables == null)
		{
			return false;
		}
		PossibleUnlockable[] unlockables = occupationByIndex.Unlockables;
		foreach (PossibleUnlockable possibleUnlockable in unlockables)
		{
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == possibleUnlockable.Unlockable && ComparaisonService.Compare(requirement.Rule, occupationExpertise.Level, requirement.Value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Has at least one expertise with level {requirement.Rule} {requirement.Value}";
	}
}
