using System.Collections.Generic;
using Setting;

public class EmotionFromTogetherCardByOtherCharacterInCurrentGroupScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Emotion == 0L || data.CharacterGUID == 0L)
		{
			return 0f;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, requirement.Emotion, character);
		float num = 0f;
		foreach (StatusEffectReturnValues item in statusEffectLogicsAndDurationsByEffectType)
		{
			if (item.TogetherCardGroup == data.SocialGroupGUID && item.OtherCharacter == data.OtherCharacterGUID)
			{
				num += item.Value;
			}
		}
		return num * requirement.Score;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "not set";
		if (requirement.Emotion != 0L)
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
			arg = ((emotionByGUID != null) ? emotionByGUID.DisplayName : "NULL");
		}
		return $"Emotion [{arg}] value from together card by other character * {requirement.Score}%";
	}
}
