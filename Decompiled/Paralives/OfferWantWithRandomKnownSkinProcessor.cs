using Setting;

public class OfferWantWithRandomKnownSkinProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		ulong emotionGUID = ((!outcome.IsGenericEmotion) ? outcome.Emotion : WantsManager.Instance.GetEmotionForGenericWant(data.CharacterGUID));
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, emotionGUID))
		{
			return _errorResult;
		}
		ulong randomKnownSkin = Settings.Get<Skins>().GetRandomKnownSkin(outcome.ItemSkinType, data.CharacterGUID);
		if (randomKnownSkin == 0L)
		{
			return _errorResult;
		}
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, emotionGUID, 0uL, 0uL, randomKnownSkin, 0uL, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = (outcome.IsGenericEmotion ? "on Generic Emotion" : "");
		SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(outcome.ItemSkinType);
		string text2 = ((skinTypeByGUID != null) ? skinTypeByGUID.DisplayName : "[NULL]");
		if (outcome.Want == 0L)
		{
			return "Offer Want [...] With Random Known Skin Of Type " + text2 + " " + text;
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Offer Want [NULL] With Random Known Skin Of Type " + text2 + " " + text;
		}
		return "Offer Want [" + wantByGUID.DisplayName + "] With Random Known Skin Of Type " + text2 + " " + text;
	}
}
