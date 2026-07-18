public class GainPersonalityExperienceProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		float num = outcome.PersonalityExperienceGained;
		if (outcome.BasedOnVariable)
		{
			num = ContextEvaluationManager.Instance.EvaluateFloat(outcome.VariableRequirement, new ContextData
			{
				CharacterGUID = data.CharacterGUID
			}) * outcome.Multiplier;
		}
		PersonalityManager.Instance.AddPersonalityExperience(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID), (int)num);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Gain {outcome.PersonalityExperienceGained} Personality Experience";
	}
}
