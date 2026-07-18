public class HasNoRelationshipLabelOfSpecificTypeWithEveryoneInGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return false;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID.CharactersInGroup.Count < 2)
		{
			return false;
		}
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count; i++)
		{
			if (socialGroupByGUID.CharactersInGroup[i] != data.CharacterGUID && !RelationshipManager.Instance.IsRelationshipLabelPresent(socialGroupByGUID.CharactersInGroup[i], data.CharacterGUID, requirement.RelationshipLabel))
			{
				return true;
			}
		}
		return false;
	}
}
