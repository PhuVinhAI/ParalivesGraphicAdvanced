using Setting;
using UnityEngine;

public class EmotionsForJobPerformanceEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		Occupations occupations = Settings.Get<Occupations>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex) == null)
		{
			return 0f;
		}
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(EmotionManager.Instance.GetMainEmotion(character));
		if (emotionByGUID == null)
		{
			return 0f;
		}
		bool flag = emotionByGUID.IsPositiveEmotion;
		if (emotionByGUID.GUID == requirement.EmotionToIgnore)
		{
			flag = !flag;
		}
		return Mathf.Clamp(EmotionManager.Instance.GetEmotionValue(character, emotionByGUID.GUID) * (flag ? occupations.BonusForOnePointPositiveEmotion : occupations.BonusForOnePointNegativeEmotion), (!flag) ? occupations.BonusCapNegativeEmotion : 0, flag ? occupations.BonusCapPositiveEmotion : 0);
	}
}
