using Setting;

public class HasStatusEffectFromBrainLogicEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.StatusEffect == 0L || requirement.BrainLogicGUID == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		return StatusEffectManager.Instance.HasStatusEffectFromBrainLogic(requirement.StatusEffect, requirement.BrainLogicGUID, characterByGUID);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "...";
		string text2 = "...";
		if (requirement.StatusEffect != 0L)
		{
			StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(requirement.StatusEffect);
			text = ((statusEffectByGUID != null) ? statusEffectByGUID.DisplayName : "Null");
		}
		if (requirement.BrainLogicGUID != 0L)
		{
			BrainTriggerAndLogic brainTriggerAndLogicByGUID = Settings.Get<BrainLogic>().GetBrainTriggerAndLogicByGUID(requirement.BrainLogicGUID);
			text2 = ((brainTriggerAndLogicByGUID != null) ? brainTriggerAndLogicByGUID.DisplayName : "Null");
		}
		return "Has status effect [" + text + "] from brain logic [" + text2 + "]";
	}
}
