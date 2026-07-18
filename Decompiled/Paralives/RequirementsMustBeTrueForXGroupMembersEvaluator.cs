using System.Collections.Generic;
using Setting;

public class RequirementsMustBeTrueForXGroupMembersEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return EvaluateCharacters(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null || requirement.MultipleRequirements.Length == 0)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		List<ulong> list = new List<ulong>();
		ulong characterGUID = data.CharacterGUID;
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(AssetManager.Instance.GetCharacter(characterGUID)));
		}
		if (socialGroupByGUID == null)
		{
			return (evaluatesTrue: false, characters: list, hasEvaluatedCharacters: false);
		}
		int num = 0;
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count; i++)
		{
			if (socialGroupByGUID.CharactersInGroup[i] == characterGUID && requirement.IgnoringSelf)
			{
				continue;
			}
			data.CharacterGUID = socialGroupByGUID.CharactersInGroup[i];
			data.OtherCharacterGUID = characterGUID;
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
				num++;
				list.Add(socialGroupByGUID.CharactersInGroup[i]);
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), characters: list, hasEvaluatedCharacters: true);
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
			return $"[No requirements set] must be true for {requirement.Rule} {requirement.Value} social group members{text}";
		}
		return $"{requirement.MultipleRequirementConditionType} requirements must be true for {requirement.Rule} {requirement.Value} social group members{text}";
	}
}
