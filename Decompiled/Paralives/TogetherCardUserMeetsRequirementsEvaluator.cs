public class TogetherCardUserMeetsRequirementsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null)
		{
			return false;
		}
		data.CharacterGUID = data.OtherCharacterGUID;
		ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
		foreach (ContextRequirement requirement2 in multipleRequirements)
		{
			if (!ContextEvaluationManager.Instance.Evaluate(requirement2, data))
			{
				return false;
			}
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character using together card meets requirements";
	}
}
