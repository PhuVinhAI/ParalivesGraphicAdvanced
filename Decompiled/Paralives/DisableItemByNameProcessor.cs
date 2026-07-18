using UnityEngine;

public class DisableItemByNameProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		GameObject.Find(outcome.Name)?.SetActive(value: false);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Disable item of name" + outcome.Name;
	}
}
