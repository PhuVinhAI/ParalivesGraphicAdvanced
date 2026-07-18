public class TriggerAchievementProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		SteamworksService.Instance.Achievement(outcome.AchievementToTrigger);
		return base.Process(outcome, data);
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Trigger Steam Achievement " + outcome.AchievementToTrigger;
	}
}
