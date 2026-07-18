public class TargetHasStatusEffectEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.OtherCharacterGUID == 0L || requirement.StatusEffect == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		return StatusEffectManager.Instance.HasStatusEffect(requirement.StatusEffect, characterByGUID);
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (data.OtherCharacterGUID == 0L || requirement.StatusEffect == 0L)
		{
			return 0f;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		if (StatusEffectManager.Instance.HasStatusEffect(requirement.StatusEffect, characterByGUID))
		{
			return requirement.Score;
		}
		return 0f;
	}
}
