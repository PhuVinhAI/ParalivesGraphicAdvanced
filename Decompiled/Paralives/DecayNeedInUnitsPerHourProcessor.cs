using Setting;

public class DecayNeedInUnitsPerHourProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.NeedToAffect == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		float decayValue = outcome.NeedDecayValue;
		if (outcome.BasedOnVariable)
		{
			decayValue = ContextEvaluationManager.Instance.EvaluateFloat(outcome.VariableRequirement, new ContextData
			{
				CharacterGUID = data.CharacterGUID
			}) * outcome.Multiplier;
		}
		NeedManager.Instance.StartDecayNeed(outcome.NeedToAffect, AssetManager.Instance.GetCharacter(data.CharacterGUID), decayValue);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.NeedToAffect == 0L)
		{
			return $"Decay [No Need Set] by {outcome.NeedDecayValue} units per hour";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(outcome.NeedToAffect);
		if (needByGUID == null)
		{
			return $"Decay [null] by {outcome.NeedDecayValue} units per hour";
		}
		return $"Decay {needByGUID.DisplayName} by {outcome.NeedDecayValue} units per hour";
	}
}
