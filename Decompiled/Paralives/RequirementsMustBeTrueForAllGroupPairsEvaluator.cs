using Setting;

public class RequirementsMustBeTrueForAllGroupPairsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null || requirement.MultipleRequirements.Length == 0)
		{
			return false;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count - 1; i++)
		{
			for (int j = i + 1; j < socialGroupByGUID.CharactersInGroup.Count; j++)
			{
				bool flag = false;
				ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
				foreach (ContextRequirement requirement2 in multipleRequirements)
				{
					data.CharacterGUID = socialGroupByGUID.CharactersInGroup[i];
					data.OtherCharacterGUID = socialGroupByGUID.CharactersInGroup[j];
					if (ContextEvaluationManager.Instance.Evaluate(requirement2, data))
					{
						flag = true;
					}
					else if (requirement.MultipleRequirementConditionType == ConditionEvaluation.All)
					{
						return false;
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

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"{requirement.MultipleRequirementConditionType} requirements must be true for all group pairs";
	}
}
