using Setting;

public class HasStatusEffectEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.StatusEffect == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		bool flag = StatusEffectManager.Instance.HasStatusEffect(requirement.StatusEffect, characterByGUID);
		if (data.LogStringBuilder != null)
		{
			data.LogStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"Evaluating Character {characterByGUID.Data.FullName} has status effect {requirement.StatusEffect}: {flag}", 5031, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		return flag;
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.StatusEffect == 0L)
		{
			return 0f;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (StatusEffectManager.Instance.HasStatusEffect(requirement.StatusEffect, characterByGUID))
		{
			return requirement.Score;
		}
		return 0f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.StatusEffect == 0L)
		{
			return "Has status effect [...]";
		}
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(requirement.StatusEffect);
		if (statusEffectByGUID == null)
		{
			return "Has status effect [NULL]";
		}
		return "Has status effect [" + statusEffectByGUID.DisplayName + "]";
	}
}
