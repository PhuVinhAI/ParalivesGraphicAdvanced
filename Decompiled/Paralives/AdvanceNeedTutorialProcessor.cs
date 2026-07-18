public class AdvanceNeedTutorialProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		NeedsTutorialManager.Instance.AdvanceTutorial();
		return _normalResult;
	}
}
