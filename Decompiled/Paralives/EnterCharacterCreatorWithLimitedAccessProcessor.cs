public class EnterCharacterCreatorWithLimitedAccessProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(data.PlayerIndex);
		PlayerManager.Instance.Players[data.PlayerIndex].LimitedCharacterCreatorAccess = outcome.LimitedCharacterCreatorAccess;
		uITransitionFade.ActionFadedIn = delegate
		{
			PlayerSelectionManager.SwitchCharacterInEditon(data.PlayerIndex, data.CharacterGUID);
		};
		uITransitionFade.Show();
		return _normalResult;
	}
}
