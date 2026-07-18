using Setting;

public class SetWantAsOfferedOnGenericEmotionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		ulong emotionForGenericWant = WantsManager.Instance.GetEmotionForGenericWant(data.CharacterGUID);
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, emotionForGenericWant))
		{
			return _errorResult;
		}
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, emotionForGenericWant, outcome.NeedToAffect, 0uL, 0uL, 0uL, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Want == 0L)
		{
			return "Set Want [...] As Offered On Generic Emotion";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Set Want [Null] As Offered On Generic Emotion";
		}
		return "Set Want [" + wantByGUID.DisplayName + "] As Offered On Generic Emotion";
	}
}
