using System.Collections.Generic;
using Setting;

public class HasEmotionFromTogetherCardInCurrentGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Emotion == 0L || data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, requirement.Emotion, character);
		float num = 0f;
		foreach (StatusEffectReturnValues item in statusEffectLogicsAndDurationsByEffectType)
		{
			if (item.TogetherCardGroup == data.SocialGroupGUID)
			{
				num += item.Value;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "not set";
		if (requirement.Emotion != 0L)
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
			arg = ((emotionByGUID != null) ? emotionByGUID.DisplayName : "NULL");
		}
		return $"Has emotion [{arg}] given by together card in current group with a value {requirement.Rule} {requirement.Value}";
	}
}
