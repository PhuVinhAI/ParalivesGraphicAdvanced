using Setting;

public class RequirementsMustBeTrueForAtLeastOneGroupPairEvaluator : ContextEvaluator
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
			for (int j = 0; j < socialGroupByGUID.CharactersInGroup.Count; j++)
			{
				if (i == j)
				{
					continue;
				}
				ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
				foreach (ContextRequirement requirement2 in multipleRequirements)
				{
					data.CharacterGUID = socialGroupByGUID.CharactersInGroup[i];
					data.OtherCharacterGUID = socialGroupByGUID.CharactersInGroup[j];
					if (ContextEvaluationManager.Instance.Evaluate(requirement2, data))
					{
						if (requirement.MultipleRequirementConditionType == ConditionEvaluation.Any)
						{
							return true;
						}
					}
					else if (requirement.MultipleRequirementConditionType == ConditionEvaluation.All)
					{
						break;
					}
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"{requirement.MultipleRequirementConditionType} requirements must be true for at least one group pair";
	}
}
