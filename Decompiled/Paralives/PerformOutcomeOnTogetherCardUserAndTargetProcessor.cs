using System.Collections.Generic;

public class PerformOutcomeOnTogetherCardUserAndTargetProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.OutcomesToPerform == null)
		{
			return _errorResult;
		}
		OutcomeResult result = new OutcomeResult
		{
			SubResults = new List<OutcomeResult>()
		};
		data.CharacterGUID = data.OtherCharacterGUID;
		data.OtherCharacterGUID = data.TogetherCardTargetGUID;
		Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
		foreach (Outcome outcome2 in outcomesToPerform)
		{
			OutcomeResult item = OutcomeManager.Instance.ProcessOutcome(outcome2, data, ReturnOutcomeResults);
			if (ReturnOutcomeResults)
			{
				result.SubResults.Add(item);
			}
		}
		if (ReturnOutcomeResults)
		{
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "";
		if (outcome.OutcomesToPerform != null)
		{
			Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
			foreach (Outcome outcome2 in outcomesToPerform)
			{
				text = text + OutcomeManager.Instance.GetControlPanelDisplayName(outcome2) + " ";
			}
		}
		return "Perform outcome " + text + "on the together card user and the together card target";
	}
}
