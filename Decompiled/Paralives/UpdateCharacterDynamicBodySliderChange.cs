using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterDynamicBodySliderChange : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused || !HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		float num = ParaTime.DeltaMinute / 60f;
		for (int i = 0; i < HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count; i++)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(HouseholdManager.Instance.CurrentHousehold.Data.Characters[i]);
			if (character == null || character.Data.IsDeadOrTakenAway)
			{
				continue;
			}
			foreach (KeyValuePair<ulong, float> item in StatusEffectManager.Instance.GetAllStatusEffectsForType(StatusEffectEffectTypes.ChangeBodySlider, character))
			{
				float num2 = item.Value * num;
				ulong key = item.Key;
				if (num2 == 0f)
				{
					continue;
				}
				SaveDataCharacterSlider characterSlider = CharacterDeformationSliderManager.Instance.GetCharacterSlider(character, key);
				if (characterSlider != null)
				{
					float sliderValue = characterSlider.SliderValue;
					if (characterSlider.LastDynamicValue == -1f)
					{
						characterSlider.LastDynamicValue = sliderValue;
					}
					float num3 = Mathf.Clamp(sliderValue + num2, 0f, 1f);
					bool flag = Mathf.Abs(num3 - characterSlider.LastDynamicValue) >= 0.05f;
					CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, key, num3, flag);
					if (flag)
					{
						characterSlider.LastDynamicValue = num3;
					}
				}
			}
		}
	}
}
