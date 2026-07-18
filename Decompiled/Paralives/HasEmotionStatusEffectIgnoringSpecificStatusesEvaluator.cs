using Setting;

public class HasEmotionStatusEffectIgnoringSpecificStatusesEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Emotion == 0L || data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		foreach (StatusEffectReturnValues item in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, requirement.Emotion, character))
		{
			bool flag = false;
			UlongAndGuid[] statusEffectsToIgnore = requirement.StatusEffectsToIgnore;
			foreach (UlongAndGuid ulongAndGuid in statusEffectsToIgnore)
			{
				if (item.StatusEffect == ulongAndGuid)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return base.GetControlPanelDisplayName(requirement);
	}
}
