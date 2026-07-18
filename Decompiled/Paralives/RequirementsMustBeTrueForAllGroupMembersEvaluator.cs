using Setting;

public class RequirementsMustBeTrueForAllGroupMembersEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null || requirement.MultipleRequirements.Length == 0)
		{
			return false;
		}
		ulong characterGUID = data.CharacterGUID;
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count; i++)
		{
			if (socialGroupByGUID.CharactersInGroup[i] == characterGUID && requirement.IgnoringSelf)
			{
				continue;
			}
			data.CharacterGUID = socialGroupByGUID.CharactersInGroup[i];
			AssetCharacter character = _assetManager.GetCharacter(socialGroupByGUID.CharactersInGroup[i]);
			bool flag = true;
			bool flag2 = false;
			ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
			foreach (ContextRequirement requirement2 in multipleRequirements)
			{
				bool flag3 = ContextEvaluationManager.Instance.Evaluate(requirement2, data);
				if (!flag3)
				{
					if (requirement.MultipleRequirementConditionType == ConditionEvaluation.All)
					{
						if (data.LogStringBuilder != null)
						{
							data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"\tEvaluating sub-requirement \"{ContextEvaluationManager.Instance.GetEvaluator(requirement2).GetControlPanelDisplayName(requirement2)}\" for character {character.Data.FullName} resulted in {flag3}, failing the all condition", 6702, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
						}
						flag = false;
						break;
					}
					if (data.LogStringBuilder != null)
					{
						data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"\tEvaluating sub-requirement \"{ContextEvaluationManager.Instance.GetEvaluator(requirement2).GetControlPanelDisplayName(requirement2)}\" for character {character.Data.FullName} resulted in {flag3}, not satisfying the any condition", 6707, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
					}
				}
				else if (requirement.MultipleRequirementConditionType == ConditionEvaluation.Any)
				{
					if (data.LogStringBuilder != null)
					{
						data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"\tEvaluating sub-requirement \"{ContextEvaluationManager.Instance.GetEvaluator(requirement2).GetControlPanelDisplayName(requirement2)}\" for character {character.Data.FullName} resulted in {flag3}, satisfying the any condition", 6712, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
					}
					flag2 = true;
					break;
				}
			}
			if ((requirement.MultipleRequirementConditionType == ConditionEvaluation.All && !flag) || (requirement.MultipleRequirementConditionType == ConditionEvaluation.Any && !flag2))
			{
				data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg("\tEvaluating requirement " + GetControlPanelDisplayName(requirement) + " for character " + character.Data.FullName + " resulted in false, failing the requirement", 6721, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
				return false;
			}
		}
		return true;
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
			return "[No requirements set] must be true for all social group members" + text;
		}
		return $"{requirement.MultipleRequirementConditionType} requirements must be true for all social group members{text}";
	}
}
