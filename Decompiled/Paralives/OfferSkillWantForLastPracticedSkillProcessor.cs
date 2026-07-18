using Setting;

public class OfferSkillWantForLastPracticedSkillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, outcome.Emotion))
		{
			return _errorResult;
		}
		ulong lastSkillPracticed = SkillManager.Instance.GetLastSkillPracticed(character, checkSkillCharacterRequirement: true);
		if (lastSkillPracticed == 0L)
		{
			return _errorResult;
		}
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, outcome.Emotion, 0uL, lastSkillPracticed, 0uL, 0uL, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Want == 0L)
		{
			return "Offer Skill Want [...] Based On Last Practiced Skill";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Offer Skill Want [Null] Based On Last Practiced Skill";
		}
		return "Offer Skill Want [" + wantByGUID.DisplayName + "] Based On Last Practiced Skill";
	}
}
