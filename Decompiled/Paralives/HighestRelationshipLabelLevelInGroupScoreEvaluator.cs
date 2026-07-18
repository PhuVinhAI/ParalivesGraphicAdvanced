using Setting;

public class HighestRelationshipLabelLevelInGroupScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.RelationshipLabel == 0L)
		{
			return 0f;
		}
		ulong socialGroupGUID = data.SocialGroupGUID;
		SocialGroup socialGroup = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID);
		if (socialGroup == null)
		{
			socialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(data.CharacterGUID);
		}
		if (socialGroup == null)
		{
			return 0f;
		}
		int num = 0;
		foreach (ulong item in socialGroup.CharactersInGroup)
		{
			if (item != data.CharacterGUID)
			{
				AssetCharacterRelationshipLabelData relationshipLabel = RelationshipManager.Instance.GetRelationshipLabel(data.CharacterGUID, item, requirement.RelationshipLabel);
				if (relationshipLabel != null && relationshipLabel.Level > num)
				{
					num = relationshipLabel.Level;
				}
			}
		}
		return num;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "not set";
		if (requirement.RelationshipLabel != 0L)
		{
			RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
			text = ((labelByGUID != null) ? labelByGUID.DisplayName : "null");
		}
		return "Highest [" + text + "] level in group";
	}
}
