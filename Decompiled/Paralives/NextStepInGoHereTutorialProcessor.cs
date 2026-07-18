public class NextStepInGoHereTutorialProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		GoHereTutorialManager.Instance.NextTutorialStep();
		return _normalResult;
	}
}
