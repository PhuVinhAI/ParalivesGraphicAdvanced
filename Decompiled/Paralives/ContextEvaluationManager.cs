using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public sealed class ContextEvaluationManager
{
	private static readonly Lazy<ContextEvaluationManager> lazy = new Lazy<ContextEvaluationManager>(() => new ContextEvaluationManager());

	private Dictionary<ContextRequirementType, ContextEvaluator> _evaluators = new Dictionary<ContextRequirementType, ContextEvaluator>();

	public static ContextEvaluationManager Instance => lazy.Value;

	private ContextEvaluationManager()
	{
		foreach (Type item in (from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where typeof(ContextEvaluator).IsAssignableFrom(p)
			select p).ToList())
		{
			if (!(item == typeof(ContextEvaluator)))
			{
				_evaluators.Add(EnumService.Parse<ContextRequirementType>(item.ToString().Replace("Evaluator", "")), (ContextEvaluator)Activator.CreateInstance(item));
			}
		}
	}

	public bool Evaluate(ContextRequirement[] requirements, ContextData data)
	{
		if (requirements == null)
		{
			return true;
		}
		if (data.LogStringBuilder != null)
		{
			var (result, msg) = EvaluateWithResultString(requirements, data);
			data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg(msg, 38, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
			return result;
		}
		foreach (ContextRequirement requirement in requirements)
		{
			if (!Evaluate(requirement, data))
			{
				return false;
			}
		}
		return true;
	}

	private (bool, string) EvaluateWithResultString(ContextRequirement[] requirements, ContextData data)
	{
		if (requirements == null)
		{
			return (true, "No requirements to evaluate");
		}
		for (int i = 0; i < requirements.Length; i++)
		{
			var (flag, arg) = EvaluateWithResultString(requirements[i], data);
			if (!flag)
			{
				return (false, $"{i + 1}/{requirements.Length}- {arg}");
			}
		}
		return (true, "");
	}

	public bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ContextEvaluator evaluator = GetEvaluator(requirement);
		if (evaluator == null)
		{
			return false;
		}
		LogStringBuilder logStringBuilder = data.LogStringBuilder;
		data.LogStringBuilder = logStringBuilder?.ForSubFunction();
		bool flag = evaluator.Evaluate(requirement, data);
		bool flag2 = (flag ? requirement.MustBeTrue : (!requirement.MustBeTrue));
		if (flag2)
		{
			data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsgGood(string.Format("Evaluating {0} was {1} and the requirement is {2} so the result is {3}", evaluator.GetControlPanelDisplayName(requirement), flag, requirement.MustBeTrue ? "to be true" : "to be false", flag2), 78, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		else
		{
			data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsgError(string.Format("Evaluating {0} was {1} and the requirement is {2} so the result is {3}", evaluator.GetControlPanelDisplayName(requirement), flag, requirement.MustBeTrue ? "to be true" : "to be false", flag2), 80, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		data.LogStringBuilder = logStringBuilder;
		return flag2;
	}

	public (bool, string) EvaluateWithResultString(ContextRequirement requirement, ContextData data)
	{
		data.LogStringBuilder = new LogStringBuilder();
		ContextEvaluator evaluator = GetEvaluator(requirement);
		if (evaluator == null)
		{
			return (false, "Undefined evaluator for " + requirement.Type);
		}
		data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg("Evaluating " + evaluator.GetControlPanelDisplayName(requirement), 93, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		LogStringBuilder logStringBuilder = data.LogStringBuilder;
		data.LogStringBuilder = logStringBuilder?.ForSubFunction();
		bool num = evaluator.Evaluate(requirement, data);
		data.LogStringBuilder = logStringBuilder;
		if (num == requirement.MustBeTrue)
		{
			return (true, $"Sucess : \n{data.LogStringBuilder}");
		}
		return (false, $"FAILED : \n{data.LogStringBuilder}");
	}

	public (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		ContextEvaluator evaluator = GetEvaluator(requirement);
		if (evaluator == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		evaluator.MustFlag = true;
		(bool, float) tuple = evaluator.EvaluateSince(requirement, data);
		return (evaluatesTrue: tuple.Item1 ? requirement.MustBeTrue : (!requirement.MustBeTrue), progress: tuple.Item2);
	}

	public float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		return GetEvaluator(requirement)?.EvaluateFloat(requirement, data) ?? 0f;
	}

	public (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		ContextEvaluator evaluator = GetEvaluator(requirement);
		if (evaluator == null)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		(bool, List<ulong>, bool) tuple = evaluator.EvaluateCharacters(requirement, data);
		return (evaluatesTrue: tuple.Item1 ? requirement.MustBeTrue : (!requirement.MustBeTrue), characters: tuple.Item2, hasEvaluatedCharacters: tuple.Item3);
	}

	public (bool evaluatesTrue, ulong skinGUID) EvaluateSkin(ContextRequirement requirement, ContextData data)
	{
		ContextEvaluator evaluator = GetEvaluator(requirement);
		if (evaluator == null)
		{
			return (evaluatesTrue: false, skinGUID: 0uL);
		}
		(bool, ulong) tuple = evaluator.EvaluateSkin(requirement, data);
		return (evaluatesTrue: tuple.Item1 ? requirement.MustBeTrue : (!requirement.MustBeTrue), skinGUID: tuple.Item2);
	}

	public string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		ContextEvaluator evaluator = GetEvaluator(requirement);
		if (evaluator == null)
		{
			return "Undefined";
		}
		return evaluator.GetControlPanelDisplayName(requirement) + (requirement.MustBeTrue ? "" : " = FALSE");
	}

	public ContextEvaluator GetEvaluator(ContextRequirement requirement)
	{
		if (requirement == null)
		{
			Debug.LogError("Requirement is null");
			return null;
		}
		if (!_evaluators.ContainsKey(requirement.Type))
		{
			Debug.LogError("No evaluator class found for type " + requirement.Type);
			return null;
		}
		return _evaluators[requirement.Type];
	}
}
