public class RefreshCharacterVisualProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		characterByGUID.Visual.Data.IsMeshCompositionDirty = true;
		characterByGUID.Visual.Data.IsTextureDirty = true;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Refresh character visual";
	}
}
