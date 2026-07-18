using Setting;

public class AddStatusEffectBasedOnLastPracticedSkillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.StatusEffectGUID == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		float overrideDuration = (outcome.StatusEffectHasOverrideDuration ? outcome.StatusEffectOverrideDuration : (-1f));
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		ulong lastSkillPracticed = SkillManager.Instance.GetLastSkillPracticed(character);
		if (lastSkillPracticed == 0L)
		{
			return _errorResult;
		}
		StatusEffectManager.Instance.AddStatusEffectToCharacter(character, outcome.StatusEffectGUID, new AddStatusEffectData
		{
			BrainLogic = data.BrainLogicGUID,
			OverrideDuration = overrideDuration,
			StoryCard = data.StoryCardGUID
		}).SkillGUID = lastSkillPracticed;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.StatusEffectGUID == 0L)
		{
			return "Add Status Effect [No Status Effect Set] Affecting Last Practiced Skill";
		}
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(outcome.StatusEffectGUID);
		if (statusEffectByGUID == null)
		{
			return "Add Status Effect [Null] Affecting Last Practiced Skill";
		}
		return "Add Status Effect " + statusEffectByGUID.DisplayName + " Affecting Last Practiced Skill";
	}
}
