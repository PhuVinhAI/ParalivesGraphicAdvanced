using Setting;

public class RequirementsMustBeTrueForMajorityOfGroupMembersEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null || requirement.MultipleRequirements.Length == 0)
		{
			return false;
		}
		ulong characterGUID = data.CharacterGUID;
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		float num = 0f;
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count; i++)
		{
			if (socialGroupByGUID.CharactersInGroup[i] == characterGUID && requirement.IgnoringSelf)
			{
				continue;
			}
			data.CharacterGUID = socialGroupByGUID.CharactersInGroup[i];
			bool flag = true;
			bool flag2 = false;
			ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
			foreach (ContextRequirement requirement2 in multipleRequirements)
			{
				if (!ContextEvaluationManager.Instance.Evaluate(requirement2, data))
				{
					if (requirement.MultipleRequirementConditionType == ConditionEvaluation.All)
					{
						flag = false;
						break;
					}
				}
				else if (requirement.MultipleRequirementConditionType == ConditionEvaluation.Any)
				{
					flag2 = true;
					break;
				}
			}
			if ((requirement.MultipleRequirementConditionType == ConditionEvaluation.All && flag) || (requirement.MultipleRequirementConditionType == ConditionEvaluation.Any && flag2))
			{
				num += 1f;
			}
		}
		return num >= (float)socialGroupByGUID.CharactersInGroup.Count / 2f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "";
		if (requirement.IgnoringSelf)
		{
			text = " (ignoring self)";
		}
		if (requirement.MultipleRequirements == null || requirement.MultipleRequirements.Length == 0)
		{
			return "[No requirements set] must be true for a majority of social group members" + text;
		}
		return $"{requirement.MultipleRequirementConditionType} requirements must be true for a majority of social group members{text}";
	}
}
