using Setting;

public class GroupContainsAtLeastOnePairWithoutLabelEvaluator : ContextEvaluator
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
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count - 1; i++)
		{
			for (int j = i + 1; j < socialGroupByGUID.CharactersInGroup.Count; j++)
			{
				if (!RelationshipManager.Instance.IsRelationshipLabelPresent(socialGroupByGUID.CharactersInGroup[i], socialGroupByGUID.CharactersInGroup[j], requirement.RelationshipLabel))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			return "Social group contains at least one pair without relationship label [not set]";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		if (labelByGUID == null)
		{
			return "Social group contains at least one pair without relationship label [NULL]";
		}
		return "Social group contains at least one pair without relationship label [" + labelByGUID.DisplayName + "]";
	}
}
