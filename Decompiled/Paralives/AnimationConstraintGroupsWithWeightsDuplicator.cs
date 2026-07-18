using Setting;
using UnityEngine;

public class AnimationConstraintGroupsWithWeightsDuplicator
{
	public static void Duplicate(AnimationConstraintGroupsWithWeights item)
	{
		int num = Settings.Get<AnimationProceduralConstraints>().AllConstraintGroupsWithWeights.Length;
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.ConstraintGroupGUID != 0L)
		{
			Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).SetConstraintGroupGUID(item.ConstraintGroupGUID);
		}
		if (item.WeightsToApply != null)
		{
			Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_SetArraySize(item.WeightsToApply.Length);
			for (int i = 0; i < item.WeightsToApply.Length; i++)
			{
				AnimationRiggingConstraintWeight animationRiggingConstraintWeight = item.WeightsToApply[i];
				ulong gUID = animationRiggingConstraintWeight.GUID;
				if (animationRiggingConstraintWeight.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).SetGUID(animationRiggingConstraintWeight.GUID);
				}
				if (animationRiggingConstraintWeight.WeightFunction != AnimationRiggingConstraintsWeightValueType.Constant)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).SetWeightFunction(animationRiggingConstraintWeight.WeightFunction);
				}
				if (animationRiggingConstraintWeight.ConstantWeight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).SetConstantWeight(animationRiggingConstraintWeight.ConstantWeight);
				}
				if (animationRiggingConstraintWeight.WeightAnimationCurve != null)
				{
					if (animationRiggingConstraintWeight.WeightAnimationCurve.PreWrapMode != WrapMode.Default)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).WeightAnimationCurve.SetPreWrapMode(animationRiggingConstraintWeight.WeightAnimationCurve.PreWrapMode);
					}
					if (animationRiggingConstraintWeight.WeightAnimationCurve.PostWrapMode != WrapMode.Default)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).WeightAnimationCurve.SetPostWrapMode(animationRiggingConstraintWeight.WeightAnimationCurve.PostWrapMode);
					}
					if (animationRiggingConstraintWeight.WeightAnimationCurve.Resolution != 0)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).WeightAnimationCurve.SetResolution(animationRiggingConstraintWeight.WeightAnimationCurve.Resolution);
					}
				}
				if (animationRiggingConstraintWeight.ApplyOnFields == null)
				{
					continue;
				}
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).ApplyOnFields_SetArraySize(animationRiggingConstraintWeight.ApplyOnFields.Length);
				for (int j = 0; j < animationRiggingConstraintWeight.ApplyOnFields.Length; j++)
				{
					AnimationRiggingConstraintWeightField animationRiggingConstraintWeightField = animationRiggingConstraintWeight.ApplyOnFields[j];
					ulong gUID2 = animationRiggingConstraintWeightField.GUID;
					if (animationRiggingConstraintWeightField.GUID != 0L)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).ApplyOnFields_GetArrayElement(j, gUID2)
							.SetGUID(animationRiggingConstraintWeightField.GUID);
					}
					if (animationRiggingConstraintWeightField.ConstraintName != null)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).ApplyOnFields_GetArrayElement(j, gUID2)
							.SetConstraintName(animationRiggingConstraintWeightField.ConstraintName);
					}
					if (animationRiggingConstraintWeightField.Field != AnimationRiggingConstraintsWeightFields.GeneralConstraintWeight)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).WeightsToApply_GetArrayElement(i, gUID).ApplyOnFields_GetArrayElement(j, gUID2)
							.SetField(animationRiggingConstraintWeightField.Field);
					}
				}
			}
		}
		if (item.OverrideLocators == null)
		{
			return;
		}
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_SetArraySize(item.OverrideLocators.Length);
		for (int k = 0; k < item.OverrideLocators.Length; k++)
		{
			LocatorTagOverride locatorTagOverride = item.OverrideLocators[k];
			ulong gUID3 = locatorTagOverride.GUID;
			if (locatorTagOverride.GUID != 0L)
			{
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).SetGUID(locatorTagOverride.GUID);
			}
			if (locatorTagOverride.OriginalLocator != null)
			{
				if (locatorTagOverride.OriginalLocator.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OriginalLocator.SetGUID(locatorTagOverride.OriginalLocator.GUID);
				}
				if (locatorTagOverride.OriginalLocator.Type != ConstraintLocatorType.ItemLocatorGUID)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OriginalLocator.SetType(locatorTagOverride.OriginalLocator.Type);
				}
				if (locatorTagOverride.OriginalLocator.CharacterLocatorGUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OriginalLocator.SetCharacterLocatorGUID(locatorTagOverride.OriginalLocator.CharacterLocatorGUID);
				}
				if (locatorTagOverride.OriginalLocator.ItemLocatorGUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OriginalLocator.SetItemLocatorGUID(locatorTagOverride.OriginalLocator.ItemLocatorGUID);
				}
				if (locatorTagOverride.OriginalLocator.ConstraintName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OriginalLocator.SetConstraintName(locatorTagOverride.OriginalLocator.ConstraintName);
				}
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OriginalLocator.SetPosition(locatorTagOverride.OriginalLocator.Position);
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OriginalLocator.SetRotation(locatorTagOverride.OriginalLocator.Rotation);
			}
			if (locatorTagOverride.OverrideLocator != null)
			{
				if (locatorTagOverride.OverrideLocator.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OverrideLocator.SetGUID(locatorTagOverride.OverrideLocator.GUID);
				}
				if (locatorTagOverride.OverrideLocator.Type != ConstraintLocatorType.ItemLocatorGUID)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OverrideLocator.SetType(locatorTagOverride.OverrideLocator.Type);
				}
				if (locatorTagOverride.OverrideLocator.CharacterLocatorGUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OverrideLocator.SetCharacterLocatorGUID(locatorTagOverride.OverrideLocator.CharacterLocatorGUID);
				}
				if (locatorTagOverride.OverrideLocator.ItemLocatorGUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OverrideLocator.SetItemLocatorGUID(locatorTagOverride.OverrideLocator.ItemLocatorGUID);
				}
				if (locatorTagOverride.OverrideLocator.ConstraintName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OverrideLocator.SetConstraintName(locatorTagOverride.OverrideLocator.ConstraintName);
				}
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OverrideLocator.SetPosition(locatorTagOverride.OverrideLocator.Position);
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroupsWithWeights_GetArrayElement(num, newGUID).OverrideLocators_GetArrayElement(k, gUID3).OverrideLocator.SetRotation(locatorTagOverride.OverrideLocator.Rotation);
			}
		}
	}
}
