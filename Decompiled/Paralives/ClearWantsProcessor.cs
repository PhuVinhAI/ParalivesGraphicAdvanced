using Setting;

public class ClearWantsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (character.Data.Wants.Count > 0)
		{
			foreach (AssetCharacterWantData want in character.Data.Wants)
			{
				if (!want.IsPinned)
				{
					WantsManager.Instance.SetWantStatus(character, want, AssetCharacterWantStatus.Cancelled);
				}
			}
			if (PlayerManager.Instance.HybridPlayer1.Player.GetSelectedCharacterGUID() == data.CharacterGUID)
			{
				UI.Get<UIThoughts>(0).ShowWantsResetBecauseOfSleep();
				Settings.Get<Audio>().LiveMode.AudioWantDelete.Play();
			}
		}
		character.Data.BrainLogicForWantsUsedToday.Clear();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Clear all unpinned wants";
	}
}
