using System;
using Setting;
using UnityEngine;

[Serializable]
public class ActiveDeformation
{
	public bool IsSexTrait;

	public ulong SexRanges;

	public ulong TraitTypeGUID;

	public ulong DeformationGUID;

	public float Parent0Value;

	public float Parent1Value;

	public float ActiveValue;

	public void SetParentValues(int parentIndex, float value)
	{
		switch (parentIndex)
		{
		case 0:
			Parent0Value = value;
			break;
		case 1:
			Parent1Value = value;
			break;
		}
	}

	public void RandomizeActiveValue(int parentToRandomizeFrom, Sex sexParent = Sex.Custom, Sex sexChild = Sex.Custom, bool isParent0Restricted = false, bool isParent1Restricted = false)
	{
		float num = (isParent0Restricted ? Parent0Value : UnityEngine.Random.Range(0f, 1f));
		float num2 = (isParent1Restricted ? Parent1Value : UnityEngine.Random.Range(0f, 1f));
		float valueParent = ((parentToRandomizeFrom == 0) ? num : num2);
		if (IsSexTrait)
		{
			ActiveValue = GeneticsManager.Instance.RandomizeDeformationValueFromSex(valueParent, sexParent, sexChild, Settings.Get<Genetics>().GetFloatTraitRangesByGUID(SexRanges));
		}
		else
		{
			ActiveValue = GeneticsManager.Instance.RandomizeDeformationValue(valueParent, Settings.Get<Genetics>().GetFloatTraitTypeByGUID(TraitTypeGUID));
		}
	}

	public void SetActiveValueFromVisual(AssetCharacter assetCharacter)
	{
		if (assetCharacter != null)
		{
			ActiveValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(assetCharacter, DeformationGUID);
		}
	}
}
