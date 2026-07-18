public class StartCameraTutorialProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		CameraTutorialManager.Instance.StartTutorial();
		return _normalResult;
	}
}
