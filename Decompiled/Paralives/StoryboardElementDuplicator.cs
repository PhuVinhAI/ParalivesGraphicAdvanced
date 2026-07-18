using Paralives.UIAnimations;
using Setting;
using UnityEngine;

public class StoryboardElementDuplicator
{
	public static void Duplicate(StoryboardElement item, int parentIndex)
	{
		Storyboard obj = Settings.Get<Storyboards>().AllStoryboards[parentIndex];
		ulong gUID = obj.GUID;
		int num = obj.StoryboardElements.Length;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.Type != StoryboardElementType.Camera)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetType(item.Type);
		}
		if (item.Time != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetTime(item.Time);
		}
		if (item.Duration != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetDuration(item.Duration);
		}
		_ = item.StartPosition;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetStartPosition(item.StartPosition);
		_ = item.StartRotation;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetStartRotation(item.StartRotation);
		_ = item.EndPosition;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetEndPosition(item.EndPosition);
		_ = item.EndRotation;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetEndRotation(item.EndRotation);
		if (item.StartPositionIsRelativeToCharacterOrItemOfGUID != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetStartPositionIsRelativeToCharacterOrItemOfGUID(item.StartPositionIsRelativeToCharacterOrItemOfGUID);
		}
		if (item.EndPositionIsRelativeToACharacterOrItemOfGUID != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetEndPositionIsRelativeToACharacterOrItemOfGUID(item.EndPositionIsRelativeToACharacterOrItemOfGUID);
		}
		if (item.FadeInOut != null)
		{
			if (item.FadeInOut.InDuration != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).FadeInOut.SetInDuration(item.FadeInOut.InDuration);
			}
			if (item.FadeInOut.InEasing != AnimationEasing.EaseType.linear)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).FadeInOut.SetInEasing(item.FadeInOut.InEasing);
			}
			if (item.FadeInOut.OutDuration != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).FadeInOut.SetOutDuration(item.FadeInOut.OutDuration);
			}
			if (item.FadeInOut.OutEasing != AnimationEasing.EaseType.linear)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).FadeInOut.SetOutEasing(item.FadeInOut.OutEasing);
			}
		}
		if (item.TimeSpeed != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetTimeSpeed(item.TimeSpeed);
		}
		if (item.TimeOfDay != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetTimeOfDay(item.TimeOfDay);
		}
		if (item.CameraShakeProfile != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetCameraShakeProfile(item.CameraShakeProfile);
		}
		if (item.IsOrthographic)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetIsOrthographic(item.IsOrthographic);
		}
		if (item.OrthographicSizeAtStart != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetOrthographicSizeAtStart(item.OrthographicSizeAtStart);
		}
		if (item.OrthographicSizeAtEnd != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetOrthographicSizeAtEnd(item.OrthographicSizeAtEnd);
		}
		if (item.FieldOfViewAtStart != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetFieldOfViewAtStart(item.FieldOfViewAtStart);
		}
		if (item.FieldOfViewAtEnd != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetFieldOfViewAtEnd(item.FieldOfViewAtEnd);
		}
		if (item.Characters != null)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Characters_SetArraySize(item.Characters.Length);
			for (int i = 0; i < item.Characters.Length; i++)
			{
				StoryboardCharacter storyboardCharacter = item.Characters[i];
				ulong gUID2 = storyboardCharacter.GUID;
				if (storyboardCharacter.GUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Characters_GetArrayElement(i, gUID2)
						.SetGUID(storyboardCharacter.GUID);
				}
				if (storyboardCharacter.Character != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Characters_GetArrayElement(i, gUID2)
						.SetCharacter(storyboardCharacter.Character);
				}
				_ = storyboardCharacter.CharacterPosition;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Characters_GetArrayElement(i, gUID2)
					.SetCharacterPosition(storyboardCharacter.CharacterPosition);
				_ = storyboardCharacter.CharacterRotation;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Characters_GetArrayElement(i, gUID2)
					.SetCharacterRotation(storyboardCharacter.CharacterRotation);
			}
		}
		if (item.ShouldResetPositionIfCharacterIsNotAnimated)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetShouldResetPositionIfCharacterIsNotAnimated(item.ShouldResetPositionIfCharacterIsNotAnimated);
		}
		if (item.Animation != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetAnimation(item.Animation);
		}
		if (item.AnimationContainer != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetAnimationContainer(item.AnimationContainer);
		}
		if (item.AnimationFadeInDuration != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetAnimationFadeInDuration(item.AnimationFadeInDuration);
		}
		if (item.FreezeAnimationPose)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetFreezeAnimationPose(item.FreezeAnimationPose);
		}
		if (item.FreezeAnimationPoseNormalizedTime != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetFreezeAnimationPoseNormalizedTime(item.FreezeAnimationPoseNormalizedTime);
		}
		if (item.Interaction != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetInteraction(item.Interaction);
		}
		_ = item.InteractionPosition;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetInteractionPosition(item.InteractionPosition);
		if (item.InteractionItemInstanceID != 0)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetInteractionItemInstanceID(item.InteractionItemInstanceID);
		}
		if (item.CurveType != CurveType.Linear)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetCurveType(item.CurveType);
		}
		if (item.EasingPreset != AnimationEasing.EaseType.linear)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetEasingPreset(item.EasingPreset);
		}
		if (item.CustomCurve != null)
		{
			if (item.CustomCurve.Keys != null)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_SetArraySize(item.CustomCurve.Keys.Length);
				for (int j = 0; j < item.CustomCurve.Keys.Length; j++)
				{
					ParaKeyframe paraKeyframe = item.CustomCurve.Keys[j];
					ulong gUID3 = paraKeyframe.GUID;
					if (paraKeyframe.GUID != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetGUID(paraKeyframe.GUID);
					}
					if (paraKeyframe.Time != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetTime(paraKeyframe.Time);
					}
					if (paraKeyframe.Value != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetValue(paraKeyframe.Value);
					}
					if (paraKeyframe.InTangent != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetInTangent(paraKeyframe.InTangent);
					}
					if (paraKeyframe.OutTangent != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetOutTangent(paraKeyframe.OutTangent);
					}
					if (paraKeyframe.InWeight != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetInWeight(paraKeyframe.InWeight);
					}
					if (paraKeyframe.OutWeight != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetOutWeight(paraKeyframe.OutWeight);
					}
					if (paraKeyframe.WeightedMode != WeightedMode.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.Keys_GetArrayElement(j, gUID3).SetWeightedMode(paraKeyframe.WeightedMode);
					}
				}
			}
			if (item.CustomCurve.PreWrapMode != WrapMode.Default)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.SetPreWrapMode(item.CustomCurve.PreWrapMode);
			}
			if (item.CustomCurve.PostWrapMode != WrapMode.Default)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.SetPostWrapMode(item.CustomCurve.PostWrapMode);
			}
			if (item.CustomCurve.Resolution != 0)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).CustomCurve.SetResolution(item.CustomCurve.Resolution);
			}
		}
		if (item.Text != null)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetText(item.Text);
		}
		_ = item.TextColor;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetTextColor(item.TextColor);
		if (item.TextSize != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetTextSize(item.TextSize);
		}
		if (item.TextAlignment != 0)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetTextAlignment(item.TextAlignment);
		}
		if (item.Image != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetImage(item.Image);
		}
		if (item.Scale != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetScale(item.Scale);
		}
		_ = item.Offset;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetOffset(item.Offset);
		if (item.AudioContainer != 0L)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetAudioContainer(item.AudioContainer);
		}
		if (item.AudioDiegeticTransitionSpatialBlend != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).SetAudioDiegeticTransitionSpatialBlend(item.AudioDiegeticTransitionSpatialBlend);
		}
		if (item.Items != null)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Items_SetArraySize(item.Items.Length);
			for (int k = 0; k < item.Items.Length; k++)
			{
				StoryboardItem storyboardItem = item.Items[k];
				ulong gUID4 = storyboardItem.GUID;
				if (storyboardItem.GUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Items_GetArrayElement(k, gUID4)
						.SetGUID(storyboardItem.GUID);
				}
				if (storyboardItem.ItemInstanceID != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Items_GetArrayElement(k, gUID4)
						.SetItemInstanceID(storyboardItem.ItemInstanceID);
				}
			}
		}
		if (item.ItemAppearAnimation != null)
		{
			if (item.ItemAppearAnimation.Animation != StoryboardItemVisibilityAnimation.OldToNew)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).ItemAppearAnimation.SetAnimation(item.ItemAppearAnimation.Animation);
			}
			if (item.ItemAppearAnimation.InvertOrder)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).ItemAppearAnimation.SetInvertOrder(item.ItemAppearAnimation.InvertOrder);
			}
			if (item.ItemAppearAnimation.PlayItemAppearAnimationTween)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).ItemAppearAnimation.SetPlayItemAppearAnimationTween(item.ItemAppearAnimation.PlayItemAppearAnimationTween);
			}
			if (item.ItemAppearAnimation.AssignedItemFiltering != StoryboardItemVisibilityAnimationAssignedItems.Off)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).ItemAppearAnimation.SetAssignedItemFiltering(item.ItemAppearAnimation.AssignedItemFiltering);
			}
			if (item.ItemAppearAnimation.StartDelayInSeconds != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).ItemAppearAnimation.SetStartDelayInSeconds(item.ItemAppearAnimation.StartDelayInSeconds);
			}
			_ = item.ItemAppearAnimation.PivotPosition;
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).ItemAppearAnimation.SetPivotPosition(item.ItemAppearAnimation.PivotPosition);
			_ = item.ItemAppearAnimation.PivotNormal;
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).ItemAppearAnimation.SetPivotNormal(item.ItemAppearAnimation.PivotNormal);
		}
		if (item.DepthOfField != null)
		{
			if (item.DepthOfField.FocusDistance != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).DepthOfField.SetFocusDistance(item.DepthOfField.FocusDistance);
			}
			if (item.DepthOfField.FocalLength != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).DepthOfField.SetFocalLength(item.DepthOfField.FocalLength);
			}
			if (item.DepthOfField.Aperture != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).DepthOfField.SetAperture(item.DepthOfField.Aperture);
			}
		}
		if (item.Filter != null)
		{
			if (item.Filter.Filter != 0L)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Filter.SetFilter(item.Filter.Filter);
			}
			if (item.Filter.FilterIntensity != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Filter.SetFilterIntensity(item.Filter.FilterIntensity);
			}
		}
		if (item.Outcomes != null)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_SetArraySize(item.Outcomes.Length);
			for (int l = 0; l < item.Outcomes.Length; l++)
			{
				Outcome outcome = item.Outcomes[l];
				ulong gUID5 = outcome.GUID;
				if (outcome.GUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetGUID(outcome.GUID);
				}
				if (outcome.Type != OutcomeType.None)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetType(outcome.Type);
				}
				if (outcome.Timing != ActionTiming.Start)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetTiming(outcome.Timing);
				}
				if (outcome.Skill != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkill(outcome.Skill);
				}
				if (outcome.SkillLevelToSet != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkillLevelToSet(outcome.SkillLevelToSet);
				}
				if (outcome.SkillExperienceGained != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkillExperienceGained(outcome.SkillExperienceGained);
				}
				if (outcome.AmongSkillsAlreadyPractised)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAmongSkillsAlreadyPractised(outcome.AmongSkillsAlreadyPractised);
				}
				if (outcome.AmongSkillsUsefulForOccupation)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAmongSkillsUsefulForOccupation(outcome.AmongSkillsUsefulForOccupation);
				}
				if (outcome.AmongSkillsWorkedOnToday)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAmongSkillsWorkedOnToday(outcome.AmongSkillsWorkedOnToday);
				}
				if (outcome.PreventSkillLevelUp)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetPreventSkillLevelUp(outcome.PreventSkillLevelUp);
				}
				if (outcome.MessageToCall != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetMessageToCall(outcome.MessageToCall);
				}
				if (outcome.CheatToCall != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCheatToCall(outcome.CheatToCall);
				}
				if (outcome.LabelToAffect != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetLabelToAffect(outcome.LabelToAffect);
				}
				if (outcome.LabelToImprove != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetLabelToImprove(outcome.LabelToImprove);
				}
				if (outcome.InformationToGet != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetInformationToGet(outcome.InformationToGet);
				}
				if (outcome.Occupation != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetOccupation(outcome.Occupation);
				}
				if (outcome.TargetsSpecificCharacter)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetTargetsSpecificCharacter(outcome.TargetsSpecificCharacter);
				}
				if (outcome.CharacterIndex != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCharacterIndex(outcome.CharacterIndex);
				}
				if (outcome.BillableElement != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetBillableElement(outcome.BillableElement);
				}
				if (outcome.UsageAmount != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetUsageAmount(outcome.UsageAmount);
				}
				if (outcome.MoneyAmount != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetMoneyAmount(outcome.MoneyAmount);
				}
				if (outcome.MoneyAmounts != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.MoneyAmounts_SetArraySize(outcome.MoneyAmounts.Length);
					for (int m = 0; m < outcome.MoneyAmounts.Length; m++)
					{
						IntAndGuid intAndGuid = outcome.MoneyAmounts[m];
						ulong gUID6 = intAndGuid.GUID;
						if (intAndGuid.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.MoneyAmounts_GetArrayElement(m, gUID6)
								.SetGUID(intAndGuid.GUID);
						}
						if (intAndGuid.Value != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.MoneyAmounts_GetArrayElement(m, gUID6)
								.SetValue(intAndGuid.Value);
						}
					}
				}
				if (outcome.MoneyOdds != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.MoneyOdds_SetArraySize(outcome.MoneyOdds.Length);
					for (int n = 0; n < outcome.MoneyOdds.Length; n++)
					{
						IntAndGuid intAndGuid2 = outcome.MoneyOdds[n];
						ulong gUID7 = intAndGuid2.GUID;
						if (intAndGuid2.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.MoneyOdds_GetArrayElement(n, gUID7)
								.SetGUID(intAndGuid2.GUID);
						}
						if (intAndGuid2.Value != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.MoneyOdds_GetArrayElement(n, gUID7)
								.SetValue(intAndGuid2.Value);
						}
					}
				}
				if (outcome.SkinMoneyProperty != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkinMoneyProperty(outcome.SkinMoneyProperty);
				}
				if (outcome.StanceChangeValue != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetStanceChangeValue(outcome.StanceChangeValue);
				}
				if (outcome.OutcomesSuccess != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.OutcomesSuccess_SetArraySize(outcome.OutcomesSuccess.Length);
					for (int num2 = 0; num2 < outcome.OutcomesSuccess.Length; num2++)
					{
						Outcome outcome2 = outcome.OutcomesSuccess[num2];
						ulong gUID8 = outcome2.GUID;
						if (outcome2.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetGUID(outcome2.GUID);
						}
						if (outcome2.Type != OutcomeType.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetType(outcome2.Type);
						}
						if (outcome2.Timing != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetTiming(outcome2.Timing);
						}
						if (outcome2.Skill != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkill(outcome2.Skill);
						}
						if (outcome2.SkillLevelToSet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkillLevelToSet(outcome2.SkillLevelToSet);
						}
						if (outcome2.SkillExperienceGained != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkillExperienceGained(outcome2.SkillExperienceGained);
						}
						if (outcome2.AmongSkillsAlreadyPractised)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAmongSkillsAlreadyPractised(outcome2.AmongSkillsAlreadyPractised);
						}
						if (outcome2.AmongSkillsUsefulForOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAmongSkillsUsefulForOccupation(outcome2.AmongSkillsUsefulForOccupation);
						}
						if (outcome2.AmongSkillsWorkedOnToday)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAmongSkillsWorkedOnToday(outcome2.AmongSkillsWorkedOnToday);
						}
						if (outcome2.PreventSkillLevelUp)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetPreventSkillLevelUp(outcome2.PreventSkillLevelUp);
						}
						if (outcome2.MessageToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetMessageToCall(outcome2.MessageToCall);
						}
						if (outcome2.CheatToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCheatToCall(outcome2.CheatToCall);
						}
						if (outcome2.LabelToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetLabelToAffect(outcome2.LabelToAffect);
						}
						if (outcome2.LabelToImprove != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetLabelToImprove(outcome2.LabelToImprove);
						}
						if (outcome2.InformationToGet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetInformationToGet(outcome2.InformationToGet);
						}
						if (outcome2.Occupation != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetOccupation(outcome2.Occupation);
						}
						if (outcome2.TargetsSpecificCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetTargetsSpecificCharacter(outcome2.TargetsSpecificCharacter);
						}
						if (outcome2.CharacterIndex != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCharacterIndex(outcome2.CharacterIndex);
						}
						if (outcome2.BillableElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetBillableElement(outcome2.BillableElement);
						}
						if (outcome2.UsageAmount != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetUsageAmount(outcome2.UsageAmount);
						}
						if (outcome2.MoneyAmount != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetMoneyAmount(outcome2.MoneyAmount);
						}
						if (outcome2.SkinMoneyProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkinMoneyProperty(outcome2.SkinMoneyProperty);
						}
						if (outcome2.StanceChangeValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetStanceChangeValue(outcome2.StanceChangeValue);
						}
						if (outcome2.UsesStaticSuccessRate)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetUsesStaticSuccessRate(outcome2.UsesStaticSuccessRate);
						}
						if (outcome2.IgnoreGlobalModifiers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetIgnoreGlobalModifiers(outcome2.IgnoreGlobalModifiers);
						}
						if (outcome2.SuccessRateBaseLevel != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSuccessRateBaseLevel(outcome2.SuccessRateBaseLevel);
						}
						if (outcome2.SuccessRate != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSuccessRate(outcome2.SuccessRate);
						}
						if (outcome2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetRandomSeedType(outcome2.RandomSeedType);
						}
						if (outcome2.InteractionSkinGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetInteractionSkinGUID(outcome2.InteractionSkinGUID);
						}
						if (outcome2.Notification != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNotification(outcome2.Notification);
						}
						if (outcome2.IgnoreNonHouseholdCharacters)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetIgnoreNonHouseholdCharacters(outcome2.IgnoreNonHouseholdCharacters);
						}
						if (outcome2.NotificationNoMoreSkins != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNotificationNoMoreSkins(outcome2.NotificationNoMoreSkins);
						}
						if (outcome2.NotificationAlreadyKnown != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNotificationAlreadyKnown(outcome2.NotificationAlreadyKnown);
						}
						if (outcome2.PrefabGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetPrefabGUID(outcome2.PrefabGUID);
						}
						if (outcome2.CatalogueItemGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCatalogueItemGUID(outcome2.CatalogueItemGUID);
						}
						if (outcome2.DoNotAttemptToAddDataItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetDoNotAttemptToAddDataItem(outcome2.DoNotAttemptToAddDataItem);
						}
						if (outcome2.ShowNotification)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetShowNotification(outcome2.ShowNotification);
						}
						if (outcome2.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCatalogueItemSkinnedByTag(outcome2.CatalogueItemSkinnedByTag);
						}
						if (outcome2.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome2.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome2.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCatalogueItemSkinnedByTagStepState(outcome2.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome2.CatalogueItemFurtherSkinned)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCatalogueItemFurtherSkinned(outcome2.CatalogueItemFurtherSkinned);
						}
						if (outcome2.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome2.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome2.CatalogueItemTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCatalogueItemTag(outcome2.CatalogueItemTag);
						}
						if (outcome2.CopyItemStates)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCopyItemStates(outcome2.CopyItemStates);
						}
						if (outcome2.WholeNumberOnly)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetWholeNumberOnly(outcome2.WholeNumberOnly);
						}
						if (outcome2.CollectibleElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCollectibleElement(outcome2.CollectibleElement);
						}
						if (outcome2.ItemLocatorTagGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetItemLocatorTagGUID(outcome2.ItemLocatorTagGUID);
						}
						if (outcome2.Want != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetWant(outcome2.Want);
						}
						if (outcome2.WantIgnoresLimit)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetWantIgnoresLimit(outcome2.WantIgnoresLimit);
						}
						if (outcome2.IsGenericEmotion)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetIsGenericEmotion(outcome2.IsGenericEmotion);
						}
						if (outcome2.Emotion != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetEmotion(outcome2.Emotion);
						}
						if (outcome2.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetExperienceToLevelUpPercentage(outcome2.ExperienceToLevelUpPercentage);
						}
						if (outcome2.IsSkillRangeValues)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetIsSkillRangeValues(outcome2.IsSkillRangeValues);
						}
						if (outcome2.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkillLevelRule(outcome2.SkillLevelRule);
						}
						if (outcome2.SkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkillLevelValue(outcome2.SkillLevelValue);
						}
						if (outcome2.StartSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetStartSkillLevelValue(outcome2.StartSkillLevelValue);
						}
						if (outcome2.EndSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetEndSkillLevelValue(outcome2.EndSkillLevelValue);
						}
						if (outcome2.EmotionType != EmotionsInControl.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetEmotionType(outcome2.EmotionType);
						}
						if (outcome2.ConsumeEmotionHasRules)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetConsumeEmotionHasRules(outcome2.ConsumeEmotionHasRules);
						}
						if (outcome2.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetConsumeEmotionRule(outcome2.ConsumeEmotionRule);
						}
						if (outcome2.ConsumeEmotionRuleValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetConsumeEmotionRuleValue(outcome2.ConsumeEmotionRuleValue);
						}
						if (outcome2.Secret != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSecret(outcome2.Secret);
						}
						if (outcome2.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAffectedOccupation(outcome2.AffectedOccupation);
						}
						if (outcome2.Company != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCompany(outcome2.Company);
						}
						if (outcome2.Unlockable != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetUnlockable(outcome2.Unlockable);
						}
						if (outcome2.NumberOfVacationDays != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNumberOfVacationDays(outcome2.NumberOfVacationDays);
						}
						if (outcome2.StayInCurrentInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetStayInCurrentInteraction(outcome2.StayInCurrentInteraction);
						}
						if (outcome2.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetItemTarget(outcome2.ItemTarget);
						}
						if (outcome2.GiveMoney)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetGiveMoney(outcome2.GiveMoney);
						}
						if (outcome2.BodyLocatorGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetBodyLocatorGUID(outcome2.BodyLocatorGUID);
						}
						if (outcome2.MakeTakenItemCreatedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetMakeTakenItemCreatedItem(outcome2.MakeTakenItemCreatedItem);
						}
						if (outcome2.InjectSkinFromItemIntoInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetInjectSkinFromItemIntoInteraction(outcome2.InjectSkinFromItemIntoInteraction);
						}
						if (outcome2.MakeItemPlacedOnClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetMakeItemPlacedOnClickedItem(outcome2.MakeItemPlacedOnClickedItem);
						}
						if (outcome2.InjectSkinnedSkin)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetInjectSkinnedSkin(outcome2.InjectSkinnedSkin);
						}
						if (outcome2.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkinPropertyTagToGrabSkinFrom(outcome2.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome2.Duration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetDuration(outcome2.Duration);
						}
						if (outcome2.PullCovers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetPullCovers(outcome2.PullCovers);
						}
						if (outcome2.RemoveFromDeformation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetRemoveFromDeformation(outcome2.RemoveFromDeformation);
						}
						if (outcome2.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetItemDirtinessLogic(outcome2.ItemDirtinessLogic);
						}
						if (outcome2.SkinToInject != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkinToInject(outcome2.SkinToInject);
						}
						if (outcome2.ItemSkinType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetItemSkinType(outcome2.ItemSkinType);
						}
						if (outcome2.SkinSkillRequirementProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkinSkillRequirementProperty(outcome2.SkinSkillRequirementProperty);
						}
						if (outcome2.AudioContainerSkinTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAudioContainerSkinTag(outcome2.AudioContainerSkinTag);
						}
						if (outcome2.Equipment != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetEquipment(outcome2.Equipment);
						}
						if (outcome2.NeedToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNeedToAffect(outcome2.NeedToAffect);
						}
						if (outcome2.StatusEffectGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetStatusEffectGUID(outcome2.StatusEffectGUID);
						}
						if (outcome2.StatusEffectHasOverrideDuration)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetStatusEffectHasOverrideDuration(outcome2.StatusEffectHasOverrideDuration);
						}
						if (outcome2.StatusEffectOverrideDuration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetStatusEffectOverrideDuration(outcome2.StatusEffectOverrideDuration);
						}
						if (outcome2.ShowStatusEffectAdded)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetShowStatusEffectAdded(outcome2.ShowStatusEffectAdded);
						}
						if (outcome2.PersonalityExperienceGained != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetPersonalityExperienceGained(outcome2.PersonalityExperienceGained);
						}
						if (outcome2.BasedOnVariable)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetBasedOnVariable(outcome2.BasedOnVariable);
						}
						if (outcome2.Multiplier != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetMultiplier(outcome2.Multiplier);
						}
						if (outcome2.NeedDecayValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNeedDecayValue(outcome2.NeedDecayValue);
						}
						if (outcome2.NeedReliefValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNeedReliefValue(outcome2.NeedReliefValue);
						}
						if (outcome2.NeedValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNeedValue(outcome2.NeedValue);
						}
						if (outcome2.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSkillPercentageValueToLevelUp(outcome2.SkillPercentageValueToLevelUp);
						}
						if (outcome2.FloatingTextProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetFloatingTextProfile(outcome2.FloatingTextProfile);
						}
						if (outcome2.FloatingTextTranslationKey != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetFloatingTextTranslationKey(outcome2.FloatingTextTranslationKey);
						}
						if (outcome2.NumberOfPoints != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNumberOfPoints(outcome2.NumberOfPoints);
						}
						if (outcome2.Domain != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetDomain(outcome2.Domain);
						}
						if (outcome2.Increment != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetIncrement(outcome2.Increment);
						}
						if (outcome2.UnlockableValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetUnlockableValue(outcome2.UnlockableValue);
						}
						if (outcome2.MakeTargetMainCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetMakeTargetMainCharacter(outcome2.MakeTargetMainCharacter);
						}
						if (outcome2.IgnoringSelf)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetIgnoringSelf(outcome2.IgnoringSelf);
						}
						if (outcome2.MinutesValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetMinutesValue(outcome2.MinutesValue);
						}
						if (outcome2.AngleOffset != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAngleOffset(outcome2.AngleOffset);
						}
						if (outcome2.SpecialLot != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSpecialLot(outcome2.SpecialLot);
						}
						if (outcome2.ScrollingEnvironmentSquence != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetScrollingEnvironmentSquence(outcome2.ScrollingEnvironmentSquence);
						}
						if (outcome2.AchievementToTrigger != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAchievementToTrigger(outcome2.AchievementToTrigger);
						}
						if (outcome2.Name != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetName(outcome2.Name);
						}
						if (outcome2.NormalizedPosition != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNormalizedPosition(outcome2.NormalizedPosition);
						}
						if (outcome2.Storyboard != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetStoryboard(outcome2.Storyboard);
						}
						if (outcome2.OutfitType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetOutfitType(outcome2.OutfitType);
						}
						if (outcome2.SpecificOutfit != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetSpecificOutfit(outcome2.SpecificOutfit);
						}
						if (outcome2.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetLimitedCharacterCreatorAccess(outcome2.LimitedCharacterCreatorAccess);
						}
						if (outcome2.Value != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetValue(outcome2.Value);
						}
						if (outcome2.CalendarEvent != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCalendarEvent(outcome2.CalendarEvent);
						}
						if (outcome2.Goal != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetGoal(outcome2.Goal);
						}
						if (outcome2.Letter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetLetter(outcome2.Letter);
						}
						if (outcome2.Aura != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAura(outcome2.Aura);
						}
						if (outcome2.AlsoUpdateInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAlsoUpdateInteraction(outcome2.AlsoUpdateInteraction);
						}
						if (outcome2.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetItemPlacementSlotsTypeGUID(outcome2.ItemPlacementSlotsTypeGUID);
						}
						if (outcome2.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome2.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome2.PageToOpen != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetPageToOpen(outcome2.PageToOpen);
						}
						if (outcome2.AudioContainer != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetAudioContainer(outcome2.AudioContainer);
						}
						if (outcome2.TownAutonomyRule != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetTownAutonomyRule(outcome2.TownAutonomyRule);
						}
						if (outcome2.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetNotificationOnUserSelectedCharacter(outcome2.NotificationOnUserSelectedCharacter);
						}
						if (outcome2.DropOnFloor)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetDropOnFloor(outcome2.DropOnFloor);
						}
						if (outcome2.FastTravelMethod != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetFastTravelMethod(outcome2.FastTravelMethod);
						}
						if (outcome2.LotTypeToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetLotTypeToZoom(outcome2.LotTypeToZoom);
						}
						if (outcome2.CompanyLotToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCompanyLotToZoom(outcome2.CompanyLotToZoom);
						}
						if (outcome2.LotGUIDToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetLotGUIDToZoom(outcome2.LotGUIDToZoom);
						}
						if (outcome2.CameraShakeProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesSuccess_GetArrayElement(num2, gUID8)
								.SetCameraShakeProfile(outcome2.CameraShakeProfile);
						}
					}
				}
				if (outcome.OutcomesFailure != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.OutcomesFailure_SetArraySize(outcome.OutcomesFailure.Length);
					for (int num3 = 0; num3 < outcome.OutcomesFailure.Length; num3++)
					{
						Outcome outcome3 = outcome.OutcomesFailure[num3];
						ulong gUID9 = outcome3.GUID;
						if (outcome3.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetGUID(outcome3.GUID);
						}
						if (outcome3.Type != OutcomeType.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetType(outcome3.Type);
						}
						if (outcome3.Timing != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetTiming(outcome3.Timing);
						}
						if (outcome3.Skill != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkill(outcome3.Skill);
						}
						if (outcome3.SkillLevelToSet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkillLevelToSet(outcome3.SkillLevelToSet);
						}
						if (outcome3.SkillExperienceGained != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkillExperienceGained(outcome3.SkillExperienceGained);
						}
						if (outcome3.AmongSkillsAlreadyPractised)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAmongSkillsAlreadyPractised(outcome3.AmongSkillsAlreadyPractised);
						}
						if (outcome3.AmongSkillsUsefulForOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAmongSkillsUsefulForOccupation(outcome3.AmongSkillsUsefulForOccupation);
						}
						if (outcome3.AmongSkillsWorkedOnToday)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAmongSkillsWorkedOnToday(outcome3.AmongSkillsWorkedOnToday);
						}
						if (outcome3.PreventSkillLevelUp)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetPreventSkillLevelUp(outcome3.PreventSkillLevelUp);
						}
						if (outcome3.MessageToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetMessageToCall(outcome3.MessageToCall);
						}
						if (outcome3.CheatToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCheatToCall(outcome3.CheatToCall);
						}
						if (outcome3.LabelToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetLabelToAffect(outcome3.LabelToAffect);
						}
						if (outcome3.LabelToImprove != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetLabelToImprove(outcome3.LabelToImprove);
						}
						if (outcome3.InformationToGet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetInformationToGet(outcome3.InformationToGet);
						}
						if (outcome3.Occupation != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetOccupation(outcome3.Occupation);
						}
						if (outcome3.TargetsSpecificCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetTargetsSpecificCharacter(outcome3.TargetsSpecificCharacter);
						}
						if (outcome3.CharacterIndex != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCharacterIndex(outcome3.CharacterIndex);
						}
						if (outcome3.BillableElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetBillableElement(outcome3.BillableElement);
						}
						if (outcome3.UsageAmount != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetUsageAmount(outcome3.UsageAmount);
						}
						if (outcome3.MoneyAmount != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetMoneyAmount(outcome3.MoneyAmount);
						}
						if (outcome3.SkinMoneyProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkinMoneyProperty(outcome3.SkinMoneyProperty);
						}
						if (outcome3.StanceChangeValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetStanceChangeValue(outcome3.StanceChangeValue);
						}
						if (outcome3.UsesStaticSuccessRate)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetUsesStaticSuccessRate(outcome3.UsesStaticSuccessRate);
						}
						if (outcome3.IgnoreGlobalModifiers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetIgnoreGlobalModifiers(outcome3.IgnoreGlobalModifiers);
						}
						if (outcome3.SuccessRateBaseLevel != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSuccessRateBaseLevel(outcome3.SuccessRateBaseLevel);
						}
						if (outcome3.SuccessRate != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSuccessRate(outcome3.SuccessRate);
						}
						if (outcome3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetRandomSeedType(outcome3.RandomSeedType);
						}
						if (outcome3.InteractionSkinGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetInteractionSkinGUID(outcome3.InteractionSkinGUID);
						}
						if (outcome3.Notification != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNotification(outcome3.Notification);
						}
						if (outcome3.IgnoreNonHouseholdCharacters)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetIgnoreNonHouseholdCharacters(outcome3.IgnoreNonHouseholdCharacters);
						}
						if (outcome3.NotificationNoMoreSkins != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNotificationNoMoreSkins(outcome3.NotificationNoMoreSkins);
						}
						if (outcome3.NotificationAlreadyKnown != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNotificationAlreadyKnown(outcome3.NotificationAlreadyKnown);
						}
						if (outcome3.PrefabGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetPrefabGUID(outcome3.PrefabGUID);
						}
						if (outcome3.CatalogueItemGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCatalogueItemGUID(outcome3.CatalogueItemGUID);
						}
						if (outcome3.DoNotAttemptToAddDataItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetDoNotAttemptToAddDataItem(outcome3.DoNotAttemptToAddDataItem);
						}
						if (outcome3.ShowNotification)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetShowNotification(outcome3.ShowNotification);
						}
						if (outcome3.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCatalogueItemSkinnedByTag(outcome3.CatalogueItemSkinnedByTag);
						}
						if (outcome3.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome3.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome3.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCatalogueItemSkinnedByTagStepState(outcome3.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome3.CatalogueItemFurtherSkinned)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCatalogueItemFurtherSkinned(outcome3.CatalogueItemFurtherSkinned);
						}
						if (outcome3.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome3.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome3.CatalogueItemTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCatalogueItemTag(outcome3.CatalogueItemTag);
						}
						if (outcome3.CopyItemStates)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCopyItemStates(outcome3.CopyItemStates);
						}
						if (outcome3.WholeNumberOnly)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetWholeNumberOnly(outcome3.WholeNumberOnly);
						}
						if (outcome3.CollectibleElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCollectibleElement(outcome3.CollectibleElement);
						}
						if (outcome3.ItemLocatorTagGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetItemLocatorTagGUID(outcome3.ItemLocatorTagGUID);
						}
						if (outcome3.Want != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetWant(outcome3.Want);
						}
						if (outcome3.WantIgnoresLimit)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetWantIgnoresLimit(outcome3.WantIgnoresLimit);
						}
						if (outcome3.IsGenericEmotion)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetIsGenericEmotion(outcome3.IsGenericEmotion);
						}
						if (outcome3.Emotion != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetEmotion(outcome3.Emotion);
						}
						if (outcome3.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetExperienceToLevelUpPercentage(outcome3.ExperienceToLevelUpPercentage);
						}
						if (outcome3.IsSkillRangeValues)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetIsSkillRangeValues(outcome3.IsSkillRangeValues);
						}
						if (outcome3.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkillLevelRule(outcome3.SkillLevelRule);
						}
						if (outcome3.SkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkillLevelValue(outcome3.SkillLevelValue);
						}
						if (outcome3.StartSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetStartSkillLevelValue(outcome3.StartSkillLevelValue);
						}
						if (outcome3.EndSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetEndSkillLevelValue(outcome3.EndSkillLevelValue);
						}
						if (outcome3.EmotionType != EmotionsInControl.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetEmotionType(outcome3.EmotionType);
						}
						if (outcome3.ConsumeEmotionHasRules)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetConsumeEmotionHasRules(outcome3.ConsumeEmotionHasRules);
						}
						if (outcome3.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetConsumeEmotionRule(outcome3.ConsumeEmotionRule);
						}
						if (outcome3.ConsumeEmotionRuleValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetConsumeEmotionRuleValue(outcome3.ConsumeEmotionRuleValue);
						}
						if (outcome3.Secret != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSecret(outcome3.Secret);
						}
						if (outcome3.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAffectedOccupation(outcome3.AffectedOccupation);
						}
						if (outcome3.Company != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCompany(outcome3.Company);
						}
						if (outcome3.Unlockable != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetUnlockable(outcome3.Unlockable);
						}
						if (outcome3.NumberOfVacationDays != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNumberOfVacationDays(outcome3.NumberOfVacationDays);
						}
						if (outcome3.StayInCurrentInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetStayInCurrentInteraction(outcome3.StayInCurrentInteraction);
						}
						if (outcome3.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetItemTarget(outcome3.ItemTarget);
						}
						if (outcome3.GiveMoney)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetGiveMoney(outcome3.GiveMoney);
						}
						if (outcome3.BodyLocatorGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetBodyLocatorGUID(outcome3.BodyLocatorGUID);
						}
						if (outcome3.MakeTakenItemCreatedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetMakeTakenItemCreatedItem(outcome3.MakeTakenItemCreatedItem);
						}
						if (outcome3.InjectSkinFromItemIntoInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetInjectSkinFromItemIntoInteraction(outcome3.InjectSkinFromItemIntoInteraction);
						}
						if (outcome3.MakeItemPlacedOnClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetMakeItemPlacedOnClickedItem(outcome3.MakeItemPlacedOnClickedItem);
						}
						if (outcome3.InjectSkinnedSkin)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetInjectSkinnedSkin(outcome3.InjectSkinnedSkin);
						}
						if (outcome3.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkinPropertyTagToGrabSkinFrom(outcome3.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome3.Duration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetDuration(outcome3.Duration);
						}
						if (outcome3.PullCovers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetPullCovers(outcome3.PullCovers);
						}
						if (outcome3.RemoveFromDeformation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetRemoveFromDeformation(outcome3.RemoveFromDeformation);
						}
						if (outcome3.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetItemDirtinessLogic(outcome3.ItemDirtinessLogic);
						}
						if (outcome3.SkinToInject != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkinToInject(outcome3.SkinToInject);
						}
						if (outcome3.ItemSkinType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetItemSkinType(outcome3.ItemSkinType);
						}
						if (outcome3.SkinSkillRequirementProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkinSkillRequirementProperty(outcome3.SkinSkillRequirementProperty);
						}
						if (outcome3.AudioContainerSkinTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAudioContainerSkinTag(outcome3.AudioContainerSkinTag);
						}
						if (outcome3.Equipment != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetEquipment(outcome3.Equipment);
						}
						if (outcome3.NeedToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNeedToAffect(outcome3.NeedToAffect);
						}
						if (outcome3.StatusEffectGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetStatusEffectGUID(outcome3.StatusEffectGUID);
						}
						if (outcome3.StatusEffectHasOverrideDuration)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetStatusEffectHasOverrideDuration(outcome3.StatusEffectHasOverrideDuration);
						}
						if (outcome3.StatusEffectOverrideDuration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetStatusEffectOverrideDuration(outcome3.StatusEffectOverrideDuration);
						}
						if (outcome3.ShowStatusEffectAdded)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetShowStatusEffectAdded(outcome3.ShowStatusEffectAdded);
						}
						if (outcome3.PersonalityExperienceGained != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetPersonalityExperienceGained(outcome3.PersonalityExperienceGained);
						}
						if (outcome3.BasedOnVariable)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetBasedOnVariable(outcome3.BasedOnVariable);
						}
						if (outcome3.Multiplier != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetMultiplier(outcome3.Multiplier);
						}
						if (outcome3.NeedDecayValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNeedDecayValue(outcome3.NeedDecayValue);
						}
						if (outcome3.NeedReliefValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNeedReliefValue(outcome3.NeedReliefValue);
						}
						if (outcome3.NeedValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNeedValue(outcome3.NeedValue);
						}
						if (outcome3.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSkillPercentageValueToLevelUp(outcome3.SkillPercentageValueToLevelUp);
						}
						if (outcome3.FloatingTextProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetFloatingTextProfile(outcome3.FloatingTextProfile);
						}
						if (outcome3.FloatingTextTranslationKey != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetFloatingTextTranslationKey(outcome3.FloatingTextTranslationKey);
						}
						if (outcome3.NumberOfPoints != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNumberOfPoints(outcome3.NumberOfPoints);
						}
						if (outcome3.Domain != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetDomain(outcome3.Domain);
						}
						if (outcome3.Increment != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetIncrement(outcome3.Increment);
						}
						if (outcome3.UnlockableValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetUnlockableValue(outcome3.UnlockableValue);
						}
						if (outcome3.MakeTargetMainCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetMakeTargetMainCharacter(outcome3.MakeTargetMainCharacter);
						}
						if (outcome3.IgnoringSelf)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetIgnoringSelf(outcome3.IgnoringSelf);
						}
						if (outcome3.MinutesValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetMinutesValue(outcome3.MinutesValue);
						}
						if (outcome3.AngleOffset != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAngleOffset(outcome3.AngleOffset);
						}
						if (outcome3.SpecialLot != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSpecialLot(outcome3.SpecialLot);
						}
						if (outcome3.ScrollingEnvironmentSquence != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetScrollingEnvironmentSquence(outcome3.ScrollingEnvironmentSquence);
						}
						if (outcome3.AchievementToTrigger != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAchievementToTrigger(outcome3.AchievementToTrigger);
						}
						if (outcome3.Name != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetName(outcome3.Name);
						}
						if (outcome3.NormalizedPosition != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNormalizedPosition(outcome3.NormalizedPosition);
						}
						if (outcome3.Storyboard != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetStoryboard(outcome3.Storyboard);
						}
						if (outcome3.OutfitType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetOutfitType(outcome3.OutfitType);
						}
						if (outcome3.SpecificOutfit != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetSpecificOutfit(outcome3.SpecificOutfit);
						}
						if (outcome3.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetLimitedCharacterCreatorAccess(outcome3.LimitedCharacterCreatorAccess);
						}
						if (outcome3.Value != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetValue(outcome3.Value);
						}
						if (outcome3.CalendarEvent != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCalendarEvent(outcome3.CalendarEvent);
						}
						if (outcome3.Goal != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetGoal(outcome3.Goal);
						}
						if (outcome3.Letter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetLetter(outcome3.Letter);
						}
						if (outcome3.Aura != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAura(outcome3.Aura);
						}
						if (outcome3.AlsoUpdateInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAlsoUpdateInteraction(outcome3.AlsoUpdateInteraction);
						}
						if (outcome3.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetItemPlacementSlotsTypeGUID(outcome3.ItemPlacementSlotsTypeGUID);
						}
						if (outcome3.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome3.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome3.PageToOpen != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetPageToOpen(outcome3.PageToOpen);
						}
						if (outcome3.AudioContainer != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetAudioContainer(outcome3.AudioContainer);
						}
						if (outcome3.TownAutonomyRule != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetTownAutonomyRule(outcome3.TownAutonomyRule);
						}
						if (outcome3.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetNotificationOnUserSelectedCharacter(outcome3.NotificationOnUserSelectedCharacter);
						}
						if (outcome3.DropOnFloor)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetDropOnFloor(outcome3.DropOnFloor);
						}
						if (outcome3.FastTravelMethod != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetFastTravelMethod(outcome3.FastTravelMethod);
						}
						if (outcome3.LotTypeToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetLotTypeToZoom(outcome3.LotTypeToZoom);
						}
						if (outcome3.CompanyLotToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCompanyLotToZoom(outcome3.CompanyLotToZoom);
						}
						if (outcome3.LotGUIDToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetLotGUIDToZoom(outcome3.LotGUIDToZoom);
						}
						if (outcome3.CameraShakeProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesFailure_GetArrayElement(num3, gUID9)
								.SetCameraShakeProfile(outcome3.CameraShakeProfile);
						}
					}
				}
				if (outcome.UsesStaticSuccessRate)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetUsesStaticSuccessRate(outcome.UsesStaticSuccessRate);
				}
				if (outcome.IgnoreGlobalModifiers)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetIgnoreGlobalModifiers(outcome.IgnoreGlobalModifiers);
				}
				if (outcome.SuccessRateBaseLevel != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSuccessRateBaseLevel(outcome.SuccessRateBaseLevel);
				}
				if (outcome.SuccessRate != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSuccessRate(outcome.SuccessRate);
				}
				if (outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetRandomSeedType(outcome.RandomSeedType);
				}
				if (outcome.SuccessRateModifiers != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SuccessRateModifiers_SetArraySize(outcome.SuccessRateModifiers.Length);
					for (int num4 = 0; num4 < outcome.SuccessRateModifiers.Length; num4++)
					{
						UlongAndGuid ulongAndGuid = outcome.SuccessRateModifiers[num4];
						ulong gUID10 = ulongAndGuid.GUID;
						if (ulongAndGuid.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.SuccessRateModifiers_GetArrayElement(num4, gUID10)
								.SetGUID(ulongAndGuid.GUID);
						}
						if (ulongAndGuid.Value != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.SuccessRateModifiers_GetArrayElement(num4, gUID10)
								.SetValue(ulongAndGuid.Value);
						}
					}
				}
				if (outcome.InjectedInteraction != null)
				{
					if (outcome.InjectedInteraction.InjectedInteraction != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.InjectedInteraction.SetInjectedInteraction(outcome.InjectedInteraction.InjectedInteraction);
					}
					if (outcome.InjectedInteraction.Priority != InjectionPriority.CancelAllActions)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.InjectedInteraction.SetPriority(outcome.InjectedInteraction.Priority);
					}
					if (outcome.InjectedInteraction.TargetPosition != TargetPositionOfInjectedInteraction.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.InjectedInteraction.SetTargetPosition(outcome.InjectedInteraction.TargetPosition);
					}
					if (outcome.InjectedInteraction.TargetOtherCharacter != TargetOtherCharacterOfInjectedInteraction.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.InjectedInteraction.SetTargetOtherCharacter(outcome.InjectedInteraction.TargetOtherCharacter);
					}
					if (outcome.InjectedInteraction.InjectToFirstCharacterOnly)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.InjectedInteraction.SetInjectToFirstCharacterOnly(outcome.InjectedInteraction.InjectToFirstCharacterOnly);
					}
					if (outcome.InjectedInteraction.InjectItemSlotAsTargetItem)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.InjectedInteraction.SetInjectItemSlotAsTargetItem(outcome.InjectedInteraction.InjectItemSlotAsTargetItem);
					}
					if (outcome.InjectedInteraction.InjectOtherCharacterAsTargetCharacter)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.InjectedInteraction.SetInjectOtherCharacterAsTargetCharacter(outcome.InjectedInteraction.InjectOtherCharacterAsTargetCharacter);
					}
				}
				if (outcome.InteractionSkinGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetInteractionSkinGUID(outcome.InteractionSkinGUID);
				}
				if (outcome.Notification != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNotification(outcome.Notification);
				}
				if (outcome.IgnoreNonHouseholdCharacters)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetIgnoreNonHouseholdCharacters(outcome.IgnoreNonHouseholdCharacters);
				}
				if (outcome.NotificationNoMoreSkins != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNotificationNoMoreSkins(outcome.NotificationNoMoreSkins);
				}
				if (outcome.NotificationAlreadyKnown != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNotificationAlreadyKnown(outcome.NotificationAlreadyKnown);
				}
				if (outcome.ChangeStateEffect != null)
				{
					if (outcome.ChangeStateEffect.Duration != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.ChangeStateEffect.SetDuration(outcome.ChangeStateEffect.Duration);
					}
					if (outcome.ChangeStateEffect.Instant)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.ChangeStateEffect.SetInstant(outcome.ChangeStateEffect.Instant);
					}
					if (outcome.ChangeStateEffect.State != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.ChangeStateEffect.SetState(outcome.ChangeStateEffect.State);
					}
					if (outcome.ChangeStateEffect.StateEffect != StateRuleEffect.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.ChangeStateEffect.SetStateEffect(outcome.ChangeStateEffect.StateEffect);
					}
					if (outcome.ChangeStateEffect.Value != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.ChangeStateEffect.SetValue(outcome.ChangeStateEffect.Value);
					}
				}
				if (outcome.PrefabGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetPrefabGUID(outcome.PrefabGUID);
				}
				if (outcome.CatalogueItemGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCatalogueItemGUID(outcome.CatalogueItemGUID);
				}
				if (outcome.DoNotAttemptToAddDataItem)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetDoNotAttemptToAddDataItem(outcome.DoNotAttemptToAddDataItem);
				}
				if (outcome.ShowNotification)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetShowNotification(outcome.ShowNotification);
				}
				if (outcome.CatalogueItemSkinnedByTag != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCatalogueItemSkinnedByTag(outcome.CatalogueItemSkinnedByTag);
				}
				if (outcome.CatalogueItemSkinnedByTagHasSteps)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCatalogueItemSkinnedByTagHasSteps(outcome.CatalogueItemSkinnedByTagHasSteps);
				}
				if (outcome.CatalogueItemSkinnedByTagStepState != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCatalogueItemSkinnedByTagStepState(outcome.CatalogueItemSkinnedByTagStepState);
				}
				if (outcome.CatalogueItemFurtherSkinned)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCatalogueItemFurtherSkinned(outcome.CatalogueItemFurtherSkinned);
				}
				if (outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCatalogueItemFurtherSkinnedByTagStepState(outcome.CatalogueItemFurtherSkinnedByTagStepState);
				}
				if (outcome.CatalogueItemTag != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCatalogueItemTag(outcome.CatalogueItemTag);
				}
				if (outcome.CopyItemStates)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCopyItemStates(outcome.CopyItemStates);
				}
				if (outcome.WholeNumberOnly)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetWholeNumberOnly(outcome.WholeNumberOnly);
				}
				if (outcome.CollectibleElement != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCollectibleElement(outcome.CollectibleElement);
				}
				if (outcome.ItemLocatorTagGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetItemLocatorTagGUID(outcome.ItemLocatorTagGUID);
				}
				if (outcome.PriorityLocatorTag != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.PriorityLocatorTag_SetArraySize(outcome.PriorityLocatorTag.Length);
					for (int num5 = 0; num5 < outcome.PriorityLocatorTag.Length; num5++)
					{
						UlongAndGuid ulongAndGuid2 = outcome.PriorityLocatorTag[num5];
						ulong gUID11 = ulongAndGuid2.GUID;
						if (ulongAndGuid2.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.PriorityLocatorTag_GetArrayElement(num5, gUID11)
								.SetGUID(ulongAndGuid2.GUID);
						}
						if (ulongAndGuid2.Value != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.PriorityLocatorTag_GetArrayElement(num5, gUID11)
								.SetValue(ulongAndGuid2.Value);
						}
					}
				}
				if (outcome.Want != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetWant(outcome.Want);
				}
				if (outcome.WantIgnoresLimit)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetWantIgnoresLimit(outcome.WantIgnoresLimit);
				}
				if (outcome.TargettedCharacterRequirement != null)
				{
					if (outcome.TargettedCharacterRequirement.GUID != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetGUID(outcome.TargettedCharacterRequirement.GUID);
					}
					if (outcome.TargettedCharacterRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetType(outcome.TargettedCharacterRequirement.Type);
					}
					if (outcome.TargettedCharacterRequirement.IgnoringSelf)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetIgnoringSelf(outcome.TargettedCharacterRequirement.IgnoringSelf);
					}
					if (outcome.TargettedCharacterRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOneSideOfPairMustBeInHousehold(outcome.TargettedCharacterRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.RecentAction != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRecentAction(outcome.TargettedCharacterRequirement.RecentAction);
					}
					if (outcome.TargettedCharacterRequirement.RelationshipLabel != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRelationshipLabel(outcome.TargettedCharacterRequirement.RelationshipLabel);
					}
					if (outcome.TargettedCharacterRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRelationshipLabelUseEquivalences(outcome.TargettedCharacterRequirement.RelationshipLabelUseEquivalences);
					}
					if (outcome.TargettedCharacterRequirement.WithRelationshipLabel != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetWithRelationshipLabel(outcome.TargettedCharacterRequirement.WithRelationshipLabel);
					}
					if (outcome.TargettedCharacterRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOtherCharacterMustBeInHousehold(outcome.TargettedCharacterRequirement.OtherCharacterMustBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOtherCharacterMustNotBeInHousehold(outcome.TargettedCharacterRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.Skill != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSkill(outcome.TargettedCharacterRequirement.Skill);
					}
					if (outcome.TargettedCharacterRequirement.ItemSkinType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetItemSkinType(outcome.TargettedCharacterRequirement.ItemSkinType);
					}
					if (outcome.TargettedCharacterRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSkinSkillRequirementProperty(outcome.TargettedCharacterRequirement.SkinSkillRequirementProperty);
					}
					if (outcome.TargettedCharacterRequirement.InteractionSkin != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetInteractionSkin(outcome.TargettedCharacterRequirement.InteractionSkin);
					}
					if (outcome.TargettedCharacterRequirement.IgnoreKnowledgeSkills)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetIgnoreKnowledgeSkills(outcome.TargettedCharacterRequirement.IgnoreKnowledgeSkills);
					}
					if (outcome.TargettedCharacterRequirement.WithLevelRequirement)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetWithLevelRequirement(outcome.TargettedCharacterRequirement.WithLevelRequirement);
					}
					if (outcome.TargettedCharacterRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSkillLevelingRequirementRule(outcome.TargettedCharacterRequirement.SkillLevelingRequirementRule);
					}
					if (outcome.TargettedCharacterRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSkillLevelingRequirementValue(outcome.TargettedCharacterRequirement.SkillLevelingRequirementValue);
					}
					if (outcome.TargettedCharacterRequirement.Want != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetWant(outcome.TargettedCharacterRequirement.Want);
					}
					if (outcome.TargettedCharacterRequirement.Aura != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetAura(outcome.TargettedCharacterRequirement.Aura);
					}
					if (outcome.TargettedCharacterRequirement.Occupation != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOccupation(outcome.TargettedCharacterRequirement.Occupation);
					}
					if (outcome.TargettedCharacterRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOccupationType(outcome.TargettedCharacterRequirement.OccupationType);
					}
					if (outcome.TargettedCharacterRequirement.OccupationUnlockable != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOccupationUnlockable(outcome.TargettedCharacterRequirement.OccupationUnlockable);
					}
					if (outcome.TargettedCharacterRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetIsUnlockableFromPresentOccupation(outcome.TargettedCharacterRequirement.IsUnlockableFromPresentOccupation);
					}
					if (outcome.TargettedCharacterRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOccupationFrom(outcome.TargettedCharacterRequirement.OccupationFrom);
					}
					if (outcome.TargettedCharacterRequirement.MinLevel != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetMinLevel(outcome.TargettedCharacterRequirement.MinLevel);
					}
					if (outcome.TargettedCharacterRequirement.CompanyTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCompanyTag(outcome.TargettedCharacterRequirement.CompanyTag);
					}
					if (outcome.TargettedCharacterRequirement.Company != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCompany(outcome.TargettedCharacterRequirement.Company);
					}
					if (outcome.TargettedCharacterRequirement.Domain != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetDomain(outcome.TargettedCharacterRequirement.Domain);
					}
					if (outcome.TargettedCharacterRequirement.Interaction != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetInteraction(outcome.TargettedCharacterRequirement.Interaction);
					}
					if (outcome.TargettedCharacterRequirement.InteractionGroup != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetInteractionGroup(outcome.TargettedCharacterRequirement.InteractionGroup);
					}
					if (outcome.TargettedCharacterRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetInteractionGroupToIgnore(outcome.TargettedCharacterRequirement.InteractionGroupToIgnore);
					}
					if (outcome.TargettedCharacterRequirement.ItemState != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetItemState(outcome.TargettedCharacterRequirement.ItemState);
					}
					if (outcome.TargettedCharacterRequirement.PersonalityTrait != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetPersonalityTrait(outcome.TargettedCharacterRequirement.PersonalityTrait);
					}
					if (outcome.TargettedCharacterRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOtherPersonalityTrait(outcome.TargettedCharacterRequirement.OtherPersonalityTrait);
					}
					if (outcome.TargettedCharacterRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetPersonalityTraitCategory(outcome.TargettedCharacterRequirement.PersonalityTraitCategory);
					}
					if (outcome.TargettedCharacterRequirement.LotType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetLotType(outcome.TargettedCharacterRequirement.LotType);
					}
					if (outcome.TargettedCharacterRequirement.IsLotTypeForbidden)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetIsLotTypeForbidden(outcome.TargettedCharacterRequirement.IsLotTypeForbidden);
					}
					if (outcome.TargettedCharacterRequirement.Need != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetNeed(outcome.TargettedCharacterRequirement.Need);
					}
					if (outcome.TargettedCharacterRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRandomSeedType(outcome.TargettedCharacterRequirement.RandomSeedType);
					}
					if (outcome.TargettedCharacterRequirement.ValueFrom != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetValueFrom(outcome.TargettedCharacterRequirement.ValueFrom);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetNumberOfSkillsToHaveLeveled(outcome.TargettedCharacterRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (outcome.TargettedCharacterRequirement.Emotion != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetEmotion(outcome.TargettedCharacterRequirement.Emotion);
					}
					if (outcome.TargettedCharacterRequirement.PositiveEmotion)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetPositiveEmotion(outcome.TargettedCharacterRequirement.PositiveEmotion);
					}
					if (outcome.TargettedCharacterRequirement.BrainLogicGUID != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetBrainLogicGUID(outcome.TargettedCharacterRequirement.BrainLogicGUID);
					}
					if (outcome.TargettedCharacterRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetEmotionsInControl(outcome.TargettedCharacterRequirement.EmotionsInControl);
					}
					if (outcome.TargettedCharacterRequirement.BodySlider != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetBodySlider(outcome.TargettedCharacterRequirement.BodySlider);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCard != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTogetherCard(outcome.TargettedCharacterRequirement.TogetherCard);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCardCategory != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTogetherCardCategory(outcome.TargettedCharacterRequirement.TogetherCardCategory);
					}
					if (outcome.TargettedCharacterRequirement.CheckLevelValue)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCheckLevelValue(outcome.TargettedCharacterRequirement.CheckLevelValue);
					}
					if (outcome.TargettedCharacterRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRule(outcome.TargettedCharacterRequirement.Rule);
					}
					if (outcome.TargettedCharacterRequirement.Value != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetValue(outcome.TargettedCharacterRequirement.Value);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetNumberOfItemsRule(outcome.TargettedCharacterRequirement.NumberOfItemsRule);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfItemsValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetNumberOfItemsValue(outcome.TargettedCharacterRequirement.NumberOfItemsValue);
					}
					if (outcome.TargettedCharacterRequirement.MinutesValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetMinutesValue(outcome.TargettedCharacterRequirement.MinutesValue);
					}
					if (outcome.TargettedCharacterRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTimeOfDayMinimum(outcome.TargettedCharacterRequirement.TimeOfDayMinimum);
					}
					if (outcome.TargettedCharacterRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTimeOfDayMaximum(outcome.TargettedCharacterRequirement.TimeOfDayMaximum);
					}
					if (outcome.TargettedCharacterRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetMemoryType(outcome.TargettedCharacterRequirement.MemoryType);
					}
					if (outcome.TargettedCharacterRequirement.Interval != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetInterval(outcome.TargettedCharacterRequirement.Interval);
					}
					if (outcome.TargettedCharacterRequirement.CheckInside)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCheckInside(outcome.TargettedCharacterRequirement.CheckInside);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemTag)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTargettingSpecificItemTag(outcome.TargettedCharacterRequirement.TargettingSpecificItemTag);
					}
					if (outcome.TargettedCharacterRequirement.CatalogueItem != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCatalogueItem(outcome.TargettedCharacterRequirement.CatalogueItem);
					}
					if (outcome.TargettedCharacterRequirement.CatalogueItemTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCatalogueItemTag(outcome.TargettedCharacterRequirement.CatalogueItemTag);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemSkin)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTargettingSpecificItemSkin(outcome.TargettedCharacterRequirement.TargettingSpecificItemSkin);
					}
					if (outcome.TargettedCharacterRequirement.ItemSkin != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetItemSkin(outcome.TargettedCharacterRequirement.ItemSkin);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTargettingSpecificItemSkinProperty(outcome.TargettedCharacterRequirement.TargettingSpecificItemSkinProperty);
					}
					if (outcome.TargettedCharacterRequirement.SkinPropertyTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSkinPropertyTag(outcome.TargettedCharacterRequirement.SkinPropertyTag);
					}
					if (outcome.TargettedCharacterRequirement.Price != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetPrice(outcome.TargettedCharacterRequirement.Price);
					}
					if (outcome.TargettedCharacterRequirement.Equipment != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetEquipment(outcome.TargettedCharacterRequirement.Equipment);
					}
					if (outcome.TargettedCharacterRequirement.EquipmentTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetEquipmentTag(outcome.TargettedCharacterRequirement.EquipmentTag);
					}
					if (outcome.TargettedCharacterRequirement.NewspaperArticle != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetNewspaperArticle(outcome.TargettedCharacterRequirement.NewspaperArticle);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetNumberOfIssuesSinceLastPublished(outcome.TargettedCharacterRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (outcome.TargettedCharacterRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTimePeriodSinceInMinutes(outcome.TargettedCharacterRequirement.TimePeriodSinceInMinutes);
					}
					if (outcome.TargettedCharacterRequirement.OnlyCheckActiveOccupations)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOnlyCheckActiveOccupations(outcome.TargettedCharacterRequirement.OnlyCheckActiveOccupations);
					}
					if (outcome.TargettedCharacterRequirement.KnownInformation != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetKnownInformation(outcome.TargettedCharacterRequirement.KnownInformation);
					}
					if (outcome.TargettedCharacterRequirement.Letter != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetLetter(outcome.TargettedCharacterRequirement.Letter);
					}
					if (outcome.TargettedCharacterRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSocialActivityCharacterState(outcome.TargettedCharacterRequirement.SocialActivityCharacterState);
					}
					if (outcome.TargettedCharacterRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSocialClusterCharacterStatus(outcome.TargettedCharacterRequirement.SocialClusterCharacterStatus);
					}
					if (outcome.TargettedCharacterRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSocialClusterStatus(outcome.TargettedCharacterRequirement.SocialClusterStatus);
					}
					if (outcome.TargettedCharacterRequirement.Secret != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSecret(outcome.TargettedCharacterRequirement.Secret);
					}
					if (outcome.TargettedCharacterRequirement.StatusEffect != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetStatusEffect(outcome.TargettedCharacterRequirement.StatusEffect);
					}
					if (outcome.TargettedCharacterRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetOutcomeType(outcome.TargettedCharacterRequirement.OutcomeType);
					}
					if (outcome.TargettedCharacterRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetItemTarget(outcome.TargettedCharacterRequirement.ItemTarget);
					}
					if (outcome.TargettedCharacterRequirement.Goal != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetGoal(outcome.TargettedCharacterRequirement.Goal);
					}
					if (outcome.TargettedCharacterRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCheckForAnyCharacterInHousehold(outcome.TargettedCharacterRequirement.CheckForAnyCharacterInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.Score != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetScore(outcome.TargettedCharacterRequirement.Score);
					}
					if (outcome.TargettedCharacterRequirement.MaximumScoreValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetMaximumScoreValue(outcome.TargettedCharacterRequirement.MaximumScoreValue);
					}
					if (outcome.TargettedCharacterRequirement.CharacterRequirement != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCharacterRequirement(outcome.TargettedCharacterRequirement.CharacterRequirement);
					}
					if (outcome.TargettedCharacterRequirement.ModelType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetModelType(outcome.TargettedCharacterRequirement.ModelType);
					}
					if (outcome.TargettedCharacterRequirement.LocatorTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetLocatorTag(outcome.TargettedCharacterRequirement.LocatorTag);
					}
					if (outcome.TargettedCharacterRequirement.LifeStage != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetLifeStage(outcome.TargettedCharacterRequirement.LifeStage);
					}
					if (outcome.TargettedCharacterRequirement.EmotionToIgnore != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetEmotionToIgnore(outcome.TargettedCharacterRequirement.EmotionToIgnore);
					}
					if (outcome.TargettedCharacterRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetDays(outcome.TargettedCharacterRequirement.Days);
					}
					if (outcome.TargettedCharacterRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSuccessRateBaseLevel(outcome.TargettedCharacterRequirement.SuccessRateBaseLevel);
					}
					if (outcome.TargettedCharacterRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCharacterConversationRole(outcome.TargettedCharacterRequirement.CharacterConversationRole);
					}
					if (outcome.TargettedCharacterRequirement.ConversationTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetConversationTag(outcome.TargettedCharacterRequirement.ConversationTag);
					}
					if (outcome.TargettedCharacterRequirement.CheckOnlyIdleCharacters)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCheckOnlyIdleCharacters(outcome.TargettedCharacterRequirement.CheckOnlyIdleCharacters);
					}
					if (outcome.TargettedCharacterRequirement.MustBeDifferentActions)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetMustBeDifferentActions(outcome.TargettedCharacterRequirement.MustBeDifferentActions);
					}
					if (outcome.TargettedCharacterRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetMultipleRequirementConditionType(outcome.TargettedCharacterRequirement.MultipleRequirementConditionType);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMinIsDynamic)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRandomValueMinIsDynamic(outcome.TargettedCharacterRequirement.RandomValueMinIsDynamic);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMaxIsDynamic)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRandomValueMaxIsDynamic(outcome.TargettedCharacterRequirement.RandomValueMaxIsDynamic);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMin != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRandomValueMin(outcome.TargettedCharacterRequirement.RandomValueMin);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMax != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRandomValueMax(outcome.TargettedCharacterRequirement.RandomValueMax);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueWeighted)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRandomValueWeighted(outcome.TargettedCharacterRequirement.RandomValueWeighted);
					}
					if (outcome.TargettedCharacterRequirement.RoundToInt)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetRoundToInt(outcome.TargettedCharacterRequirement.RoundToInt);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCardMustSucceed)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTogetherCardMustSucceed(outcome.TargettedCharacterRequirement.TogetherCardMustSucceed);
					}
					if (outcome.TargettedCharacterRequirement.SpecialLot != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetSpecialLot(outcome.TargettedCharacterRequirement.SpecialLot);
					}
					if (outcome.TargettedCharacterRequirement.Gender != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetGender(outcome.TargettedCharacterRequirement.Gender);
					}
					if (outcome.TargettedCharacterRequirement.CommunityBundle != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCommunityBundle(outcome.TargettedCharacterRequirement.CommunityBundle);
					}
					if (outcome.TargettedCharacterRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetStorytellerBool(outcome.TargettedCharacterRequirement.StorytellerBool);
					}
					if (outcome.TargettedCharacterRequirement.Level != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetLevel(outcome.TargettedCharacterRequirement.Level);
					}
					if (outcome.TargettedCharacterRequirement.DoNotUseForTargetting)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetDoNotUseForTargetting(outcome.TargettedCharacterRequirement.DoNotUseForTargetting);
					}
					if (outcome.TargettedCharacterRequirement.TownAutonomyRule != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTownAutonomyRule(outcome.TargettedCharacterRequirement.TownAutonomyRule);
					}
					if (outcome.TargettedCharacterRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetTownAutonomyDestinationState(outcome.TargettedCharacterRequirement.TownAutonomyDestinationState);
					}
					if (outcome.TargettedCharacterRequirement.LotItemLayer != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetLotItemLayer(outcome.TargettedCharacterRequirement.LotItemLayer);
					}
					if (outcome.TargettedCharacterRequirement.FastTravelMethod != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetFastTravelMethod(outcome.TargettedCharacterRequirement.FastTravelMethod);
					}
					if (outcome.TargettedCharacterRequirement.ItemFinderRule != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetItemFinderRule(outcome.TargettedCharacterRequirement.ItemFinderRule);
					}
					if (outcome.TargettedCharacterRequirement.ItemSlotType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetItemSlotType(outcome.TargettedCharacterRequirement.ItemSlotType);
					}
					if (outcome.TargettedCharacterRequirement.AllSlotMustBeAvailable)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetAllSlotMustBeAvailable(outcome.TargettedCharacterRequirement.AllSlotMustBeAvailable);
					}
					if (outcome.TargettedCharacterRequirement.CharacterGUID != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetCharacterGUID(outcome.TargettedCharacterRequirement.CharacterGUID);
					}
					if (outcome.TargettedCharacterRequirement.MustBeTrue)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetMustBeTrue(outcome.TargettedCharacterRequirement.MustBeTrue);
					}
					if (outcome.TargettedCharacterRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetItemSpawnerGroup(outcome.TargettedCharacterRequirement.ItemSpawnerGroup);
					}
					if (outcome.TargettedCharacterRequirement.FromCollection != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetFromCollection(outcome.TargettedCharacterRequirement.FromCollection);
					}
					if (outcome.TargettedCharacterRequirement.DistanceFromLot != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetDistanceFromLot(outcome.TargettedCharacterRequirement.DistanceFromLot);
					}
					if (outcome.TargettedCharacterRequirement.WithCurrentGroup)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetWithCurrentGroup(outcome.TargettedCharacterRequirement.WithCurrentGroup);
					}
					if (outcome.TargettedCharacterRequirement.WithAnyCharacter)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.TargettedCharacterRequirement.SetWithAnyCharacter(outcome.TargettedCharacterRequirement.WithAnyCharacter);
					}
				}
				if (outcome.IsGenericEmotion)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetIsGenericEmotion(outcome.IsGenericEmotion);
				}
				if (outcome.Emotion != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetEmotion(outcome.Emotion);
				}
				if (outcome.ExperienceToLevelUpPercentage != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetExperienceToLevelUpPercentage(outcome.ExperienceToLevelUpPercentage);
				}
				if (outcome.IsSkillRangeValues)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetIsSkillRangeValues(outcome.IsSkillRangeValues);
				}
				if (outcome.SkillLevelRule != ComparaisonOperator.LessThan)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkillLevelRule(outcome.SkillLevelRule);
				}
				if (outcome.SkillLevelValue != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkillLevelValue(outcome.SkillLevelValue);
				}
				if (outcome.StartSkillLevelValue != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetStartSkillLevelValue(outcome.StartSkillLevelValue);
				}
				if (outcome.EndSkillLevelValue != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetEndSkillLevelValue(outcome.EndSkillLevelValue);
				}
				if (outcome.EmotionType != EmotionsInControl.None)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetEmotionType(outcome.EmotionType);
				}
				if (outcome.ConsumeEmotionHasRules)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetConsumeEmotionHasRules(outcome.ConsumeEmotionHasRules);
				}
				if (outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetConsumeEmotionRule(outcome.ConsumeEmotionRule);
				}
				if (outcome.ConsumeEmotionRuleValue != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetConsumeEmotionRuleValue(outcome.ConsumeEmotionRuleValue);
				}
				if (outcome.Secret != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSecret(outcome.Secret);
				}
				if (outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAffectedOccupation(outcome.AffectedOccupation);
				}
				if (outcome.AffectedOccupationRequirements != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.AffectedOccupationRequirements_SetArraySize(outcome.AffectedOccupationRequirements.Length);
					for (int num6 = 0; num6 < outcome.AffectedOccupationRequirements.Length; num6++)
					{
						ContextRequirement contextRequirement = outcome.AffectedOccupationRequirements[num6];
						ulong gUID12 = contextRequirement.GUID;
						if (contextRequirement.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetGUID(contextRequirement.GUID);
						}
						if (contextRequirement.Type != ContextRequirementType.Undefined)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetType(contextRequirement.Type);
						}
						if (contextRequirement.IgnoringSelf)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetIgnoringSelf(contextRequirement.IgnoringSelf);
						}
						if (contextRequirement.OneSideOfPairMustBeInHousehold)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement.RecentAction != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRecentAction(contextRequirement.RecentAction);
						}
						if (contextRequirement.RelationshipLabel != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRelationshipLabel(contextRequirement.RelationshipLabel);
						}
						if (contextRequirement.RelationshipLabelUseEquivalences)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement.WithRelationshipLabel != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
						}
						if (contextRequirement.OtherCharacterMustBeInHousehold)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement.OtherCharacterMustNotBeInHousehold)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement.Skill != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSkill(contextRequirement.Skill);
						}
						if (contextRequirement.ItemSkinType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetItemSkinType(contextRequirement.ItemSkinType);
						}
						if (contextRequirement.SkinSkillRequirementProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
						}
						if (contextRequirement.InteractionSkin != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetInteractionSkin(contextRequirement.InteractionSkin);
						}
						if (contextRequirement.IgnoreKnowledgeSkills)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
						}
						if (contextRequirement.WithLevelRequirement)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
						}
						if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
						}
						if (contextRequirement.SkillLevelingRequirementValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
						}
						if (contextRequirement.Want != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetWant(contextRequirement.Want);
						}
						if (contextRequirement.Aura != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetAura(contextRequirement.Aura);
						}
						if (contextRequirement.Occupation != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOccupation(contextRequirement.Occupation);
						}
						if (contextRequirement.OccupationType != SchoolJobTypes.Job)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOccupationType(contextRequirement.OccupationType);
						}
						if (contextRequirement.OccupationUnlockable != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
						}
						if (contextRequirement.IsUnlockableFromPresentOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOccupationFrom(contextRequirement.OccupationFrom);
						}
						if (contextRequirement.MinLevel != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetMinLevel(contextRequirement.MinLevel);
						}
						if (contextRequirement.CompanyTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCompanyTag(contextRequirement.CompanyTag);
						}
						if (contextRequirement.Company != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCompany(contextRequirement.Company);
						}
						if (contextRequirement.Domain != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetDomain(contextRequirement.Domain);
						}
						if (contextRequirement.Interaction != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetInteraction(contextRequirement.Interaction);
						}
						if (contextRequirement.InteractionGroup != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetInteractionGroup(contextRequirement.InteractionGroup);
						}
						if (contextRequirement.InteractionGroupToIgnore != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
						}
						if (contextRequirement.ItemState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetItemState(contextRequirement.ItemState);
						}
						if (contextRequirement.PersonalityTrait != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetPersonalityTrait(contextRequirement.PersonalityTrait);
						}
						if (contextRequirement.OtherPersonalityTrait != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
						}
						if (contextRequirement.PersonalityTraitCategory != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
						}
						if (contextRequirement.LotType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetLotType(contextRequirement.LotType);
						}
						if (contextRequirement.IsLotTypeForbidden)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
						}
						if (contextRequirement.Need != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetNeed(contextRequirement.Need);
						}
						if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRandomSeedType(contextRequirement.RandomSeedType);
						}
						if (contextRequirement.ValueFrom != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetValueFrom(contextRequirement.ValueFrom);
						}
						if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement.Emotion != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetEmotion(contextRequirement.Emotion);
						}
						if (contextRequirement.PositiveEmotion)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetPositiveEmotion(contextRequirement.PositiveEmotion);
						}
						if (contextRequirement.BrainLogicGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
						}
						if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetEmotionsInControl(contextRequirement.EmotionsInControl);
						}
						if (contextRequirement.BodySlider != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetBodySlider(contextRequirement.BodySlider);
						}
						if (contextRequirement.TogetherCard != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTogetherCard(contextRequirement.TogetherCard);
						}
						if (contextRequirement.TogetherCardCategory != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
						}
						if (contextRequirement.CheckLevelValue)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCheckLevelValue(contextRequirement.CheckLevelValue);
						}
						if (contextRequirement.Rule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRule(contextRequirement.Rule);
						}
						if (contextRequirement.Value != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetValue(contextRequirement.Value);
						}
						if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
						}
						if (contextRequirement.NumberOfItemsValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
						}
						if (contextRequirement.MinutesValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetMinutesValue(contextRequirement.MinutesValue);
						}
						if (contextRequirement.TimeOfDayMinimum != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
						}
						if (contextRequirement.TimeOfDayMaximum != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
						}
						if (contextRequirement.MemoryType != MemoryLogType.Action)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetMemoryType(contextRequirement.MemoryType);
						}
						if (contextRequirement.Interval != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetInterval(contextRequirement.Interval);
						}
						if (contextRequirement.CheckInside)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCheckInside(contextRequirement.CheckInside);
						}
						if (contextRequirement.TargettingSpecificItemTag)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
						}
						if (contextRequirement.CatalogueItem != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCatalogueItem(contextRequirement.CatalogueItem);
						}
						if (contextRequirement.CatalogueItemTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
						}
						if (contextRequirement.TargettingSpecificItemSkin)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
						}
						if (contextRequirement.ItemSkin != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetItemSkin(contextRequirement.ItemSkin);
						}
						if (contextRequirement.TargettingSpecificItemSkinProperty)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement.SkinPropertyTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
						}
						if (contextRequirement.Price != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetPrice(contextRequirement.Price);
						}
						if (contextRequirement.Equipment != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetEquipment(contextRequirement.Equipment);
						}
						if (contextRequirement.EquipmentTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetEquipmentTag(contextRequirement.EquipmentTag);
						}
						if (contextRequirement.NewspaperArticle != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetNewspaperArticle(contextRequirement.NewspaperArticle);
						}
						if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement.TimePeriodSinceInMinutes != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
						}
						if (contextRequirement.OnlyCheckActiveOccupations)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
						}
						if (contextRequirement.KnownInformation != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetKnownInformation(contextRequirement.KnownInformation);
						}
						if (contextRequirement.Letter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetLetter(contextRequirement.Letter);
						}
						if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
						}
						if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
						}
						if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
						}
						if (contextRequirement.Secret != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSecret(contextRequirement.Secret);
						}
						if (contextRequirement.StatusEffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetStatusEffect(contextRequirement.StatusEffect);
						}
						if (contextRequirement.OutcomeType != OutcomeType.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetOutcomeType(contextRequirement.OutcomeType);
						}
						if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetItemTarget(contextRequirement.ItemTarget);
						}
						if (contextRequirement.Goal != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetGoal(contextRequirement.Goal);
						}
						if (contextRequirement.CheckForAnyCharacterInHousehold)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement.Score != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetScore(contextRequirement.Score);
						}
						if (contextRequirement.MaximumScoreValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
						}
						if (contextRequirement.CharacterRequirement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCharacterRequirement(contextRequirement.CharacterRequirement);
						}
						if (contextRequirement.ModelType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetModelType(contextRequirement.ModelType);
						}
						if (contextRequirement.LocatorTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetLocatorTag(contextRequirement.LocatorTag);
						}
						if (contextRequirement.LifeStage != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetLifeStage(contextRequirement.LifeStage);
						}
						if (contextRequirement.EmotionToIgnore != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
						}
						if (contextRequirement.Days != ScheduleDaysOfWeek.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetDays(contextRequirement.Days);
						}
						if (contextRequirement.SuccessRateBaseLevel != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
						}
						if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
						}
						if (contextRequirement.ConversationTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetConversationTag(contextRequirement.ConversationTag);
						}
						if (contextRequirement.CheckOnlyIdleCharacters)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
						}
						if (contextRequirement.MustBeDifferentActions)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
						}
						if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
						}
						if (contextRequirement.RandomValueMinIsDynamic)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
						}
						if (contextRequirement.RandomValueMaxIsDynamic)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
						}
						if (contextRequirement.RandomValueMin != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRandomValueMin(contextRequirement.RandomValueMin);
						}
						if (contextRequirement.RandomValueMax != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRandomValueMax(contextRequirement.RandomValueMax);
						}
						if (contextRequirement.RandomValueWeighted)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
						}
						if (contextRequirement.RoundToInt)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetRoundToInt(contextRequirement.RoundToInt);
						}
						if (contextRequirement.TogetherCardMustSucceed)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
						}
						if (contextRequirement.SpecialLot != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetSpecialLot(contextRequirement.SpecialLot);
						}
						if (contextRequirement.Gender != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetGender(contextRequirement.Gender);
						}
						if (contextRequirement.CommunityBundle != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCommunityBundle(contextRequirement.CommunityBundle);
						}
						if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetStorytellerBool(contextRequirement.StorytellerBool);
						}
						if (contextRequirement.Level != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetLevel(contextRequirement.Level);
						}
						if (contextRequirement.DoNotUseForTargetting)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
						}
						if (contextRequirement.TownAutonomyRule != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
						}
						if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
						}
						if (contextRequirement.LotItemLayer != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetLotItemLayer(contextRequirement.LotItemLayer);
						}
						if (contextRequirement.FastTravelMethod != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetFastTravelMethod(contextRequirement.FastTravelMethod);
						}
						if (contextRequirement.ItemFinderRule != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetItemFinderRule(contextRequirement.ItemFinderRule);
						}
						if (contextRequirement.ItemSlotType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetItemSlotType(contextRequirement.ItemSlotType);
						}
						if (contextRequirement.AllSlotMustBeAvailable)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
						}
						if (contextRequirement.CharacterGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetCharacterGUID(contextRequirement.CharacterGUID);
						}
						if (contextRequirement.MustBeTrue)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetMustBeTrue(contextRequirement.MustBeTrue);
						}
						if (contextRequirement.ItemSpawnerGroup != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
						}
						if (contextRequirement.FromCollection != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetFromCollection(contextRequirement.FromCollection);
						}
						if (contextRequirement.DistanceFromLot != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetDistanceFromLot(contextRequirement.DistanceFromLot);
						}
						if (contextRequirement.WithCurrentGroup)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
						}
						if (contextRequirement.WithAnyCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.AffectedOccupationRequirements_GetArrayElement(num6, gUID12)
								.SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
						}
					}
				}
				if (outcome.OccupationOffers != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.OccupationOffers_SetArraySize(outcome.OccupationOffers.Length);
					for (int num7 = 0; num7 < outcome.OccupationOffers.Length; num7++)
					{
						UlongAndGuid ulongAndGuid3 = outcome.OccupationOffers[num7];
						ulong gUID13 = ulongAndGuid3.GUID;
						if (ulongAndGuid3.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OccupationOffers_GetArrayElement(num7, gUID13)
								.SetGUID(ulongAndGuid3.GUID);
						}
						if (ulongAndGuid3.Value != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OccupationOffers_GetArrayElement(num7, gUID13)
								.SetValue(ulongAndGuid3.Value);
						}
					}
				}
				if (outcome.Company != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCompany(outcome.Company);
				}
				if (outcome.Unlockable != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetUnlockable(outcome.Unlockable);
				}
				if (outcome.NumberOfVacationDays != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNumberOfVacationDays(outcome.NumberOfVacationDays);
				}
				if (outcome.StayInCurrentInteraction)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetStayInCurrentInteraction(outcome.StayInCurrentInteraction);
				}
				if (outcome.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetItemTarget(outcome.ItemTarget);
				}
				if (outcome.GiveMoney)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetGiveMoney(outcome.GiveMoney);
				}
				if (outcome.BodyLocatorGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetBodyLocatorGUID(outcome.BodyLocatorGUID);
				}
				if (outcome.MakeTakenItemCreatedItem)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetMakeTakenItemCreatedItem(outcome.MakeTakenItemCreatedItem);
				}
				if (outcome.InjectSkinFromItemIntoInteraction)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetInjectSkinFromItemIntoInteraction(outcome.InjectSkinFromItemIntoInteraction);
				}
				if (outcome.MakeItemPlacedOnClickedItem)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetMakeItemPlacedOnClickedItem(outcome.MakeItemPlacedOnClickedItem);
				}
				if (outcome.InjectSkinnedSkin)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetInjectSkinnedSkin(outcome.InjectSkinnedSkin);
				}
				if (outcome.SkinPropertyTagToGrabSkinFrom != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkinPropertyTagToGrabSkinFrom(outcome.SkinPropertyTagToGrabSkinFrom);
				}
				if (outcome.Duration != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetDuration(outcome.Duration);
				}
				if (outcome.PullCovers)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetPullCovers(outcome.PullCovers);
				}
				if (outcome.RemoveFromDeformation)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetRemoveFromDeformation(outcome.RemoveFromDeformation);
				}
				if (outcome.ItemDirtinessLogic != ActionTiming.Start)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetItemDirtinessLogic(outcome.ItemDirtinessLogic);
				}
				if (outcome.SkinToInject != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkinToInject(outcome.SkinToInject);
				}
				if (outcome.ItemSkinType != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetItemSkinType(outcome.ItemSkinType);
				}
				if (outcome.SkinSkillRequirementProperty != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkinSkillRequirementProperty(outcome.SkinSkillRequirementProperty);
				}
				if (outcome.AudioContainerSkinTag != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAudioContainerSkinTag(outcome.AudioContainerSkinTag);
				}
				if (outcome.Equipment != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetEquipment(outcome.Equipment);
				}
				if (outcome.NeedToAffect != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNeedToAffect(outcome.NeedToAffect);
				}
				if (outcome.NeedsToAffect != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.NeedsToAffect_SetArraySize(outcome.NeedsToAffect.Length);
					for (int num8 = 0; num8 < outcome.NeedsToAffect.Length; num8++)
					{
						UlongAndGuid ulongAndGuid4 = outcome.NeedsToAffect[num8];
						ulong gUID14 = ulongAndGuid4.GUID;
						if (ulongAndGuid4.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.NeedsToAffect_GetArrayElement(num8, gUID14)
								.SetGUID(ulongAndGuid4.GUID);
						}
						if (ulongAndGuid4.Value != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.NeedsToAffect_GetArrayElement(num8, gUID14)
								.SetValue(ulongAndGuid4.Value);
						}
					}
				}
				if (outcome.StatusEffectGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetStatusEffectGUID(outcome.StatusEffectGUID);
				}
				if (outcome.StatusEffectHasOverrideDuration)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetStatusEffectHasOverrideDuration(outcome.StatusEffectHasOverrideDuration);
				}
				if (outcome.StatusEffectOverrideDuration != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetStatusEffectOverrideDuration(outcome.StatusEffectOverrideDuration);
				}
				if (outcome.ShowStatusEffectAdded)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetShowStatusEffectAdded(outcome.ShowStatusEffectAdded);
				}
				if (outcome.PersonalityExperienceGained != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetPersonalityExperienceGained(outcome.PersonalityExperienceGained);
				}
				if (outcome.BasedOnVariable)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetBasedOnVariable(outcome.BasedOnVariable);
				}
				if (outcome.VariableRequirement != null)
				{
					if (outcome.VariableRequirement.GUID != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetGUID(outcome.VariableRequirement.GUID);
					}
					if (outcome.VariableRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetType(outcome.VariableRequirement.Type);
					}
					if (outcome.VariableRequirement.IgnoringSelf)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetIgnoringSelf(outcome.VariableRequirement.IgnoringSelf);
					}
					if (outcome.VariableRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOneSideOfPairMustBeInHousehold(outcome.VariableRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (outcome.VariableRequirement.RecentAction != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRecentAction(outcome.VariableRequirement.RecentAction);
					}
					if (outcome.VariableRequirement.RelationshipLabel != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRelationshipLabel(outcome.VariableRequirement.RelationshipLabel);
					}
					if (outcome.VariableRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRelationshipLabelUseEquivalences(outcome.VariableRequirement.RelationshipLabelUseEquivalences);
					}
					if (outcome.VariableRequirement.WithRelationshipLabel != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetWithRelationshipLabel(outcome.VariableRequirement.WithRelationshipLabel);
					}
					if (outcome.VariableRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOtherCharacterMustBeInHousehold(outcome.VariableRequirement.OtherCharacterMustBeInHousehold);
					}
					if (outcome.VariableRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOtherCharacterMustNotBeInHousehold(outcome.VariableRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (outcome.VariableRequirement.Skill != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSkill(outcome.VariableRequirement.Skill);
					}
					if (outcome.VariableRequirement.ItemSkinType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetItemSkinType(outcome.VariableRequirement.ItemSkinType);
					}
					if (outcome.VariableRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSkinSkillRequirementProperty(outcome.VariableRequirement.SkinSkillRequirementProperty);
					}
					if (outcome.VariableRequirement.InteractionSkin != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetInteractionSkin(outcome.VariableRequirement.InteractionSkin);
					}
					if (outcome.VariableRequirement.IgnoreKnowledgeSkills)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetIgnoreKnowledgeSkills(outcome.VariableRequirement.IgnoreKnowledgeSkills);
					}
					if (outcome.VariableRequirement.WithLevelRequirement)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetWithLevelRequirement(outcome.VariableRequirement.WithLevelRequirement);
					}
					if (outcome.VariableRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSkillLevelingRequirementRule(outcome.VariableRequirement.SkillLevelingRequirementRule);
					}
					if (outcome.VariableRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSkillLevelingRequirementValue(outcome.VariableRequirement.SkillLevelingRequirementValue);
					}
					if (outcome.VariableRequirement.Want != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetWant(outcome.VariableRequirement.Want);
					}
					if (outcome.VariableRequirement.Aura != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetAura(outcome.VariableRequirement.Aura);
					}
					if (outcome.VariableRequirement.Occupation != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOccupation(outcome.VariableRequirement.Occupation);
					}
					if (outcome.VariableRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOccupationType(outcome.VariableRequirement.OccupationType);
					}
					if (outcome.VariableRequirement.OccupationUnlockable != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOccupationUnlockable(outcome.VariableRequirement.OccupationUnlockable);
					}
					if (outcome.VariableRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetIsUnlockableFromPresentOccupation(outcome.VariableRequirement.IsUnlockableFromPresentOccupation);
					}
					if (outcome.VariableRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOccupationFrom(outcome.VariableRequirement.OccupationFrom);
					}
					if (outcome.VariableRequirement.MinLevel != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetMinLevel(outcome.VariableRequirement.MinLevel);
					}
					if (outcome.VariableRequirement.CompanyTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCompanyTag(outcome.VariableRequirement.CompanyTag);
					}
					if (outcome.VariableRequirement.Company != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCompany(outcome.VariableRequirement.Company);
					}
					if (outcome.VariableRequirement.Domain != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetDomain(outcome.VariableRequirement.Domain);
					}
					if (outcome.VariableRequirement.Interaction != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetInteraction(outcome.VariableRequirement.Interaction);
					}
					if (outcome.VariableRequirement.InteractionGroup != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetInteractionGroup(outcome.VariableRequirement.InteractionGroup);
					}
					if (outcome.VariableRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetInteractionGroupToIgnore(outcome.VariableRequirement.InteractionGroupToIgnore);
					}
					if (outcome.VariableRequirement.ItemState != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetItemState(outcome.VariableRequirement.ItemState);
					}
					if (outcome.VariableRequirement.PersonalityTrait != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetPersonalityTrait(outcome.VariableRequirement.PersonalityTrait);
					}
					if (outcome.VariableRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOtherPersonalityTrait(outcome.VariableRequirement.OtherPersonalityTrait);
					}
					if (outcome.VariableRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetPersonalityTraitCategory(outcome.VariableRequirement.PersonalityTraitCategory);
					}
					if (outcome.VariableRequirement.LotType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetLotType(outcome.VariableRequirement.LotType);
					}
					if (outcome.VariableRequirement.IsLotTypeForbidden)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetIsLotTypeForbidden(outcome.VariableRequirement.IsLotTypeForbidden);
					}
					if (outcome.VariableRequirement.Need != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetNeed(outcome.VariableRequirement.Need);
					}
					if (outcome.VariableRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRandomSeedType(outcome.VariableRequirement.RandomSeedType);
					}
					if (outcome.VariableRequirement.ValueFrom != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetValueFrom(outcome.VariableRequirement.ValueFrom);
					}
					if (outcome.VariableRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetNumberOfSkillsToHaveLeveled(outcome.VariableRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (outcome.VariableRequirement.Emotion != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetEmotion(outcome.VariableRequirement.Emotion);
					}
					if (outcome.VariableRequirement.PositiveEmotion)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetPositiveEmotion(outcome.VariableRequirement.PositiveEmotion);
					}
					if (outcome.VariableRequirement.BrainLogicGUID != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetBrainLogicGUID(outcome.VariableRequirement.BrainLogicGUID);
					}
					if (outcome.VariableRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetEmotionsInControl(outcome.VariableRequirement.EmotionsInControl);
					}
					if (outcome.VariableRequirement.BodySlider != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetBodySlider(outcome.VariableRequirement.BodySlider);
					}
					if (outcome.VariableRequirement.TogetherCard != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTogetherCard(outcome.VariableRequirement.TogetherCard);
					}
					if (outcome.VariableRequirement.TogetherCardCategory != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTogetherCardCategory(outcome.VariableRequirement.TogetherCardCategory);
					}
					if (outcome.VariableRequirement.CheckLevelValue)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCheckLevelValue(outcome.VariableRequirement.CheckLevelValue);
					}
					if (outcome.VariableRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRule(outcome.VariableRequirement.Rule);
					}
					if (outcome.VariableRequirement.Value != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetValue(outcome.VariableRequirement.Value);
					}
					if (outcome.VariableRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetNumberOfItemsRule(outcome.VariableRequirement.NumberOfItemsRule);
					}
					if (outcome.VariableRequirement.NumberOfItemsValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetNumberOfItemsValue(outcome.VariableRequirement.NumberOfItemsValue);
					}
					if (outcome.VariableRequirement.MinutesValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetMinutesValue(outcome.VariableRequirement.MinutesValue);
					}
					if (outcome.VariableRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTimeOfDayMinimum(outcome.VariableRequirement.TimeOfDayMinimum);
					}
					if (outcome.VariableRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTimeOfDayMaximum(outcome.VariableRequirement.TimeOfDayMaximum);
					}
					if (outcome.VariableRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetMemoryType(outcome.VariableRequirement.MemoryType);
					}
					if (outcome.VariableRequirement.Interval != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetInterval(outcome.VariableRequirement.Interval);
					}
					if (outcome.VariableRequirement.CheckInside)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCheckInside(outcome.VariableRequirement.CheckInside);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemTag)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTargettingSpecificItemTag(outcome.VariableRequirement.TargettingSpecificItemTag);
					}
					if (outcome.VariableRequirement.CatalogueItem != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCatalogueItem(outcome.VariableRequirement.CatalogueItem);
					}
					if (outcome.VariableRequirement.CatalogueItemTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCatalogueItemTag(outcome.VariableRequirement.CatalogueItemTag);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemSkin)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTargettingSpecificItemSkin(outcome.VariableRequirement.TargettingSpecificItemSkin);
					}
					if (outcome.VariableRequirement.ItemSkin != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetItemSkin(outcome.VariableRequirement.ItemSkin);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTargettingSpecificItemSkinProperty(outcome.VariableRequirement.TargettingSpecificItemSkinProperty);
					}
					if (outcome.VariableRequirement.SkinPropertyTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSkinPropertyTag(outcome.VariableRequirement.SkinPropertyTag);
					}
					if (outcome.VariableRequirement.Price != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetPrice(outcome.VariableRequirement.Price);
					}
					if (outcome.VariableRequirement.Equipment != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetEquipment(outcome.VariableRequirement.Equipment);
					}
					if (outcome.VariableRequirement.EquipmentTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetEquipmentTag(outcome.VariableRequirement.EquipmentTag);
					}
					if (outcome.VariableRequirement.NewspaperArticle != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetNewspaperArticle(outcome.VariableRequirement.NewspaperArticle);
					}
					if (outcome.VariableRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetNumberOfIssuesSinceLastPublished(outcome.VariableRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (outcome.VariableRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTimePeriodSinceInMinutes(outcome.VariableRequirement.TimePeriodSinceInMinutes);
					}
					if (outcome.VariableRequirement.OnlyCheckActiveOccupations)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOnlyCheckActiveOccupations(outcome.VariableRequirement.OnlyCheckActiveOccupations);
					}
					if (outcome.VariableRequirement.KnownInformation != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetKnownInformation(outcome.VariableRequirement.KnownInformation);
					}
					if (outcome.VariableRequirement.Letter != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetLetter(outcome.VariableRequirement.Letter);
					}
					if (outcome.VariableRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSocialActivityCharacterState(outcome.VariableRequirement.SocialActivityCharacterState);
					}
					if (outcome.VariableRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSocialClusterCharacterStatus(outcome.VariableRequirement.SocialClusterCharacterStatus);
					}
					if (outcome.VariableRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSocialClusterStatus(outcome.VariableRequirement.SocialClusterStatus);
					}
					if (outcome.VariableRequirement.Secret != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSecret(outcome.VariableRequirement.Secret);
					}
					if (outcome.VariableRequirement.StatusEffect != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetStatusEffect(outcome.VariableRequirement.StatusEffect);
					}
					if (outcome.VariableRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetOutcomeType(outcome.VariableRequirement.OutcomeType);
					}
					if (outcome.VariableRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetItemTarget(outcome.VariableRequirement.ItemTarget);
					}
					if (outcome.VariableRequirement.Goal != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetGoal(outcome.VariableRequirement.Goal);
					}
					if (outcome.VariableRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCheckForAnyCharacterInHousehold(outcome.VariableRequirement.CheckForAnyCharacterInHousehold);
					}
					if (outcome.VariableRequirement.Score != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetScore(outcome.VariableRequirement.Score);
					}
					if (outcome.VariableRequirement.MaximumScoreValue != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetMaximumScoreValue(outcome.VariableRequirement.MaximumScoreValue);
					}
					if (outcome.VariableRequirement.CharacterRequirement != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCharacterRequirement(outcome.VariableRequirement.CharacterRequirement);
					}
					if (outcome.VariableRequirement.ModelType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetModelType(outcome.VariableRequirement.ModelType);
					}
					if (outcome.VariableRequirement.LocatorTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetLocatorTag(outcome.VariableRequirement.LocatorTag);
					}
					if (outcome.VariableRequirement.LifeStage != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetLifeStage(outcome.VariableRequirement.LifeStage);
					}
					if (outcome.VariableRequirement.EmotionToIgnore != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetEmotionToIgnore(outcome.VariableRequirement.EmotionToIgnore);
					}
					if (outcome.VariableRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetDays(outcome.VariableRequirement.Days);
					}
					if (outcome.VariableRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSuccessRateBaseLevel(outcome.VariableRequirement.SuccessRateBaseLevel);
					}
					if (outcome.VariableRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCharacterConversationRole(outcome.VariableRequirement.CharacterConversationRole);
					}
					if (outcome.VariableRequirement.ConversationTag != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetConversationTag(outcome.VariableRequirement.ConversationTag);
					}
					if (outcome.VariableRequirement.CheckOnlyIdleCharacters)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCheckOnlyIdleCharacters(outcome.VariableRequirement.CheckOnlyIdleCharacters);
					}
					if (outcome.VariableRequirement.MustBeDifferentActions)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetMustBeDifferentActions(outcome.VariableRequirement.MustBeDifferentActions);
					}
					if (outcome.VariableRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetMultipleRequirementConditionType(outcome.VariableRequirement.MultipleRequirementConditionType);
					}
					if (outcome.VariableRequirement.RandomValueMinIsDynamic)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRandomValueMinIsDynamic(outcome.VariableRequirement.RandomValueMinIsDynamic);
					}
					if (outcome.VariableRequirement.RandomValueMaxIsDynamic)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRandomValueMaxIsDynamic(outcome.VariableRequirement.RandomValueMaxIsDynamic);
					}
					if (outcome.VariableRequirement.RandomValueMin != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRandomValueMin(outcome.VariableRequirement.RandomValueMin);
					}
					if (outcome.VariableRequirement.RandomValueMax != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRandomValueMax(outcome.VariableRequirement.RandomValueMax);
					}
					if (outcome.VariableRequirement.RandomValueWeighted)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRandomValueWeighted(outcome.VariableRequirement.RandomValueWeighted);
					}
					if (outcome.VariableRequirement.RoundToInt)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetRoundToInt(outcome.VariableRequirement.RoundToInt);
					}
					if (outcome.VariableRequirement.TogetherCardMustSucceed)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTogetherCardMustSucceed(outcome.VariableRequirement.TogetherCardMustSucceed);
					}
					if (outcome.VariableRequirement.SpecialLot != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetSpecialLot(outcome.VariableRequirement.SpecialLot);
					}
					if (outcome.VariableRequirement.Gender != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetGender(outcome.VariableRequirement.Gender);
					}
					if (outcome.VariableRequirement.CommunityBundle != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCommunityBundle(outcome.VariableRequirement.CommunityBundle);
					}
					if (outcome.VariableRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetStorytellerBool(outcome.VariableRequirement.StorytellerBool);
					}
					if (outcome.VariableRequirement.Level != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetLevel(outcome.VariableRequirement.Level);
					}
					if (outcome.VariableRequirement.DoNotUseForTargetting)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetDoNotUseForTargetting(outcome.VariableRequirement.DoNotUseForTargetting);
					}
					if (outcome.VariableRequirement.TownAutonomyRule != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTownAutonomyRule(outcome.VariableRequirement.TownAutonomyRule);
					}
					if (outcome.VariableRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetTownAutonomyDestinationState(outcome.VariableRequirement.TownAutonomyDestinationState);
					}
					if (outcome.VariableRequirement.LotItemLayer != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetLotItemLayer(outcome.VariableRequirement.LotItemLayer);
					}
					if (outcome.VariableRequirement.FastTravelMethod != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetFastTravelMethod(outcome.VariableRequirement.FastTravelMethod);
					}
					if (outcome.VariableRequirement.ItemFinderRule != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetItemFinderRule(outcome.VariableRequirement.ItemFinderRule);
					}
					if (outcome.VariableRequirement.ItemSlotType != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetItemSlotType(outcome.VariableRequirement.ItemSlotType);
					}
					if (outcome.VariableRequirement.AllSlotMustBeAvailable)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetAllSlotMustBeAvailable(outcome.VariableRequirement.AllSlotMustBeAvailable);
					}
					if (outcome.VariableRequirement.CharacterGUID != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetCharacterGUID(outcome.VariableRequirement.CharacterGUID);
					}
					if (outcome.VariableRequirement.MustBeTrue)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetMustBeTrue(outcome.VariableRequirement.MustBeTrue);
					}
					if (outcome.VariableRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetItemSpawnerGroup(outcome.VariableRequirement.ItemSpawnerGroup);
					}
					if (outcome.VariableRequirement.FromCollection != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetFromCollection(outcome.VariableRequirement.FromCollection);
					}
					if (outcome.VariableRequirement.DistanceFromLot != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetDistanceFromLot(outcome.VariableRequirement.DistanceFromLot);
					}
					if (outcome.VariableRequirement.WithCurrentGroup)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetWithCurrentGroup(outcome.VariableRequirement.WithCurrentGroup);
					}
					if (outcome.VariableRequirement.WithAnyCharacter)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
							.VariableRequirement.SetWithAnyCharacter(outcome.VariableRequirement.WithAnyCharacter);
					}
				}
				if (outcome.Multiplier != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetMultiplier(outcome.Multiplier);
				}
				if (outcome.NeedDecayValue != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNeedDecayValue(outcome.NeedDecayValue);
				}
				if (outcome.NeedReliefValue != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNeedReliefValue(outcome.NeedReliefValue);
				}
				if (outcome.NeedValue != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNeedValue(outcome.NeedValue);
				}
				if (outcome.SkillPercentageValueToLevelUp != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSkillPercentageValueToLevelUp(outcome.SkillPercentageValueToLevelUp);
				}
				if (outcome.FloatingTextProfile != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetFloatingTextProfile(outcome.FloatingTextProfile);
				}
				if (outcome.FloatingTextTranslationKey != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetFloatingTextTranslationKey(outcome.FloatingTextTranslationKey);
				}
				if (outcome.NumberOfPoints != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNumberOfPoints(outcome.NumberOfPoints);
				}
				if (outcome.Domain != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetDomain(outcome.Domain);
				}
				if (outcome.Increment != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetIncrement(outcome.Increment);
				}
				if (outcome.UnlockableValue != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetUnlockableValue(outcome.UnlockableValue);
				}
				if (outcome.OutcomesToPerformOnTargetCharacter != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.OutcomesToPerformOnTargetCharacter_SetArraySize(outcome.OutcomesToPerformOnTargetCharacter.Length);
					for (int num9 = 0; num9 < outcome.OutcomesToPerformOnTargetCharacter.Length; num9++)
					{
						Outcome outcome4 = outcome.OutcomesToPerformOnTargetCharacter[num9];
						ulong gUID15 = outcome4.GUID;
						if (outcome4.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetGUID(outcome4.GUID);
						}
						if (outcome4.Type != OutcomeType.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetType(outcome4.Type);
						}
						if (outcome4.Timing != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetTiming(outcome4.Timing);
						}
						if (outcome4.Skill != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkill(outcome4.Skill);
						}
						if (outcome4.SkillLevelToSet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkillLevelToSet(outcome4.SkillLevelToSet);
						}
						if (outcome4.SkillExperienceGained != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkillExperienceGained(outcome4.SkillExperienceGained);
						}
						if (outcome4.AmongSkillsAlreadyPractised)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAmongSkillsAlreadyPractised(outcome4.AmongSkillsAlreadyPractised);
						}
						if (outcome4.AmongSkillsUsefulForOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAmongSkillsUsefulForOccupation(outcome4.AmongSkillsUsefulForOccupation);
						}
						if (outcome4.AmongSkillsWorkedOnToday)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAmongSkillsWorkedOnToday(outcome4.AmongSkillsWorkedOnToday);
						}
						if (outcome4.PreventSkillLevelUp)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetPreventSkillLevelUp(outcome4.PreventSkillLevelUp);
						}
						if (outcome4.MessageToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetMessageToCall(outcome4.MessageToCall);
						}
						if (outcome4.CheatToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCheatToCall(outcome4.CheatToCall);
						}
						if (outcome4.LabelToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetLabelToAffect(outcome4.LabelToAffect);
						}
						if (outcome4.LabelToImprove != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetLabelToImprove(outcome4.LabelToImprove);
						}
						if (outcome4.InformationToGet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetInformationToGet(outcome4.InformationToGet);
						}
						if (outcome4.Occupation != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetOccupation(outcome4.Occupation);
						}
						if (outcome4.TargetsSpecificCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetTargetsSpecificCharacter(outcome4.TargetsSpecificCharacter);
						}
						if (outcome4.CharacterIndex != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCharacterIndex(outcome4.CharacterIndex);
						}
						if (outcome4.BillableElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetBillableElement(outcome4.BillableElement);
						}
						if (outcome4.UsageAmount != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetUsageAmount(outcome4.UsageAmount);
						}
						if (outcome4.MoneyAmount != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetMoneyAmount(outcome4.MoneyAmount);
						}
						if (outcome4.SkinMoneyProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkinMoneyProperty(outcome4.SkinMoneyProperty);
						}
						if (outcome4.StanceChangeValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetStanceChangeValue(outcome4.StanceChangeValue);
						}
						if (outcome4.UsesStaticSuccessRate)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetUsesStaticSuccessRate(outcome4.UsesStaticSuccessRate);
						}
						if (outcome4.IgnoreGlobalModifiers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetIgnoreGlobalModifiers(outcome4.IgnoreGlobalModifiers);
						}
						if (outcome4.SuccessRateBaseLevel != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSuccessRateBaseLevel(outcome4.SuccessRateBaseLevel);
						}
						if (outcome4.SuccessRate != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSuccessRate(outcome4.SuccessRate);
						}
						if (outcome4.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetRandomSeedType(outcome4.RandomSeedType);
						}
						if (outcome4.InteractionSkinGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetInteractionSkinGUID(outcome4.InteractionSkinGUID);
						}
						if (outcome4.Notification != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNotification(outcome4.Notification);
						}
						if (outcome4.IgnoreNonHouseholdCharacters)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetIgnoreNonHouseholdCharacters(outcome4.IgnoreNonHouseholdCharacters);
						}
						if (outcome4.NotificationNoMoreSkins != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNotificationNoMoreSkins(outcome4.NotificationNoMoreSkins);
						}
						if (outcome4.NotificationAlreadyKnown != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNotificationAlreadyKnown(outcome4.NotificationAlreadyKnown);
						}
						if (outcome4.PrefabGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetPrefabGUID(outcome4.PrefabGUID);
						}
						if (outcome4.CatalogueItemGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCatalogueItemGUID(outcome4.CatalogueItemGUID);
						}
						if (outcome4.DoNotAttemptToAddDataItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetDoNotAttemptToAddDataItem(outcome4.DoNotAttemptToAddDataItem);
						}
						if (outcome4.ShowNotification)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetShowNotification(outcome4.ShowNotification);
						}
						if (outcome4.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCatalogueItemSkinnedByTag(outcome4.CatalogueItemSkinnedByTag);
						}
						if (outcome4.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome4.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome4.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCatalogueItemSkinnedByTagStepState(outcome4.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome4.CatalogueItemFurtherSkinned)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCatalogueItemFurtherSkinned(outcome4.CatalogueItemFurtherSkinned);
						}
						if (outcome4.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome4.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome4.CatalogueItemTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCatalogueItemTag(outcome4.CatalogueItemTag);
						}
						if (outcome4.CopyItemStates)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCopyItemStates(outcome4.CopyItemStates);
						}
						if (outcome4.WholeNumberOnly)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetWholeNumberOnly(outcome4.WholeNumberOnly);
						}
						if (outcome4.CollectibleElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCollectibleElement(outcome4.CollectibleElement);
						}
						if (outcome4.ItemLocatorTagGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetItemLocatorTagGUID(outcome4.ItemLocatorTagGUID);
						}
						if (outcome4.Want != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetWant(outcome4.Want);
						}
						if (outcome4.WantIgnoresLimit)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetWantIgnoresLimit(outcome4.WantIgnoresLimit);
						}
						if (outcome4.IsGenericEmotion)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetIsGenericEmotion(outcome4.IsGenericEmotion);
						}
						if (outcome4.Emotion != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetEmotion(outcome4.Emotion);
						}
						if (outcome4.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetExperienceToLevelUpPercentage(outcome4.ExperienceToLevelUpPercentage);
						}
						if (outcome4.IsSkillRangeValues)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetIsSkillRangeValues(outcome4.IsSkillRangeValues);
						}
						if (outcome4.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkillLevelRule(outcome4.SkillLevelRule);
						}
						if (outcome4.SkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkillLevelValue(outcome4.SkillLevelValue);
						}
						if (outcome4.StartSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetStartSkillLevelValue(outcome4.StartSkillLevelValue);
						}
						if (outcome4.EndSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetEndSkillLevelValue(outcome4.EndSkillLevelValue);
						}
						if (outcome4.EmotionType != EmotionsInControl.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetEmotionType(outcome4.EmotionType);
						}
						if (outcome4.ConsumeEmotionHasRules)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetConsumeEmotionHasRules(outcome4.ConsumeEmotionHasRules);
						}
						if (outcome4.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetConsumeEmotionRule(outcome4.ConsumeEmotionRule);
						}
						if (outcome4.ConsumeEmotionRuleValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetConsumeEmotionRuleValue(outcome4.ConsumeEmotionRuleValue);
						}
						if (outcome4.Secret != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSecret(outcome4.Secret);
						}
						if (outcome4.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAffectedOccupation(outcome4.AffectedOccupation);
						}
						if (outcome4.Company != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCompany(outcome4.Company);
						}
						if (outcome4.Unlockable != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetUnlockable(outcome4.Unlockable);
						}
						if (outcome4.NumberOfVacationDays != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNumberOfVacationDays(outcome4.NumberOfVacationDays);
						}
						if (outcome4.StayInCurrentInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetStayInCurrentInteraction(outcome4.StayInCurrentInteraction);
						}
						if (outcome4.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetItemTarget(outcome4.ItemTarget);
						}
						if (outcome4.GiveMoney)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetGiveMoney(outcome4.GiveMoney);
						}
						if (outcome4.BodyLocatorGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetBodyLocatorGUID(outcome4.BodyLocatorGUID);
						}
						if (outcome4.MakeTakenItemCreatedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetMakeTakenItemCreatedItem(outcome4.MakeTakenItemCreatedItem);
						}
						if (outcome4.InjectSkinFromItemIntoInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetInjectSkinFromItemIntoInteraction(outcome4.InjectSkinFromItemIntoInteraction);
						}
						if (outcome4.MakeItemPlacedOnClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetMakeItemPlacedOnClickedItem(outcome4.MakeItemPlacedOnClickedItem);
						}
						if (outcome4.InjectSkinnedSkin)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetInjectSkinnedSkin(outcome4.InjectSkinnedSkin);
						}
						if (outcome4.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkinPropertyTagToGrabSkinFrom(outcome4.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome4.Duration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetDuration(outcome4.Duration);
						}
						if (outcome4.PullCovers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetPullCovers(outcome4.PullCovers);
						}
						if (outcome4.RemoveFromDeformation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetRemoveFromDeformation(outcome4.RemoveFromDeformation);
						}
						if (outcome4.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetItemDirtinessLogic(outcome4.ItemDirtinessLogic);
						}
						if (outcome4.SkinToInject != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkinToInject(outcome4.SkinToInject);
						}
						if (outcome4.ItemSkinType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetItemSkinType(outcome4.ItemSkinType);
						}
						if (outcome4.SkinSkillRequirementProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkinSkillRequirementProperty(outcome4.SkinSkillRequirementProperty);
						}
						if (outcome4.AudioContainerSkinTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAudioContainerSkinTag(outcome4.AudioContainerSkinTag);
						}
						if (outcome4.Equipment != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetEquipment(outcome4.Equipment);
						}
						if (outcome4.NeedToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNeedToAffect(outcome4.NeedToAffect);
						}
						if (outcome4.StatusEffectGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetStatusEffectGUID(outcome4.StatusEffectGUID);
						}
						if (outcome4.StatusEffectHasOverrideDuration)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetStatusEffectHasOverrideDuration(outcome4.StatusEffectHasOverrideDuration);
						}
						if (outcome4.StatusEffectOverrideDuration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetStatusEffectOverrideDuration(outcome4.StatusEffectOverrideDuration);
						}
						if (outcome4.ShowStatusEffectAdded)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetShowStatusEffectAdded(outcome4.ShowStatusEffectAdded);
						}
						if (outcome4.PersonalityExperienceGained != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetPersonalityExperienceGained(outcome4.PersonalityExperienceGained);
						}
						if (outcome4.BasedOnVariable)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetBasedOnVariable(outcome4.BasedOnVariable);
						}
						if (outcome4.Multiplier != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetMultiplier(outcome4.Multiplier);
						}
						if (outcome4.NeedDecayValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNeedDecayValue(outcome4.NeedDecayValue);
						}
						if (outcome4.NeedReliefValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNeedReliefValue(outcome4.NeedReliefValue);
						}
						if (outcome4.NeedValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNeedValue(outcome4.NeedValue);
						}
						if (outcome4.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSkillPercentageValueToLevelUp(outcome4.SkillPercentageValueToLevelUp);
						}
						if (outcome4.FloatingTextProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetFloatingTextProfile(outcome4.FloatingTextProfile);
						}
						if (outcome4.FloatingTextTranslationKey != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetFloatingTextTranslationKey(outcome4.FloatingTextTranslationKey);
						}
						if (outcome4.NumberOfPoints != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNumberOfPoints(outcome4.NumberOfPoints);
						}
						if (outcome4.Domain != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetDomain(outcome4.Domain);
						}
						if (outcome4.Increment != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetIncrement(outcome4.Increment);
						}
						if (outcome4.UnlockableValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetUnlockableValue(outcome4.UnlockableValue);
						}
						if (outcome4.MakeTargetMainCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetMakeTargetMainCharacter(outcome4.MakeTargetMainCharacter);
						}
						if (outcome4.IgnoringSelf)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetIgnoringSelf(outcome4.IgnoringSelf);
						}
						if (outcome4.MinutesValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetMinutesValue(outcome4.MinutesValue);
						}
						if (outcome4.AngleOffset != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAngleOffset(outcome4.AngleOffset);
						}
						if (outcome4.SpecialLot != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSpecialLot(outcome4.SpecialLot);
						}
						if (outcome4.ScrollingEnvironmentSquence != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetScrollingEnvironmentSquence(outcome4.ScrollingEnvironmentSquence);
						}
						if (outcome4.AchievementToTrigger != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAchievementToTrigger(outcome4.AchievementToTrigger);
						}
						if (outcome4.Name != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetName(outcome4.Name);
						}
						if (outcome4.NormalizedPosition != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNormalizedPosition(outcome4.NormalizedPosition);
						}
						if (outcome4.Storyboard != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetStoryboard(outcome4.Storyboard);
						}
						if (outcome4.OutfitType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetOutfitType(outcome4.OutfitType);
						}
						if (outcome4.SpecificOutfit != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetSpecificOutfit(outcome4.SpecificOutfit);
						}
						if (outcome4.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetLimitedCharacterCreatorAccess(outcome4.LimitedCharacterCreatorAccess);
						}
						if (outcome4.Value != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetValue(outcome4.Value);
						}
						if (outcome4.CalendarEvent != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCalendarEvent(outcome4.CalendarEvent);
						}
						if (outcome4.Goal != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetGoal(outcome4.Goal);
						}
						if (outcome4.Letter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetLetter(outcome4.Letter);
						}
						if (outcome4.Aura != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAura(outcome4.Aura);
						}
						if (outcome4.AlsoUpdateInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAlsoUpdateInteraction(outcome4.AlsoUpdateInteraction);
						}
						if (outcome4.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetItemPlacementSlotsTypeGUID(outcome4.ItemPlacementSlotsTypeGUID);
						}
						if (outcome4.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome4.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome4.PageToOpen != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetPageToOpen(outcome4.PageToOpen);
						}
						if (outcome4.AudioContainer != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetAudioContainer(outcome4.AudioContainer);
						}
						if (outcome4.TownAutonomyRule != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetTownAutonomyRule(outcome4.TownAutonomyRule);
						}
						if (outcome4.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetNotificationOnUserSelectedCharacter(outcome4.NotificationOnUserSelectedCharacter);
						}
						if (outcome4.DropOnFloor)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetDropOnFloor(outcome4.DropOnFloor);
						}
						if (outcome4.FastTravelMethod != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetFastTravelMethod(outcome4.FastTravelMethod);
						}
						if (outcome4.LotTypeToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetLotTypeToZoom(outcome4.LotTypeToZoom);
						}
						if (outcome4.CompanyLotToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCompanyLotToZoom(outcome4.CompanyLotToZoom);
						}
						if (outcome4.LotGUIDToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetLotGUIDToZoom(outcome4.LotGUIDToZoom);
						}
						if (outcome4.CameraShakeProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerformOnTargetCharacter_GetArrayElement(num9, gUID15)
								.SetCameraShakeProfile(outcome4.CameraShakeProfile);
						}
					}
				}
				if (outcome.MakeTargetMainCharacter)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetMakeTargetMainCharacter(outcome.MakeTargetMainCharacter);
				}
				if (outcome.OutcomesToPerform != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.OutcomesToPerform_SetArraySize(outcome.OutcomesToPerform.Length);
					for (int num10 = 0; num10 < outcome.OutcomesToPerform.Length; num10++)
					{
						Outcome outcome5 = outcome.OutcomesToPerform[num10];
						ulong gUID16 = outcome5.GUID;
						if (outcome5.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetGUID(outcome5.GUID);
						}
						if (outcome5.Type != OutcomeType.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetType(outcome5.Type);
						}
						if (outcome5.Timing != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetTiming(outcome5.Timing);
						}
						if (outcome5.Skill != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkill(outcome5.Skill);
						}
						if (outcome5.SkillLevelToSet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkillLevelToSet(outcome5.SkillLevelToSet);
						}
						if (outcome5.SkillExperienceGained != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkillExperienceGained(outcome5.SkillExperienceGained);
						}
						if (outcome5.AmongSkillsAlreadyPractised)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAmongSkillsAlreadyPractised(outcome5.AmongSkillsAlreadyPractised);
						}
						if (outcome5.AmongSkillsUsefulForOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAmongSkillsUsefulForOccupation(outcome5.AmongSkillsUsefulForOccupation);
						}
						if (outcome5.AmongSkillsWorkedOnToday)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAmongSkillsWorkedOnToday(outcome5.AmongSkillsWorkedOnToday);
						}
						if (outcome5.PreventSkillLevelUp)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetPreventSkillLevelUp(outcome5.PreventSkillLevelUp);
						}
						if (outcome5.MessageToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetMessageToCall(outcome5.MessageToCall);
						}
						if (outcome5.CheatToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCheatToCall(outcome5.CheatToCall);
						}
						if (outcome5.LabelToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetLabelToAffect(outcome5.LabelToAffect);
						}
						if (outcome5.LabelToImprove != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetLabelToImprove(outcome5.LabelToImprove);
						}
						if (outcome5.InformationToGet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetInformationToGet(outcome5.InformationToGet);
						}
						if (outcome5.Occupation != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetOccupation(outcome5.Occupation);
						}
						if (outcome5.TargetsSpecificCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetTargetsSpecificCharacter(outcome5.TargetsSpecificCharacter);
						}
						if (outcome5.CharacterIndex != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCharacterIndex(outcome5.CharacterIndex);
						}
						if (outcome5.BillableElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetBillableElement(outcome5.BillableElement);
						}
						if (outcome5.UsageAmount != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetUsageAmount(outcome5.UsageAmount);
						}
						if (outcome5.MoneyAmount != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetMoneyAmount(outcome5.MoneyAmount);
						}
						if (outcome5.SkinMoneyProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkinMoneyProperty(outcome5.SkinMoneyProperty);
						}
						if (outcome5.StanceChangeValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetStanceChangeValue(outcome5.StanceChangeValue);
						}
						if (outcome5.UsesStaticSuccessRate)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetUsesStaticSuccessRate(outcome5.UsesStaticSuccessRate);
						}
						if (outcome5.IgnoreGlobalModifiers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetIgnoreGlobalModifiers(outcome5.IgnoreGlobalModifiers);
						}
						if (outcome5.SuccessRateBaseLevel != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSuccessRateBaseLevel(outcome5.SuccessRateBaseLevel);
						}
						if (outcome5.SuccessRate != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSuccessRate(outcome5.SuccessRate);
						}
						if (outcome5.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetRandomSeedType(outcome5.RandomSeedType);
						}
						if (outcome5.InteractionSkinGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetInteractionSkinGUID(outcome5.InteractionSkinGUID);
						}
						if (outcome5.Notification != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNotification(outcome5.Notification);
						}
						if (outcome5.IgnoreNonHouseholdCharacters)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetIgnoreNonHouseholdCharacters(outcome5.IgnoreNonHouseholdCharacters);
						}
						if (outcome5.NotificationNoMoreSkins != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNotificationNoMoreSkins(outcome5.NotificationNoMoreSkins);
						}
						if (outcome5.NotificationAlreadyKnown != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNotificationAlreadyKnown(outcome5.NotificationAlreadyKnown);
						}
						if (outcome5.PrefabGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetPrefabGUID(outcome5.PrefabGUID);
						}
						if (outcome5.CatalogueItemGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCatalogueItemGUID(outcome5.CatalogueItemGUID);
						}
						if (outcome5.DoNotAttemptToAddDataItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetDoNotAttemptToAddDataItem(outcome5.DoNotAttemptToAddDataItem);
						}
						if (outcome5.ShowNotification)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetShowNotification(outcome5.ShowNotification);
						}
						if (outcome5.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCatalogueItemSkinnedByTag(outcome5.CatalogueItemSkinnedByTag);
						}
						if (outcome5.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome5.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome5.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCatalogueItemSkinnedByTagStepState(outcome5.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome5.CatalogueItemFurtherSkinned)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCatalogueItemFurtherSkinned(outcome5.CatalogueItemFurtherSkinned);
						}
						if (outcome5.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome5.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome5.CatalogueItemTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCatalogueItemTag(outcome5.CatalogueItemTag);
						}
						if (outcome5.CopyItemStates)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCopyItemStates(outcome5.CopyItemStates);
						}
						if (outcome5.WholeNumberOnly)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetWholeNumberOnly(outcome5.WholeNumberOnly);
						}
						if (outcome5.CollectibleElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCollectibleElement(outcome5.CollectibleElement);
						}
						if (outcome5.ItemLocatorTagGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetItemLocatorTagGUID(outcome5.ItemLocatorTagGUID);
						}
						if (outcome5.Want != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetWant(outcome5.Want);
						}
						if (outcome5.WantIgnoresLimit)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetWantIgnoresLimit(outcome5.WantIgnoresLimit);
						}
						if (outcome5.IsGenericEmotion)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetIsGenericEmotion(outcome5.IsGenericEmotion);
						}
						if (outcome5.Emotion != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetEmotion(outcome5.Emotion);
						}
						if (outcome5.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetExperienceToLevelUpPercentage(outcome5.ExperienceToLevelUpPercentage);
						}
						if (outcome5.IsSkillRangeValues)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetIsSkillRangeValues(outcome5.IsSkillRangeValues);
						}
						if (outcome5.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkillLevelRule(outcome5.SkillLevelRule);
						}
						if (outcome5.SkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkillLevelValue(outcome5.SkillLevelValue);
						}
						if (outcome5.StartSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetStartSkillLevelValue(outcome5.StartSkillLevelValue);
						}
						if (outcome5.EndSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetEndSkillLevelValue(outcome5.EndSkillLevelValue);
						}
						if (outcome5.EmotionType != EmotionsInControl.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetEmotionType(outcome5.EmotionType);
						}
						if (outcome5.ConsumeEmotionHasRules)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetConsumeEmotionHasRules(outcome5.ConsumeEmotionHasRules);
						}
						if (outcome5.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetConsumeEmotionRule(outcome5.ConsumeEmotionRule);
						}
						if (outcome5.ConsumeEmotionRuleValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetConsumeEmotionRuleValue(outcome5.ConsumeEmotionRuleValue);
						}
						if (outcome5.Secret != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSecret(outcome5.Secret);
						}
						if (outcome5.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAffectedOccupation(outcome5.AffectedOccupation);
						}
						if (outcome5.Company != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCompany(outcome5.Company);
						}
						if (outcome5.Unlockable != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetUnlockable(outcome5.Unlockable);
						}
						if (outcome5.NumberOfVacationDays != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNumberOfVacationDays(outcome5.NumberOfVacationDays);
						}
						if (outcome5.StayInCurrentInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetStayInCurrentInteraction(outcome5.StayInCurrentInteraction);
						}
						if (outcome5.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetItemTarget(outcome5.ItemTarget);
						}
						if (outcome5.GiveMoney)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetGiveMoney(outcome5.GiveMoney);
						}
						if (outcome5.BodyLocatorGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetBodyLocatorGUID(outcome5.BodyLocatorGUID);
						}
						if (outcome5.MakeTakenItemCreatedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetMakeTakenItemCreatedItem(outcome5.MakeTakenItemCreatedItem);
						}
						if (outcome5.InjectSkinFromItemIntoInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetInjectSkinFromItemIntoInteraction(outcome5.InjectSkinFromItemIntoInteraction);
						}
						if (outcome5.MakeItemPlacedOnClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetMakeItemPlacedOnClickedItem(outcome5.MakeItemPlacedOnClickedItem);
						}
						if (outcome5.InjectSkinnedSkin)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetInjectSkinnedSkin(outcome5.InjectSkinnedSkin);
						}
						if (outcome5.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkinPropertyTagToGrabSkinFrom(outcome5.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome5.Duration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetDuration(outcome5.Duration);
						}
						if (outcome5.PullCovers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetPullCovers(outcome5.PullCovers);
						}
						if (outcome5.RemoveFromDeformation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetRemoveFromDeformation(outcome5.RemoveFromDeformation);
						}
						if (outcome5.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetItemDirtinessLogic(outcome5.ItemDirtinessLogic);
						}
						if (outcome5.SkinToInject != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkinToInject(outcome5.SkinToInject);
						}
						if (outcome5.ItemSkinType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetItemSkinType(outcome5.ItemSkinType);
						}
						if (outcome5.SkinSkillRequirementProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkinSkillRequirementProperty(outcome5.SkinSkillRequirementProperty);
						}
						if (outcome5.AudioContainerSkinTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAudioContainerSkinTag(outcome5.AudioContainerSkinTag);
						}
						if (outcome5.Equipment != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetEquipment(outcome5.Equipment);
						}
						if (outcome5.NeedToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNeedToAffect(outcome5.NeedToAffect);
						}
						if (outcome5.StatusEffectGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetStatusEffectGUID(outcome5.StatusEffectGUID);
						}
						if (outcome5.StatusEffectHasOverrideDuration)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetStatusEffectHasOverrideDuration(outcome5.StatusEffectHasOverrideDuration);
						}
						if (outcome5.StatusEffectOverrideDuration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetStatusEffectOverrideDuration(outcome5.StatusEffectOverrideDuration);
						}
						if (outcome5.ShowStatusEffectAdded)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetShowStatusEffectAdded(outcome5.ShowStatusEffectAdded);
						}
						if (outcome5.PersonalityExperienceGained != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetPersonalityExperienceGained(outcome5.PersonalityExperienceGained);
						}
						if (outcome5.BasedOnVariable)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetBasedOnVariable(outcome5.BasedOnVariable);
						}
						if (outcome5.Multiplier != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetMultiplier(outcome5.Multiplier);
						}
						if (outcome5.NeedDecayValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNeedDecayValue(outcome5.NeedDecayValue);
						}
						if (outcome5.NeedReliefValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNeedReliefValue(outcome5.NeedReliefValue);
						}
						if (outcome5.NeedValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNeedValue(outcome5.NeedValue);
						}
						if (outcome5.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSkillPercentageValueToLevelUp(outcome5.SkillPercentageValueToLevelUp);
						}
						if (outcome5.FloatingTextProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetFloatingTextProfile(outcome5.FloatingTextProfile);
						}
						if (outcome5.FloatingTextTranslationKey != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetFloatingTextTranslationKey(outcome5.FloatingTextTranslationKey);
						}
						if (outcome5.NumberOfPoints != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNumberOfPoints(outcome5.NumberOfPoints);
						}
						if (outcome5.Domain != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetDomain(outcome5.Domain);
						}
						if (outcome5.Increment != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetIncrement(outcome5.Increment);
						}
						if (outcome5.UnlockableValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetUnlockableValue(outcome5.UnlockableValue);
						}
						if (outcome5.MakeTargetMainCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetMakeTargetMainCharacter(outcome5.MakeTargetMainCharacter);
						}
						if (outcome5.IgnoringSelf)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetIgnoringSelf(outcome5.IgnoringSelf);
						}
						if (outcome5.MinutesValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetMinutesValue(outcome5.MinutesValue);
						}
						if (outcome5.AngleOffset != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAngleOffset(outcome5.AngleOffset);
						}
						if (outcome5.SpecialLot != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSpecialLot(outcome5.SpecialLot);
						}
						if (outcome5.ScrollingEnvironmentSquence != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetScrollingEnvironmentSquence(outcome5.ScrollingEnvironmentSquence);
						}
						if (outcome5.AchievementToTrigger != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAchievementToTrigger(outcome5.AchievementToTrigger);
						}
						if (outcome5.Name != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetName(outcome5.Name);
						}
						if (outcome5.NormalizedPosition != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNormalizedPosition(outcome5.NormalizedPosition);
						}
						if (outcome5.Storyboard != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetStoryboard(outcome5.Storyboard);
						}
						if (outcome5.OutfitType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetOutfitType(outcome5.OutfitType);
						}
						if (outcome5.SpecificOutfit != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetSpecificOutfit(outcome5.SpecificOutfit);
						}
						if (outcome5.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetLimitedCharacterCreatorAccess(outcome5.LimitedCharacterCreatorAccess);
						}
						if (outcome5.Value != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetValue(outcome5.Value);
						}
						if (outcome5.CalendarEvent != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCalendarEvent(outcome5.CalendarEvent);
						}
						if (outcome5.Goal != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetGoal(outcome5.Goal);
						}
						if (outcome5.Letter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetLetter(outcome5.Letter);
						}
						if (outcome5.Aura != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAura(outcome5.Aura);
						}
						if (outcome5.AlsoUpdateInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAlsoUpdateInteraction(outcome5.AlsoUpdateInteraction);
						}
						if (outcome5.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetItemPlacementSlotsTypeGUID(outcome5.ItemPlacementSlotsTypeGUID);
						}
						if (outcome5.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome5.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome5.PageToOpen != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetPageToOpen(outcome5.PageToOpen);
						}
						if (outcome5.AudioContainer != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetAudioContainer(outcome5.AudioContainer);
						}
						if (outcome5.TownAutonomyRule != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetTownAutonomyRule(outcome5.TownAutonomyRule);
						}
						if (outcome5.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetNotificationOnUserSelectedCharacter(outcome5.NotificationOnUserSelectedCharacter);
						}
						if (outcome5.DropOnFloor)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetDropOnFloor(outcome5.DropOnFloor);
						}
						if (outcome5.FastTravelMethod != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetFastTravelMethod(outcome5.FastTravelMethod);
						}
						if (outcome5.LotTypeToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetLotTypeToZoom(outcome5.LotTypeToZoom);
						}
						if (outcome5.CompanyLotToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCompanyLotToZoom(outcome5.CompanyLotToZoom);
						}
						if (outcome5.LotGUIDToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetLotGUIDToZoom(outcome5.LotGUIDToZoom);
						}
						if (outcome5.CameraShakeProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
								.OutcomesToPerform_GetArrayElement(num10, gUID16)
								.SetCameraShakeProfile(outcome5.CameraShakeProfile);
						}
					}
				}
				if (outcome.IgnoringSelf)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetIgnoringSelf(outcome.IgnoringSelf);
				}
				if (outcome.MinutesValue != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetMinutesValue(outcome.MinutesValue);
				}
				if (outcome.AngleOffset != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAngleOffset(outcome.AngleOffset);
				}
				if (outcome.SpecialLot != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSpecialLot(outcome.SpecialLot);
				}
				if (outcome.ScrollingEnvironmentSquence != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetScrollingEnvironmentSquence(outcome.ScrollingEnvironmentSquence);
				}
				if (outcome.AchievementToTrigger != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAchievementToTrigger(outcome.AchievementToTrigger);
				}
				if (outcome.Name != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetName(outcome.Name);
				}
				if (outcome.NormalizedPosition != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNormalizedPosition(outcome.NormalizedPosition);
				}
				if (outcome.Storyboard != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetStoryboard(outcome.Storyboard);
				}
				if (outcome.OutfitType != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetOutfitType(outcome.OutfitType);
				}
				if (outcome.SpecificOutfit != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetSpecificOutfit(outcome.SpecificOutfit);
				}
				if (outcome.LimitedCharacterCreatorAccess != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetLimitedCharacterCreatorAccess(outcome.LimitedCharacterCreatorAccess);
				}
				if (outcome.Value != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetValue(outcome.Value);
				}
				if (outcome.CalendarEvent != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCalendarEvent(outcome.CalendarEvent);
				}
				if (outcome.Goal != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetGoal(outcome.Goal);
				}
				if (outcome.Letter != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetLetter(outcome.Letter);
				}
				if (outcome.Aura != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAura(outcome.Aura);
				}
				if (outcome.AlsoUpdateInteraction)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAlsoUpdateInteraction(outcome.AlsoUpdateInteraction);
				}
				if (outcome.ItemPlacementSlotsTypeGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetItemPlacementSlotsTypeGUID(outcome.ItemPlacementSlotsTypeGUID);
				}
				if (outcome.PlaceItemOnTargetedItemPlacementSlot)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetPlaceItemOnTargetedItemPlacementSlot(outcome.PlaceItemOnTargetedItemPlacementSlot);
				}
				if (outcome.PageToOpen != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetPageToOpen(outcome.PageToOpen);
				}
				if (outcome.AudioContainer != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetAudioContainer(outcome.AudioContainer);
				}
				if (outcome.TownAutonomyRule != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetTownAutonomyRule(outcome.TownAutonomyRule);
				}
				if (outcome.NotificationOnUserSelectedCharacter != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetNotificationOnUserSelectedCharacter(outcome.NotificationOnUserSelectedCharacter);
				}
				if (outcome.DropOnFloor)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetDropOnFloor(outcome.DropOnFloor);
				}
				if (outcome.FastTravelMethod != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetFastTravelMethod(outcome.FastTravelMethod);
				}
				if (outcome.LotTypeToZoom != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetLotTypeToZoom(outcome.LotTypeToZoom);
				}
				if (outcome.CompanyLotToZoom != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCompanyLotToZoom(outcome.CompanyLotToZoom);
				}
				if (outcome.LotGUIDToZoom != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetLotGUIDToZoom(outcome.LotGUIDToZoom);
				}
				if (outcome.CameraShakeProfile != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(l, gUID5)
						.SetCameraShakeProfile(outcome.CameraShakeProfile);
				}
			}
		}
		if (item.PlayerView != null)
		{
			_ = item.PlayerView.CameraPosition;
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).PlayerView.SetCameraPosition(item.PlayerView.CameraPosition);
			_ = item.PlayerView.CameraRotation;
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).PlayerView.SetCameraRotation(item.PlayerView.CameraRotation);
			if (item.PlayerView.CameraDistance != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).PlayerView.SetCameraDistance(item.PlayerView.CameraDistance);
			}
			if (item.PlayerView.CameraXAngleRatio != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).PlayerView.SetCameraXAngleRatio(item.PlayerView.CameraXAngleRatio);
			}
			if (item.PlayerView.CurrentSelectedFloorLayer != 0)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).PlayerView.SetCurrentSelectedFloorLayer(item.PlayerView.CurrentSelectedFloorLayer);
			}
			if (item.PlayerView.LockCamera)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).PlayerView.SetLockCamera(item.PlayerView.LockCamera);
			}
		}
		if (item.Fog != null)
		{
			if (item.Fog.FogIntensity != 0f)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Fog.SetFogIntensity(item.Fog.FogIntensity);
			}
			if (item.Fog.OverrideFogColor)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Fog.SetOverrideFogColor(item.Fog.OverrideFogColor);
			}
			_ = item.Fog.FogColor;
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(parentIndex, gUID).StoryboardElements_GetArrayElement(num, newGUID).Fog.SetFogColor(item.Fog.FogColor);
		}
	}
}
