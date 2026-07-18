using System;

public class HighestScoreInGroupEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Requirement == null)
		{
			return 0f;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			if (data.CharacterGUID == 0L)
			{
				return 0f;
			}
			socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID)));
			if (socialGroupByGUID == null)
			{
				return ContextEvaluationManager.Instance.EvaluateFloat(requirement.Requirement, data);
			}
		}
		float num = float.MinValue;
		ContextData data2 = data.Copy();
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			data2.CharacterGUID = item;
			float num2 = ContextEvaluationManager.Instance.EvaluateFloat(requirement.Requirement, data2);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Highest score of sub-requirement in group";
	}
}
