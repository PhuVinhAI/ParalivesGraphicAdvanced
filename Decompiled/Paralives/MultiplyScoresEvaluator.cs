public class MultiplyScoresEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null || requirement.MultipleRequirements.Length < 2)
		{
			return 0f;
		}
		float num = ContextEvaluationManager.Instance.EvaluateFloat(requirement.MultipleRequirements[0], data);
		for (int i = 1; i < requirement.MultipleRequirements.Length; i++)
		{
			num *= ContextEvaluationManager.Instance.EvaluateFloat(requirement.MultipleRequirements[i], data);
		}
		return num;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.MultipleRequirements == null || requirement.MultipleRequirements.Length < 2)
		{
			return "Multiply scores (not enough requirements to multiply)";
		}
		string text = "Multiply ";
		for (int i = 0; i < requirement.MultipleRequirements.Length; i++)
		{
			text += ContextEvaluationManager.Instance.GetControlPanelDisplayName(requirement.MultipleRequirements[i]);
			if (i < requirement.MultipleRequirements.Length - 1)
			{
				text += " with ";
			}
		}
		return text;
	}
}
