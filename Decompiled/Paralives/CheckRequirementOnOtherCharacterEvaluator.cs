public class CheckRequirementOnOtherCharacterEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (data.OtherCharacterGUID == 0L)
		{
			return 0f;
		}
		data.CharacterGUID = data.OtherCharacterGUID;
		data.OtherCharacterGUID = 0uL;
		return ContextEvaluationManager.Instance.EvaluateFloat(requirement.Requirement, data);
	}

	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.OtherCharacterGUID == 0L || data.CharacterGUID == data.OtherCharacterGUID)
		{
			return true;
		}
		data.CharacterGUID = data.OtherCharacterGUID;
		data.OtherCharacterGUID = 0uL;
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (data.LogStringBuilder != null)
		{
			data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg(string.Format("CheckRequirementOnOtherCharacter - Evaluating \"{0}\" for other Character {1} ({2}) instead of main Character.", ContextEvaluationManager.Instance.GetEvaluator(requirement.Requirement).GetControlPanelDisplayName(requirement.Requirement), data.CharacterGUID, (characterByGUID != null) ? characterByGUID.Data.FullName : "Null"), 10725, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		return ContextEvaluationManager.Instance.Evaluate(requirement.Requirement, data);
	}
}
