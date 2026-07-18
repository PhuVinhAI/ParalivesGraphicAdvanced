public class NumberOfCharactersInGroupThatMeetsRequirementsScore : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID)));
		}
		if (socialGroupByGUID == null)
		{
			return 0f;
		}
		int num = 0;
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			data.CharacterGUID = item;
			bool flag = true;
			if (requirement.MultipleRequirements != null)
			{
				ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
				foreach (ContextRequirement requirement2 in multipleRequirements)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(requirement2, data))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				num++;
			}
		}
		return (float)num * requirement.Value;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of characters in social group that meets requirements * {requirement.Value}";
	}
}
