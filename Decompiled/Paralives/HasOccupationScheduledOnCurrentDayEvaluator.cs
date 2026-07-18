public class HasOccupationScheduledOnCurrentDayEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if ((requirement.OnlyCheckActiveOccupations && !assetCharacterOccupationData.IsActive) || requirement.WithOccupationRequirements == null)
			{
				continue;
			}
			ContextRequirement[] withOccupationRequirements = requirement.WithOccupationRequirements;
			foreach (ContextRequirement requirement2 in withOccupationRequirements)
			{
				if (ContextEvaluationManager.Instance.Evaluate(requirement2, new ContextData
				{
					CharacterGUID = data.CharacterGUID,
					OccupationIndex = i
				}) && OccupationsManager.Instance.HasOccupationScheduledToday(character, i))
				{
					return true;
				}
			}
		}
		return false;
	}
}
