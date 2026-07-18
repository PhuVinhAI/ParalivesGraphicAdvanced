using Setting;
using UnityEngine;

public class UpdateCharacterPregnancy : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		Pregnancy pregnancy = Settings.Get<Pregnancy>();
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			ulong currentCharacterModelGUID = assetCharacter.Data.CurrentCharacterModelGUID;
			if (!assetCharacter.Data.Pregnancy.IsPregnant)
			{
				continue;
			}
			float num = StorytellerManager.Instance.CurrentStoryteller.PregnancyTrimesterDuration * 3f;
			float num2 = 1f - assetCharacter.Data.Pregnancy.TimeLeftInMinutes / num;
			assetCharacter.Data.Pregnancy.TimeLeftInMinutes -= ParaTime.DeltaMinute;
			float num3 = 1f - assetCharacter.Data.Pregnancy.TimeLeftInMinutes / num;
			bool flag = assetCharacter.Data.Pregnancy.TimeLeftInMinutes <= 0f;
			int num4 = Mathf.RoundToInt(num2 * (float)pregnancy.UpdateCharacterVisualStepsCount);
			if (Mathf.RoundToInt(num3 * (float)pregnancy.UpdateCharacterVisualStepsCount) > num4 || (num2 <= 1f && flag))
			{
				DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
				UlongAndGuid[] pregnancyDeformationSliders = pregnancy.PregnancyDeformationSliders;
				foreach (UlongAndGuid ulongAndGuid in pregnancyDeformationSliders)
				{
					if (deformationSliders.GetDeformationSliderByGUID(ulongAndGuid).CharacterModelGUID == currentCharacterModelGUID)
					{
						float value = Mathf.Clamp(num3, 0f, 1f);
						CharacterDeformationSliderManager.Instance.SetCharacterSlider(assetCharacter, ulongAndGuid, value);
					}
				}
			}
			if (flag)
			{
				PregnancyManager.Instance.GiveBirth(assetCharacter.GUID);
			}
		}
	}
}
