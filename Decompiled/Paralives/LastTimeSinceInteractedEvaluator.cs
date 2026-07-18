public class LastTimeSinceInteractedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacterRelationshipData relationshipBetweenCharacters = RelationshipManager.Instance.GetRelationshipBetweenCharacters(data.CharacterGUID, data.OtherCharacterGUID);
		if (relationshipBetweenCharacters == null || relationshipBetweenCharacters.TimestampOfLastInteracted == 0f)
		{
			return false;
		}
		float value = ParaTime.TotalMinutes - relationshipBetweenCharacters.TimestampOfLastInteracted;
		return ComparaisonService.Compare(requirement.Rule, value, requirement.MinutesValue);
	}
}
