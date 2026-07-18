using Setting;

public class RequirementsMustBeTrueForAllHouseholdMembersEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null)
		{
			return false;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			data.CharacterGUID = character;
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
			if ((requirement.MultipleRequirementConditionType == ConditionEvaluation.All && !flag) || (requirement.MultipleRequirementConditionType == ConditionEvaluation.Any && !flag2))
			{
				return false;
			}
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"{requirement.MultipleRequirementConditionType} requirements must be true for all household members";
	}
}
