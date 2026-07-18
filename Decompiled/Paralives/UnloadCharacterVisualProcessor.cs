public class UnloadCharacterVisualProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		CharacterManager.Instance.UnloadCharacterVisual(data.CharacterGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Unload character visual";
	}
}
