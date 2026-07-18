using Setting;

public class SetNeedProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.NeedToAffect == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		NeedManager.Instance.SetNeedToValue(outcome.NeedToAffect, AssetManager.Instance.GetCharacter(data.CharacterGUID), outcome.NeedValue);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.NeedToAffect == 0L)
		{
			return $"Set need [No Need Set] to {outcome.NeedValue}";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(outcome.NeedToAffect);
		if (needByGUID == null)
		{
			return $"Set need [null] to {outcome.NeedValue}";
		}
		return $"Set need {needByGUID.DisplayName} to {outcome.NeedValue}";
	}
}
