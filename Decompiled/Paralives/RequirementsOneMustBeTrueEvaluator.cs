using System.Collections.Generic;

public class RequirementsOneMustBeTrueEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = 0f;
		ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
		foreach (ContextRequirement requirement2 in multipleRequirements)
		{
			(bool, float) tuple = ContextEvaluationManager.Instance.EvaluateSince(requirement2, data);
			if (tuple.Item2 > num)
			{
				num = tuple.Item2;
			}
			if (tuple.Item1)
			{
				return (evaluatesTrue: tuple.Item1, progress: tuple.Item2);
			}
		}
		return (evaluatesTrue: false, progress: num);
	}

	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null)
		{
			return false;
		}
		ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
		foreach (ContextRequirement requirement2 in multipleRequirements)
		{
			if (ContextEvaluationManager.Instance.Evaluate(requirement2, data))
			{
				return true;
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		List<ulong> list = new List<ulong>();
		if (requirement.MultipleRequirements == null)
		{
			return (evaluatesTrue: false, characters: list, hasEvaluatedCharacters: false);
		}
		bool item = false;
		ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
		foreach (ContextRequirement requirement2 in multipleRequirements)
		{
			(bool, List<ulong>, bool) tuple = ContextEvaluationManager.Instance.EvaluateCharacters(requirement2, data);
			if (tuple.Item1)
			{
				list.AddRange(tuple.Item2);
				item = true;
			}
		}
		return (evaluatesTrue: item, characters: list, hasEvaluatedCharacters: true);
	}
}
