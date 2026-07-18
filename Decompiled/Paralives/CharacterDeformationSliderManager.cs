using System;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class CharacterDeformationSliderManager
{
	private static readonly Lazy<CharacterDeformationSliderManager> lazy = new Lazy<CharacterDeformationSliderManager>(() => new CharacterDeformationSliderManager());

	public CharacterDeformationSliderManager Setting;

	private DeformationSliders _deformationSliders;

	public static CharacterDeformationSliderManager Instance => lazy.Value;

	public DeformationSliders DeformationSliders
	{
		get
		{
			if (_deformationSliders == null)
			{
				_deformationSliders = Settings.Get<DeformationSliders>();
			}
			return _deformationSliders;
		}
	}

	public SaveDataCharacterSlider GetCharacterSlider(AssetCharacter character, ulong sliderGUID)
	{
		if (character.GetCurrentCharacterModel().SliderDictionary.TryGetValue(sliderGUID, out var value))
		{
			return value;
		}
		return null;
	}

	public SaveDataCharacterSlider GetCharacterSlider(AssetCharacterVisualData characterVisualData, ulong sliderGUID)
	{
		if (characterVisualData.CurrentCharacterModel.SliderDictionary.TryGetValue(sliderGUID, out var value))
		{
			return value;
		}
		return null;
	}

	public float GetCharacterSliderValue(AssetCharacterVisualData characterVisualData, ulong sliderGUID)
	{
		return GetCharacterSlider(characterVisualData, sliderGUID)?.SliderValue ?? GetSliderDefaultValue(sliderGUID);
	}

	public float GetCharacterSliderValue(AssetCharacter character, ulong sliderGUID)
	{
		return GetCharacterSlider(character, sliderGUID)?.SliderValue ?? GetSliderDefaultValue(sliderGUID);
	}

	public bool SetCharacterSlider(AssetCharacter character, ulong sliderGUID, float value = -1f, bool refreshVisuals = true)
	{
		AssetCharacterVisual visual = character.Visual;
		float num = Mathf.Clamp(value, 0f, 1f);
		SaveDataCharacterSlider characterSlider = GetCharacterSlider(character, sliderGUID);
		bool flag = false;
		if (characterSlider != null)
		{
			if (num != characterSlider.SliderValue)
			{
				visual.Data.AreBoneDeformationsDirty = true;
			}
			characterSlider.SliderValue = num;
			flag = true;
		}
		else
		{
			float sliderDefaultValue = GetSliderDefaultValue(sliderGUID);
			if (sliderDefaultValue != -1f)
			{
				SaveDataCharacterSlider item = new SaveDataCharacterSlider
				{
					SliderGUID = sliderGUID,
					SliderValue = ((value == -1f) ? sliderDefaultValue : num),
					LastSliderValue = sliderDefaultValue
				};
				character.GetCurrentCharacterModel().SliderValues.Add(item);
				flag = true;
				visual.Data.AreBoneDeformationsDirty = true;
			}
		}
		if (flag && refreshVisuals)
		{
			visual.IsSaveDirty = true;
			visual.Data.IsAutoEquipedDirty = true;
			visual.Data.IsMeshCompositionDirty = true;
			visual.Data.IsStandaloneItemsDeformationDirty = true;
			EquipmentManager.Instance.SetCharacterTextureDirtyBasedOnModifiedDeformationSlider(character, visual, sliderGUID);
			EquipmentManager.Instance.SetCharacterTextureDirtyBasedOnTextureConditions(character, sliderGUID);
			UlongAndGuid[] slidersThatRequireHeightRefresh = Settings.Get<CharacterModels>().GetModelByGUID(character.GetCurrentCharacterModel().CharacterModelGUID).SlidersThatRequireHeightRefresh;
			if (slidersThatRequireHeightRefresh != null)
			{
				UlongAndGuid[] array = slidersThatRequireHeightRefresh;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == sliderGUID)
					{
						CharacterHeightManager.Instance.ResetHeight(visual.GUID);
					}
				}
			}
		}
		return flag;
	}

	public float GetSliderDefaultValue(ulong sliderGUID)
	{
		return GetDeformationSliderByGUID(sliderGUID)?.DefaultValue ?? (-1f);
	}

	public (MeshDeformationSliderItem, float) GetMeshDeformationSliderItemAndValue(DeformationSlider deformationSlider, float sliderValue)
	{
		MeshDeformationSliderItem item = null;
		float num = sliderValue;
		if (deformationSlider.MeshDeformationSliderItems != null)
		{
			for (int i = 0; i < deformationSlider.MeshDeformationSliderItems.Length; i++)
			{
				MeshDeformationSliderItem meshDeformationSliderItem = deformationSlider.MeshDeformationSliderItems[i];
				float startRatio = meshDeformationSliderItem.StartRatio;
				float endRatio = meshDeformationSliderItem.EndRatio;
				if (i == 0 || (sliderValue >= startRatio && sliderValue <= endRatio))
				{
					item = meshDeformationSliderItem;
					num = math.clamp((sliderValue - startRatio) / (endRatio - startRatio), 0f, 1f);
					if (meshDeformationSliderItem.Invert)
					{
						num = 1f - num;
					}
				}
			}
		}
		return (item, num);
	}

	public DeformationSlider GetDeformationSliderByGUID(ulong sliderGUID)
	{
		DeformationSlider[] sliders = DeformationSliders.Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.GUID == sliderGUID)
			{
				return deformationSlider;
			}
		}
		return null;
	}

	public DeformationSlider GetDeformationSliderByName(string sliderName)
	{
		DeformationSlider[] sliders = DeformationSliders.Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.DisplayName == sliderName)
			{
				return deformationSlider;
			}
		}
		return null;
	}

	public float RemapDeformationSliderValuesWithRangeLimiting(DeformationSlider deformationSlider, float originalDeformationSliderValue, AssetCharacter character)
	{
		if (deformationSlider.RangeLimiters == null || deformationSlider.RangeLimiters.Length == 0)
		{
			return originalDeformationSliderValue;
		}
		DeformationSliders deformationSliders = DeformationSliders;
		float num = 0f;
		float num2 = 1f;
		int num3 = 0;
		RangeLimitersToApply[] rangeLimiters = deformationSlider.RangeLimiters;
		foreach (RangeLimitersToApply rangeLimitersToApply in rangeLimiters)
		{
			DeformationRangeLimiter rangeLimiterByGUID = deformationSliders.GetRangeLimiterByGUID(rangeLimitersToApply.RangeLimiterGUID);
			if (rangeLimiterByGUID == null || rangeLimiterByGUID.RangeLimiterReferencedDeformations == null)
			{
				continue;
			}
			float num4 = 0f;
			float num5 = 0f;
			RangeLimiterReferencedDeformation[] rangeLimiterReferencedDeformations = rangeLimiterByGUID.RangeLimiterReferencedDeformations;
			foreach (RangeLimiterReferencedDeformation rangeLimiterReferencedDeformation in rangeLimiterReferencedDeformations)
			{
				float characterSliderValue = GetCharacterSliderValue(character, rangeLimiterReferencedDeformation.DeformationSliderGUID);
				if (characterSliderValue != -1f)
				{
					characterSliderValue = math.clamp(characterSliderValue, rangeLimiterReferencedDeformation.StartValue, rangeLimiterReferencedDeformation.EndValue);
					float num6 = math.unlerp(rangeLimiterReferencedDeformation.StartValue, rangeLimiterReferencedDeformation.EndValue, characterSliderValue);
					num4 += rangeLimiterReferencedDeformation.Weight * num6;
					num5 += rangeLimiterReferencedDeformation.Weight;
				}
			}
			if (!(num5 <= 0f))
			{
				num3++;
				float s = num4 / num5;
				float2 float5 = math.lerp(rangeLimitersToApply.RangeLimitsForStartValue, rangeLimitersToApply.RangeLimitsForEndValue, s);
				if (float5.x > num)
				{
					num = float5.x;
				}
				if (float5.y < num2)
				{
					num2 = float5.y;
				}
			}
		}
		if (num3 > 0)
		{
			if (num > num2)
			{
				num2 = (num = (num + num2) / 2f);
			}
			return math.lerp(num, num2, originalDeformationSliderValue);
		}
		return originalDeformationSliderValue;
	}
}
