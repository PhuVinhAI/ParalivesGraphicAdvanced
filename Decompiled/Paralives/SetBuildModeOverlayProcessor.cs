public class SetBuildModeOverlayProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		UICharacters uICharacters = UI.Get<UICharacters>(data.PlayerIndex);
		if (uICharacters == null)
		{
			return _errorResult;
		}
		uICharacters.SetTutorialBuildModeOverlay(isVisible: true);
		return _normalResult;
	}
}
