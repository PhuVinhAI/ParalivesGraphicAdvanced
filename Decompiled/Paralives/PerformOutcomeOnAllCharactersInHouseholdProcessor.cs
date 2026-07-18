using System.Collections.Generic;

public class PerformOutcomeOnAllCharactersInHouseholdProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.OutcomesToPerform == null || outcome.OutcomesToPerform.Length == 0)
		{
			return _errorResult;
		}
		AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(data.CharacterGUID);
		if (householdOfCharacter == null)
		{
			return _errorResult;
		}
		OutcomeResult result = new OutcomeResult
		{
			SubResults = new List<OutcomeResult>()
		};
		ulong characterGUID = data.CharacterGUID;
		foreach (ulong character in householdOfCharacter.Data.Characters)
		{
			if (outcome.IgnoringSelf && character == characterGUID)
			{
				continue;
			}
			data.CharacterGUID = character;
			Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
			foreach (Outcome outcome2 in outcomesToPerform)
			{
				OutcomeResult item = OutcomeManager.Instance.ProcessOutcome(outcome2, data, ReturnOutcomeResults);
				if (ReturnOutcomeResults)
				{
					result.SubResults.Add(item);
				}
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
		string text = (outcome.IgnoringSelf ? " (ignoring self)" : "");
		return "Perform outcomes on all characters in household" + text;
	}
}
