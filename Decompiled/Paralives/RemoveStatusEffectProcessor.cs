using Setting;

public class RemoveStatusEffectProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.StatusEffectGUID == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		StatusEffectManager.Instance.RemoveStatusEffectFromCharacter(characterByGUID, outcome.StatusEffectGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.StatusEffectGUID == 0L)
		{
			return "Remove status effect [No Status Effect Set]";
		}
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(outcome.StatusEffectGUID);
		if (statusEffectByGUID == null)
		{
			return "Remove status effect [Null]";
		}
		return "Remove status effect " + statusEffectByGUID.DisplayName;
	}
}
