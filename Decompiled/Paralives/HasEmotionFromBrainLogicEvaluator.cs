using Setting;

public class HasEmotionFromBrainLogicEvaluator : ContextEvaluator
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
			if (item.BrainLogic == requirement.BrainLogicGUID)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "not set";
		string text2 = "not set";
		if (requirement.Emotion != 0L)
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
			text = ((emotionByGUID != null) ? emotionByGUID.DisplayName : "NULL");
		}
		if (requirement.BrainLogicGUID != 0L)
		{
			BrainTriggerAndLogic brainTriggerAndLogicByGUID = Settings.Get<BrainLogic>().GetBrainTriggerAndLogicByGUID(requirement.BrainLogicGUID);
			text2 = ((brainTriggerAndLogicByGUID != null) ? brainTriggerAndLogicByGUID.DisplayName : "NULL");
		}
		return "Has emotion [" + text + "] given by brain logic [" + text2 + "]";
	}
}
