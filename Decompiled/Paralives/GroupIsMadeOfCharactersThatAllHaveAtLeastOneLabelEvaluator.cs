using Setting;

public class GroupIsMadeOfCharactersThatAllHaveAtLeastOneLabelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MustHaveAtLeastOneOfTheseLabels == null || requirement.MustHaveAtLeastOneOfTheseLabels.Length == 0)
		{
			return false;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID)));
		}
		if (socialGroupByGUID == null || socialGroupByGUID.CharactersInGroup.Count < 2)
		{
			return false;
		}
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count - 1; i++)
		{
			bool flag = false;
			for (int j = i + 1; j < socialGroupByGUID.CharactersInGroup.Count; j++)
			{
				if (flag)
				{
					continue;
				}
				UlongAndGuid[] mustHaveAtLeastOneOfTheseLabels = requirement.MustHaveAtLeastOneOfTheseLabels;
				foreach (UlongAndGuid ulongAndGuid in mustHaveAtLeastOneOfTheseLabels)
				{
					if (!flag && RelationshipManager.Instance.IsRelationshipLabelPresent(socialGroupByGUID.CharactersInGroup[i], socialGroupByGUID.CharactersInGroup[j], ulongAndGuid))
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.MustHaveAtLeastOneOfTheseLabels == null || requirement.MustHaveAtLeastOneOfTheseLabels.Length == 0)
		{
			return "Social group made ONLY of characters with labels [not set]";
		}
		string text = " ";
		UlongAndGuid[] mustHaveAtLeastOneOfTheseLabels = requirement.MustHaveAtLeastOneOfTheseLabels;
		foreach (UlongAndGuid ulongAndGuid in mustHaveAtLeastOneOfTheseLabels)
		{
			RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(ulongAndGuid);
			text = ((labelByGUID != null) ? (text + labelByGUID.DisplayName + " ") : (text + "NULL "));
		}
		return "Social group made ONLY of characters with label" + ((requirement.MustHaveAtLeastOneOfTheseLabels.Length > 1) ? "s" : "") + " [" + text + "]";
	}
}
