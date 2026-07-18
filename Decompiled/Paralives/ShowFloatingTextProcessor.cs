using Setting;

public class ShowFloatingTextProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.FloatingTextProfile == 0L)
		{
			return _errorResult;
		}
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(outcome.FloatingTextProfile, TranslationManager.Get(outcome.FloatingTextTranslationKey));
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.FloatingTextProfile == 0L)
		{
			return "Show floating text '" + TranslationManager.Get(outcome.FloatingTextTranslationKey) + "' [No profile set]";
		}
		if (Settings.Get<FloatingText>().GetProfile(outcome.FloatingTextProfile) == null)
		{
			return "Show floating text '" + TranslationManager.Get(outcome.FloatingTextTranslationKey) + "' [NULL profile]";
		}
		return "Show floating text '" + TranslationManager.Get(outcome.FloatingTextTranslationKey) + "'";
	}
}
