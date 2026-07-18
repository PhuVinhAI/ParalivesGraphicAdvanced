using System.Collections.Generic;
using Setting;

public class GeneralEmotionsScoreSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		foreach (KeyValuePair<ulong, float> item in StatusEffectManager.Instance.GetAllStatusEffectsForType(StatusEffectEffectTypes.Emotion, character))
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(item.Key);
			if (requirement.PositiveEmotion == emotionByGUID.IsPositiveEmotion)
			{
				num += item.Value;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		foreach (KeyValuePair<ulong, float> item2 in StatusEffectManager.Instance.GetAllStatusEffectsForType(StatusEffectEffectTypes.Emotion, character))
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(item2.Key);
			if (requirement.PositiveEmotion == emotionByGUID.IsPositiveEmotion)
			{
				num += item2.Value;
			}
		}
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return string.Format("{0} emotions are {1} {2}", requirement.PositiveEmotion ? "Positive" : "Negative", requirement.Rule, requirement.Value);
	}
}
