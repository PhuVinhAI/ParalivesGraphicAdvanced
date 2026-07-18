using System.Collections.Generic;
using Setting;

public class EmotionIsDominatingEmotion : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Dictionary<ulong, float> allStatusEffectsForType = StatusEffectManager.Instance.GetAllStatusEffectsForType(StatusEffectEffectTypes.Emotion, character);
		if (!allStatusEffectsForType.ContainsKey(requirement.Emotion))
		{
			return false;
		}
		float num = allStatusEffectsForType[requirement.Emotion];
		if (num < requirement.Value)
		{
			return false;
		}
		foreach (KeyValuePair<ulong, float> item in allStatusEffectsForType)
		{
			if (item.Key != requirement.Emotion && item.Value > num)
			{
				return false;
			}
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
		if (emotionByGUID == null)
		{
			return $"If [No emotion set] is dominating and has a greater or equal value of {requirement.Value}";
		}
		return $"If emotion {emotionByGUID.DisplayName} is dominating and has a greater or equal value of {requirement.Value}";
	}
}
