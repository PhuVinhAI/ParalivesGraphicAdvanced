public class NumberOfCharactersWithLabelWhoMeetRequirementEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		int num = 0;
		foreach (AssetCharacterRelationshipData relationship in characterByGUID.Data.Relationships)
		{
			bool flag = false;
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == requirement.RelationshipLabel)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				data.CharacterGUID = relationship.With;
				if (ContextEvaluationManager.Instance.Evaluate(requirement.Requirement, data))
				{
					num++;
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}
}
