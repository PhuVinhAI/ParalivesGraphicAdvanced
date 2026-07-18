public class NumberOfRelationshipsNotInHouseholdEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		int num = 0;
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			AssetCharacter character2 = _assetManager.GetCharacter(relationship.With);
			if (character2 != null && !character2.IsInHousehold)
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}
}
