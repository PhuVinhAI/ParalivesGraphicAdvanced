using Setting;

public class HasNoRelationshipLabelOfSpecificTypeWithAnyoneInGroupEvaluator : ContextEvaluator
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
			if (socialGroupByGUID.CharactersInGroup[i] != data.CharacterGUID && RelationshipManager.Instance.IsRelationshipLabelPresent(socialGroupByGUID.CharactersInGroup[i], data.CharacterGUID, requirement.RelationshipLabel))
			{
				return false;
			}
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			return "Character is not [not set] with anyone with group";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		if (labelByGUID == null)
		{
			return "Character is not [NULL] with anyone with group";
		}
		return "Character is not [" + labelByGUID.DisplayName + "] with anyone with group";
	}
}
