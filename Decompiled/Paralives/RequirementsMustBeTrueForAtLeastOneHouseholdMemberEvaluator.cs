using System.Collections.Generic;
using Setting;

public class RequirementsMustBeTrueForAtLeastOneHouseholdMemberEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return EvaluateCharacters(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		List<ulong> list = new List<ulong>();
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		ulong characterGUID = data.CharacterGUID;
		foreach (ulong item in characters)
		{
			if (requirement.IgnoringSelf && item == characterGUID)
			{
				continue;
			}
			data.CharacterGUID = item;
			data.OtherCharacterGUID = characterGUID;
			data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"Evaluating requirements for character {item}", 5906, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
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
				list.Add(item);
			}
		}
		return (evaluatesTrue: list.Count > 0, characters: list, hasEvaluatedCharacters: true);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return string.Format("{0} requirements must be true for at least one household member{1}", requirement.MultipleRequirementConditionType, requirement.IgnoringSelf ? " (ignoring self)" : "");
	}
}
