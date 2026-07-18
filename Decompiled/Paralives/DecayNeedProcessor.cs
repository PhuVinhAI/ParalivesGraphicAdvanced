using Setting;

public class DecayNeedProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.NeedToAffect == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		float needDecayValue = outcome.NeedDecayValue;
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		NeedManager.Instance.ChangeNeedByValue(outcome.NeedToAffect, character, 0f - needDecayValue);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.NeedToAffect == 0L)
		{
			return $"Decay [No Need Set] by {outcome.NeedDecayValue}";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(outcome.NeedToAffect);
		if (needByGUID == null)
		{
			return $"Decay [null] by {outcome.NeedDecayValue}";
		}
		return $"Decay {needByGUID.DisplayName} by {outcome.NeedDecayValue}";
	}
}
