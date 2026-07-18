public class PerformOutcomeSwitchCharacterAndOtherProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.OutcomesToPerform == null || outcome.OutcomesToPerform.Length == 0 || data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		ulong otherCharacterGUID = data.OtherCharacterGUID;
		data.OtherCharacterGUID = data.CharacterGUID;
		data.CharacterGUID = otherCharacterGUID;
		Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
		foreach (Outcome outcome2 in outcomesToPerform)
		{
			OutcomeManager.Instance.ProcessOutcome(outcome2, data, ReturnOutcomeResults);
		}
		return _normalResult;
	}
}
