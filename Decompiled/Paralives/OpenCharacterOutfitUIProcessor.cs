public class OpenCharacterOutfitUIProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		UICharacterOutfits uICharacterOutfits = UI.Get<UICharacterOutfits>(data.PlayerIndex);
		uICharacterOutfits.PlayerOwner = PlayerManager.Instance.GetHybridPlayer(data.PlayerIndex);
		uICharacterOutfits.Show(data.CharacterGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Open Character Outfit UI";
	}
}
