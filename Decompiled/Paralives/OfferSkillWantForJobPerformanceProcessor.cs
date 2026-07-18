using Setting;

public class OfferSkillWantForJobPerformanceProcessor : OutcomeProcessor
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
		if (data.Memory == null)
		{
			return _errorResult;
		}
		AssetCharacterStatusEffectSaveData statusEffectOnCharacter = StatusEffectManager.Instance.GetStatusEffectOnCharacter(character, data.Memory.StatusEffectGUID, new AddStatusEffectData
		{
			BrainLogic = data.Memory.BrainLogicGUID,
			StoryCard = data.StoryCardGUID
		});
		if (statusEffectOnCharacter == null)
		{
			return _errorResult;
		}
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(statusEffectOnCharacter.OccupationGUID);
		if (occupationByGUID == null || occupationByGUID.UsefulSkills == null || occupationByGUID.UsefulSkills.Length == 0)
		{
			return _errorResult;
		}
		(int, ulong) tuple = (0, 0uL);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (assetCharacterOccupationData.IsActive && assetCharacterOccupationData.Occupation == statusEffectOnCharacter.OccupationGUID)
			{
				tuple = OccupationsManager.Instance.GetMinimumScoreForAppropriateSkillLevel(character, i);
			}
		}
		if (tuple.Item2 == 0L)
		{
			return _errorResult;
		}
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, outcome.Emotion, 0uL, tuple.Item2, 0uL, 0uL, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Want == 0L)
		{
			return "Offer Skill Want [...] Based On Job Performance";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Offer Skill Want [Null] Based On Job Performance";
		}
		return "Offer Skill Want [" + wantByGUID.DisplayName + "] Based On Job Performance";
	}
}
