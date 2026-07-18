public class SwitchCharacterAndOtherCharacterForRequirementEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		ulong characterGUID = data.CharacterGUID;
		ulong otherCharacterGUID = data.OtherCharacterGUID;
		if (otherCharacterGUID != 0L)
		{
			data.CharacterGUID = otherCharacterGUID;
			data.OtherCharacterGUID = characterGUID;
		}
		if (data.LogStringBuilder != null)
		{
			data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"\tSwitching Characters, \"{ContextEvaluationManager.Instance.GetEvaluator(requirement.Requirement).GetControlPanelDisplayName(requirement.Requirement)}\" will now be evaluated for Character {otherCharacterGUID} instead of {characterGUID}", 10665, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		return ContextEvaluationManager.Instance.EvaluateFloat(requirement.Requirement, data);
	}

	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ulong characterGUID = data.CharacterGUID;
		ulong num = (data.CharacterGUID = data.OtherCharacterGUID);
		data.OtherCharacterGUID = characterGUID;
		if (data.LogStringBuilder != null)
		{
			data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"\tSwitching Characters, \"{ContextEvaluationManager.Instance.GetEvaluator(requirement.Requirement).GetControlPanelDisplayName(requirement.Requirement)}\" will now be evaluated for Character {num} instead of {characterGUID}", 10678, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		return ContextEvaluationManager.Instance.Evaluate(requirement.Requirement, data);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		ulong characterGUID = data.CharacterGUID;
		ulong num = (data.CharacterGUID = data.OtherCharacterGUID);
		data.OtherCharacterGUID = characterGUID;
		if (data.LogStringBuilder != null)
		{
			data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"\tSwitching Characters, \"{ContextEvaluationManager.Instance.GetEvaluator(requirement.Requirement).GetControlPanelDisplayName(requirement.Requirement)}\" will now be evaluated for Character {num} instead of {characterGUID}", 10691, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		return ContextEvaluationManager.Instance.EvaluateSince(requirement.Requirement, data);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Switch characters for: " + ContextEvaluationManager.Instance.GetControlPanelDisplayName(requirement.Requirement);
	}
}
