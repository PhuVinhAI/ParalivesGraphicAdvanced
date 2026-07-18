using Setting;

public class AddPairWantProcessor : OutcomeProcessor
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
		AssetCharacterWantData item = new AssetCharacterWantData
		{
			CharacterTargetGUID = data.OtherCharacterGUID,
			Timestamp = ParaTime.TotalMinutes,
			WantGUID = outcome.Want
		};
		AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.Wants.Add(item);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Want == 0L)
		{
			return "Add pair want [Not set]";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Add pair want [null]";
		}
		return "Add pair want " + wantByGUID.DisplayName;
	}
}
