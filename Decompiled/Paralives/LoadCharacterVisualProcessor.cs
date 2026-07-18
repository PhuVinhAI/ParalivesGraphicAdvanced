public class LoadCharacterVisualProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		CharacterManager.Instance.ReloadCharacterVisual(data.CharacterGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Load character visual";
	}
}
