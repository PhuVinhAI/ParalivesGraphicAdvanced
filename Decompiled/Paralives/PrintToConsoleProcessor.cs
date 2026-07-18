using UnityEngine;

public class PrintToConsoleProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		Debug.Log(outcome.TextToPrint);
		return _normalResult;
	}
}
