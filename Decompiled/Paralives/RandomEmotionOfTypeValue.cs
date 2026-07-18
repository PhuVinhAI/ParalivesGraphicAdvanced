using System.Collections.Generic;
using Setting;
using UnityEngine;

public class RandomEmotionOfTypeValue : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return 0f;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		List<float> list = new List<float>();
		Emotion[] allEmotions = Settings.Get<Emotions>().AllEmotions;
		foreach (Emotion emotion in allEmotions)
		{
			if (requirement.EmotionsInControl == EmotionsInControl.None || emotion.IsPositiveEmotion == (requirement.EmotionsInControl == EmotionsInControl.Positive))
			{
				int emotionValue = EmotionManager.Instance.GetEmotionValue(character, emotion.GUID);
				if (emotionValue > 0)
				{
					list.Add(emotionValue);
				}
			}
		}
		if (list.Count == 0)
		{
			return 0f;
		}
		return list[Random.Range(0, list.Count)];
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.EmotionsInControl == EmotionsInControl.None)
		{
			return "Get the value of a random active emotion";
		}
		return $"Get the value of a random active {requirement.EmotionsInControl} emotion";
	}
}
