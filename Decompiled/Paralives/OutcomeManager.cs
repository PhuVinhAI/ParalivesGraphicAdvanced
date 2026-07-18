using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public sealed class OutcomeManager
{
	private static readonly Lazy<OutcomeManager> _lazy = new Lazy<OutcomeManager>(() => new OutcomeManager());

	private Dictionary<OutcomeType, OutcomeProcessor> _processors = new Dictionary<OutcomeType, OutcomeProcessor>();

	private OutcomeResult _errorResult = new OutcomeResult
	{
		ResultType = OutcomeResultTypes.Error
	};

	public static OutcomeManager Instance => _lazy.Value;

	private OutcomeManager()
	{
		foreach (Type item in (from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where typeof(OutcomeProcessor).IsAssignableFrom(p)
			select p).ToList())
		{
			if (!(item == typeof(OutcomeProcessor)))
			{
				string text = item.ToString().Replace("Processor", "");
				if (EnumService.TryParse<OutcomeType>(text, out var result))
				{
					_processors.Add(result, (OutcomeProcessor)Activator.CreateInstance(item));
				}
				else
				{
					Debug.LogError("Outcome type " + text + " is not a valid outcome type");
				}
			}
		}
	}

	public OutcomeProcessor GetProcessor(Outcome outcome)
	{
		if (outcome == null)
		{
			return null;
		}
		if (!_processors.ContainsKey(outcome.Type))
		{
			return null;
		}
		return _processors[outcome.Type];
	}

	public OutcomeResult ProcessOutcome(Outcome outcome, OutcomeData data, bool returnResults = false)
	{
		OutcomeProcessor processor = GetProcessor(outcome);
		if (processor == null)
		{
			return _errorResult;
		}
		Logger<OutcomeManager>.GetLogger()?.LogOutcome(outcome, data, $"Processing outcome of type {outcome.Type} at {outcome.Timing}.", "ProcessOutcome", 50, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs");
		processor.ReturnOutcomeResults = returnResults;
		return processor.Process(outcome, data);
	}

	public string GetControlPanelDisplayName(Outcome outcome)
	{
		OutcomeProcessor processor = GetProcessor(outcome);
		if (processor == null)
		{
			return "Nothing";
		}
		return processor.GetControlPanelDisplayName(outcome);
	}
}
