using Setting;

public class HasOnlyDefaultRelationshipLabelWithEveryoneElseInGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (AssetManager.Instance.GetCharacter(data.CharacterGUID) == null)
		{
			return false;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return false;
		}
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (item == data.CharacterGUID)
			{
				continue;
			}
			AssetCharacterRelationshipData relationshipBetweenCharacters = RelationshipManager.Instance.GetRelationshipBetweenCharacters(data.CharacterGUID, item);
			if (relationshipBetweenCharacters == null)
			{
				continue;
			}
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationshipBetweenCharacters.RelationshipLabelData)
			{
				bool flag = false;
				DefaultRelationshipLabel[] defaultRelationshipLabels = relationshipLabels.DefaultRelationshipLabels;
				foreach (DefaultRelationshipLabel defaultRelationshipLabel in defaultRelationshipLabels)
				{
					if (relationshipLabelDatum.LabelGUID == defaultRelationshipLabel.Label)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
		}
		return true;
	}
}
