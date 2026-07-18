using Setting;

public class FulfillSingleWantProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Want == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.Wants.Count - 1; num >= 0; num--)
		{
			if (character.Data.Wants[num].WantGUID == outcome.Want)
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
