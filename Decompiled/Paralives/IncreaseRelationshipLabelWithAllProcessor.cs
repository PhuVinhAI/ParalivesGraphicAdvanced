public class IncreaseRelationshipLabelWithAllProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.LabelToAffect == 0L || data.CharacterGUID == 0L || outcome.LabelToImprove == 0L)
		{
			return _errorResult;
		}
		foreach (AssetCharacterRelationshipData relationship in AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.Relationships)
		{
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == outcome.LabelToAffect)
				{
					RelationshipManager.Instance.IncrementLabelLevel(data.CharacterGUID, relationship.With, outcome.LabelToImprove, outcome.Increment, canLevelSymmetricalRelationship: true);
				}
			}
		}
		return _normalResult;
	}
}
