using System.Collections.Generic;

public class RequirementsAllMustBeTrueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null)
		{
			return false;
		}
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

	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		List<ulong> list = new List<ulong>();
		if (requirement.MultipleRequirements == null)
		{
			return (evaluatesTrue: false, characters: list, hasEvaluatedCharacters: false);
		}
		ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
		foreach (ContextRequirement requirement2 in multipleRequirements)
		{
			(bool, List<ulong>, bool) tuple = ContextEvaluationManager.Instance.EvaluateCharacters(requirement2, data);
			if (tuple.Item1)
			{
				list.AddRange(tuple.Item2);
				continue;
			}
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		return (evaluatesTrue: true, characters: list, hasEvaluatedCharacters: true);
	}
}
