using Setting;

public class FulfillPairWantProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Want == 0L)
		{
			return _errorResult;
		}
		if (Settings.Get<Wants>().GetWantByGUID(outcome.Want).Target == WantTarget.OtherCharacter && data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.Wants.Count - 1; num >= 0; num--)
		{
			AssetCharacterWantData assetCharacterWantData = character.Data.Wants[num];
			if (assetCharacterWantData.WantGUID == outcome.Want && assetCharacterWantData.CharacterTargetGUID == data.OtherCharacterGUID)
			{
				WantsManager.Instance.CompleteWant(character, num);
				return _normalResult;
			}
		}
		return _errorResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Want == 0L)
		{
			return "Fulfill want [Not set]";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Fulfill want [null]";
		}
		return "Fulfill want " + wantByGUID.DisplayName;
	}
}
