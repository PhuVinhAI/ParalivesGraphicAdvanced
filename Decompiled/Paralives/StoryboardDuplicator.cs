using Paralives.UIAnimations;
using Setting;
using UnityEngine;

public class StoryboardDuplicator
{
	public static void Duplicate(Storyboard item)
	{
		int num = Settings.Get<Storyboards>().AllStoryboards.Length;
		Settings.StoryboardsSetterAPI.AllStoryboards_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.StoryboardElements != null)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_SetArraySize(item.StoryboardElements.Length);
			for (int i = 0; i < item.StoryboardElements.Length; i++)
			{
				StoryboardElement storyboardElement = item.StoryboardElements[i];
				ulong gUID = storyboardElement.GUID;
				if (storyboardElement.GUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetGUID(storyboardElement.GUID);
				}
				if (storyboardElement.DisplayName != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetDisplayName(storyboardElement.DisplayName);
				}
				if (storyboardElement.Type != StoryboardElementType.Camera)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetType(storyboardElement.Type);
				}
				if (storyboardElement.Time != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetTime(storyboardElement.Time);
				}
				if (storyboardElement.Duration != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetDuration(storyboardElement.Duration);
				}
				_ = storyboardElement.StartPosition;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetStartPosition(storyboardElement.StartPosition);
				_ = storyboardElement.StartRotation;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetStartRotation(storyboardElement.StartRotation);
				_ = storyboardElement.EndPosition;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetEndPosition(storyboardElement.EndPosition);
				_ = storyboardElement.EndRotation;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetEndRotation(storyboardElement.EndRotation);
				if (storyboardElement.StartPositionIsRelativeToCharacterOrItemOfGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetStartPositionIsRelativeToCharacterOrItemOfGUID(storyboardElement.StartPositionIsRelativeToCharacterOrItemOfGUID);
				}
				if (storyboardElement.EndPositionIsRelativeToACharacterOrItemOfGUID != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetEndPositionIsRelativeToACharacterOrItemOfGUID(storyboardElement.EndPositionIsRelativeToACharacterOrItemOfGUID);
				}
				if (storyboardElement.FadeInOut != null)
				{
					if (storyboardElement.FadeInOut.InDuration != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).FadeInOut.SetInDuration(storyboardElement.FadeInOut.InDuration);
					}
					if (storyboardElement.FadeInOut.InEasing != AnimationEasing.EaseType.linear)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).FadeInOut.SetInEasing(storyboardElement.FadeInOut.InEasing);
					}
					if (storyboardElement.FadeInOut.OutDuration != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).FadeInOut.SetOutDuration(storyboardElement.FadeInOut.OutDuration);
					}
					if (storyboardElement.FadeInOut.OutEasing != AnimationEasing.EaseType.linear)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).FadeInOut.SetOutEasing(storyboardElement.FadeInOut.OutEasing);
					}
				}
				if (storyboardElement.TimeSpeed != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetTimeSpeed(storyboardElement.TimeSpeed);
				}
				if (storyboardElement.TimeOfDay != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetTimeOfDay(storyboardElement.TimeOfDay);
				}
				if (storyboardElement.CameraShakeProfile != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetCameraShakeProfile(storyboardElement.CameraShakeProfile);
				}
				if (storyboardElement.IsOrthographic)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetIsOrthographic(storyboardElement.IsOrthographic);
				}
				if (storyboardElement.OrthographicSizeAtStart != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetOrthographicSizeAtStart(storyboardElement.OrthographicSizeAtStart);
				}
				if (storyboardElement.OrthographicSizeAtEnd != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetOrthographicSizeAtEnd(storyboardElement.OrthographicSizeAtEnd);
				}
				if (storyboardElement.FieldOfViewAtStart != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetFieldOfViewAtStart(storyboardElement.FieldOfViewAtStart);
				}
				if (storyboardElement.FieldOfViewAtEnd != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetFieldOfViewAtEnd(storyboardElement.FieldOfViewAtEnd);
				}
				if (storyboardElement.Characters != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Characters_SetArraySize(storyboardElement.Characters.Length);
					for (int j = 0; j < storyboardElement.Characters.Length; j++)
					{
						StoryboardCharacter storyboardCharacter = storyboardElement.Characters[j];
						ulong gUID2 = storyboardCharacter.GUID;
						if (storyboardCharacter.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Characters_GetArrayElement(j, gUID2)
								.SetGUID(storyboardCharacter.GUID);
						}
						if (storyboardCharacter.Character != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Characters_GetArrayElement(j, gUID2)
								.SetCharacter(storyboardCharacter.Character);
						}
						_ = storyboardCharacter.CharacterPosition;
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Characters_GetArrayElement(j, gUID2)
							.SetCharacterPosition(storyboardCharacter.CharacterPosition);
						_ = storyboardCharacter.CharacterRotation;
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Characters_GetArrayElement(j, gUID2)
							.SetCharacterRotation(storyboardCharacter.CharacterRotation);
					}
				}
				if (storyboardElement.ShouldResetPositionIfCharacterIsNotAnimated)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetShouldResetPositionIfCharacterIsNotAnimated(storyboardElement.ShouldResetPositionIfCharacterIsNotAnimated);
				}
				if (storyboardElement.Animation != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetAnimation(storyboardElement.Animation);
				}
				if (storyboardElement.AnimationContainer != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetAnimationContainer(storyboardElement.AnimationContainer);
				}
				if (storyboardElement.AnimationFadeInDuration != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetAnimationFadeInDuration(storyboardElement.AnimationFadeInDuration);
				}
				if (storyboardElement.FreezeAnimationPose)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetFreezeAnimationPose(storyboardElement.FreezeAnimationPose);
				}
				if (storyboardElement.FreezeAnimationPoseNormalizedTime != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetFreezeAnimationPoseNormalizedTime(storyboardElement.FreezeAnimationPoseNormalizedTime);
				}
				if (storyboardElement.Interaction != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetInteraction(storyboardElement.Interaction);
				}
				_ = storyboardElement.InteractionPosition;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetInteractionPosition(storyboardElement.InteractionPosition);
				if (storyboardElement.InteractionItemInstanceID != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetInteractionItemInstanceID(storyboardElement.InteractionItemInstanceID);
				}
				if (storyboardElement.CurveType != CurveType.Linear)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetCurveType(storyboardElement.CurveType);
				}
				if (storyboardElement.EasingPreset != AnimationEasing.EaseType.linear)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetEasingPreset(storyboardElement.EasingPreset);
				}
				if (storyboardElement.CustomCurve != null)
				{
					if (storyboardElement.CustomCurve.PreWrapMode != WrapMode.Default)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).CustomCurve.SetPreWrapMode(storyboardElement.CustomCurve.PreWrapMode);
					}
					if (storyboardElement.CustomCurve.PostWrapMode != WrapMode.Default)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).CustomCurve.SetPostWrapMode(storyboardElement.CustomCurve.PostWrapMode);
					}
					if (storyboardElement.CustomCurve.Resolution != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).CustomCurve.SetResolution(storyboardElement.CustomCurve.Resolution);
					}
				}
				if (storyboardElement.Text != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetText(storyboardElement.Text);
				}
				_ = storyboardElement.TextColor;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetTextColor(storyboardElement.TextColor);
				if (storyboardElement.TextSize != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetTextSize(storyboardElement.TextSize);
				}
				if (storyboardElement.TextAlignment != 0)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetTextAlignment(storyboardElement.TextAlignment);
				}
				if (storyboardElement.Image != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetImage(storyboardElement.Image);
				}
				if (storyboardElement.Scale != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetScale(storyboardElement.Scale);
				}
				_ = storyboardElement.Offset;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetOffset(storyboardElement.Offset);
				if (storyboardElement.AudioContainer != 0L)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetAudioContainer(storyboardElement.AudioContainer);
				}
				if (storyboardElement.AudioDiegeticTransitionSpatialBlend != 0f)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).SetAudioDiegeticTransitionSpatialBlend(storyboardElement.AudioDiegeticTransitionSpatialBlend);
				}
				if (storyboardElement.Items != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Items_SetArraySize(storyboardElement.Items.Length);
					for (int k = 0; k < storyboardElement.Items.Length; k++)
					{
						StoryboardItem storyboardItem = storyboardElement.Items[k];
						ulong gUID3 = storyboardItem.GUID;
						if (storyboardItem.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Items_GetArrayElement(k, gUID3)
								.SetGUID(storyboardItem.GUID);
						}
						if (storyboardItem.ItemInstanceID != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Items_GetArrayElement(k, gUID3)
								.SetItemInstanceID(storyboardItem.ItemInstanceID);
						}
					}
				}
				if (storyboardElement.ItemAppearAnimation != null)
				{
					if (storyboardElement.ItemAppearAnimation.Animation != StoryboardItemVisibilityAnimation.OldToNew)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).ItemAppearAnimation.SetAnimation(storyboardElement.ItemAppearAnimation.Animation);
					}
					if (storyboardElement.ItemAppearAnimation.InvertOrder)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).ItemAppearAnimation.SetInvertOrder(storyboardElement.ItemAppearAnimation.InvertOrder);
					}
					if (storyboardElement.ItemAppearAnimation.PlayItemAppearAnimationTween)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).ItemAppearAnimation.SetPlayItemAppearAnimationTween(storyboardElement.ItemAppearAnimation.PlayItemAppearAnimationTween);
					}
					if (storyboardElement.ItemAppearAnimation.AssignedItemFiltering != StoryboardItemVisibilityAnimationAssignedItems.Off)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).ItemAppearAnimation.SetAssignedItemFiltering(storyboardElement.ItemAppearAnimation.AssignedItemFiltering);
					}
					if (storyboardElement.ItemAppearAnimation.StartDelayInSeconds != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).ItemAppearAnimation.SetStartDelayInSeconds(storyboardElement.ItemAppearAnimation.StartDelayInSeconds);
					}
					_ = storyboardElement.ItemAppearAnimation.PivotPosition;
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).ItemAppearAnimation.SetPivotPosition(storyboardElement.ItemAppearAnimation.PivotPosition);
					_ = storyboardElement.ItemAppearAnimation.PivotNormal;
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).ItemAppearAnimation.SetPivotNormal(storyboardElement.ItemAppearAnimation.PivotNormal);
				}
				if (storyboardElement.DepthOfField != null)
				{
					if (storyboardElement.DepthOfField.FocusDistance != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).DepthOfField.SetFocusDistance(storyboardElement.DepthOfField.FocusDistance);
					}
					if (storyboardElement.DepthOfField.FocalLength != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).DepthOfField.SetFocalLength(storyboardElement.DepthOfField.FocalLength);
					}
					if (storyboardElement.DepthOfField.Aperture != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).DepthOfField.SetAperture(storyboardElement.DepthOfField.Aperture);
					}
				}
				if (storyboardElement.Filter != null)
				{
					if (storyboardElement.Filter.Filter != 0L)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Filter.SetFilter(storyboardElement.Filter.Filter);
					}
					if (storyboardElement.Filter.FilterIntensity != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Filter.SetFilterIntensity(storyboardElement.Filter.FilterIntensity);
					}
				}
				if (storyboardElement.Outcomes != null)
				{
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_SetArraySize(storyboardElement.Outcomes.Length);
					for (int l = 0; l < storyboardElement.Outcomes.Length; l++)
					{
						Outcome outcome = storyboardElement.Outcomes[l];
						ulong gUID4 = outcome.GUID;
						if (outcome.GUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetGUID(outcome.GUID);
						}
						if (outcome.Type != OutcomeType.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetType(outcome.Type);
						}
						if (outcome.Timing != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetTiming(outcome.Timing);
						}
						if (outcome.Skill != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkill(outcome.Skill);
						}
						if (outcome.SkillLevelToSet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkillLevelToSet(outcome.SkillLevelToSet);
						}
						if (outcome.SkillExperienceGained != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkillExperienceGained(outcome.SkillExperienceGained);
						}
						if (outcome.AmongSkillsAlreadyPractised)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAmongSkillsAlreadyPractised(outcome.AmongSkillsAlreadyPractised);
						}
						if (outcome.AmongSkillsUsefulForOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAmongSkillsUsefulForOccupation(outcome.AmongSkillsUsefulForOccupation);
						}
						if (outcome.AmongSkillsWorkedOnToday)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAmongSkillsWorkedOnToday(outcome.AmongSkillsWorkedOnToday);
						}
						if (outcome.PreventSkillLevelUp)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetPreventSkillLevelUp(outcome.PreventSkillLevelUp);
						}
						if (outcome.MessageToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetMessageToCall(outcome.MessageToCall);
						}
						if (outcome.CheatToCall != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCheatToCall(outcome.CheatToCall);
						}
						if (outcome.LabelToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetLabelToAffect(outcome.LabelToAffect);
						}
						if (outcome.LabelToImprove != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetLabelToImprove(outcome.LabelToImprove);
						}
						if (outcome.InformationToGet != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetInformationToGet(outcome.InformationToGet);
						}
						if (outcome.Occupation != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetOccupation(outcome.Occupation);
						}
						if (outcome.TargetsSpecificCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetTargetsSpecificCharacter(outcome.TargetsSpecificCharacter);
						}
						if (outcome.CharacterIndex != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCharacterIndex(outcome.CharacterIndex);
						}
						if (outcome.BillableElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetBillableElement(outcome.BillableElement);
						}
						if (outcome.UsageAmount != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetUsageAmount(outcome.UsageAmount);
						}
						if (outcome.MoneyAmount != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetMoneyAmount(outcome.MoneyAmount);
						}
						if (outcome.SkinMoneyProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkinMoneyProperty(outcome.SkinMoneyProperty);
						}
						if (outcome.StanceChangeValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetStanceChangeValue(outcome.StanceChangeValue);
						}
						if (outcome.UsesStaticSuccessRate)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetUsesStaticSuccessRate(outcome.UsesStaticSuccessRate);
						}
						if (outcome.IgnoreGlobalModifiers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetIgnoreGlobalModifiers(outcome.IgnoreGlobalModifiers);
						}
						if (outcome.SuccessRateBaseLevel != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSuccessRateBaseLevel(outcome.SuccessRateBaseLevel);
						}
						if (outcome.SuccessRate != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSuccessRate(outcome.SuccessRate);
						}
						if (outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetRandomSeedType(outcome.RandomSeedType);
						}
						if (outcome.InteractionSkinGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetInteractionSkinGUID(outcome.InteractionSkinGUID);
						}
						if (outcome.Notification != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNotification(outcome.Notification);
						}
						if (outcome.IgnoreNonHouseholdCharacters)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetIgnoreNonHouseholdCharacters(outcome.IgnoreNonHouseholdCharacters);
						}
						if (outcome.NotificationNoMoreSkins != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNotificationNoMoreSkins(outcome.NotificationNoMoreSkins);
						}
						if (outcome.NotificationAlreadyKnown != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNotificationAlreadyKnown(outcome.NotificationAlreadyKnown);
						}
						if (outcome.PrefabGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetPrefabGUID(outcome.PrefabGUID);
						}
						if (outcome.CatalogueItemGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCatalogueItemGUID(outcome.CatalogueItemGUID);
						}
						if (outcome.DoNotAttemptToAddDataItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetDoNotAttemptToAddDataItem(outcome.DoNotAttemptToAddDataItem);
						}
						if (outcome.ShowNotification)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetShowNotification(outcome.ShowNotification);
						}
						if (outcome.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCatalogueItemSkinnedByTag(outcome.CatalogueItemSkinnedByTag);
						}
						if (outcome.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCatalogueItemSkinnedByTagStepState(outcome.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome.CatalogueItemFurtherSkinned)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCatalogueItemFurtherSkinned(outcome.CatalogueItemFurtherSkinned);
						}
						if (outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome.CatalogueItemTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCatalogueItemTag(outcome.CatalogueItemTag);
						}
						if (outcome.CopyItemStates)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCopyItemStates(outcome.CopyItemStates);
						}
						if (outcome.WholeNumberOnly)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetWholeNumberOnly(outcome.WholeNumberOnly);
						}
						if (outcome.CollectibleElement != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCollectibleElement(outcome.CollectibleElement);
						}
						if (outcome.ItemLocatorTagGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetItemLocatorTagGUID(outcome.ItemLocatorTagGUID);
						}
						if (outcome.Want != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetWant(outcome.Want);
						}
						if (outcome.WantIgnoresLimit)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetWantIgnoresLimit(outcome.WantIgnoresLimit);
						}
						if (outcome.IsGenericEmotion)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetIsGenericEmotion(outcome.IsGenericEmotion);
						}
						if (outcome.Emotion != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetEmotion(outcome.Emotion);
						}
						if (outcome.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetExperienceToLevelUpPercentage(outcome.ExperienceToLevelUpPercentage);
						}
						if (outcome.IsSkillRangeValues)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetIsSkillRangeValues(outcome.IsSkillRangeValues);
						}
						if (outcome.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkillLevelRule(outcome.SkillLevelRule);
						}
						if (outcome.SkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkillLevelValue(outcome.SkillLevelValue);
						}
						if (outcome.StartSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetStartSkillLevelValue(outcome.StartSkillLevelValue);
						}
						if (outcome.EndSkillLevelValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetEndSkillLevelValue(outcome.EndSkillLevelValue);
						}
						if (outcome.EmotionType != EmotionsInControl.None)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetEmotionType(outcome.EmotionType);
						}
						if (outcome.ConsumeEmotionHasRules)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetConsumeEmotionHasRules(outcome.ConsumeEmotionHasRules);
						}
						if (outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetConsumeEmotionRule(outcome.ConsumeEmotionRule);
						}
						if (outcome.ConsumeEmotionRuleValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetConsumeEmotionRuleValue(outcome.ConsumeEmotionRuleValue);
						}
						if (outcome.Secret != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSecret(outcome.Secret);
						}
						if (outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAffectedOccupation(outcome.AffectedOccupation);
						}
						if (outcome.Company != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCompany(outcome.Company);
						}
						if (outcome.Unlockable != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetUnlockable(outcome.Unlockable);
						}
						if (outcome.NumberOfVacationDays != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNumberOfVacationDays(outcome.NumberOfVacationDays);
						}
						if (outcome.StayInCurrentInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetStayInCurrentInteraction(outcome.StayInCurrentInteraction);
						}
						if (outcome.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetItemTarget(outcome.ItemTarget);
						}
						if (outcome.GiveMoney)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetGiveMoney(outcome.GiveMoney);
						}
						if (outcome.BodyLocatorGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetBodyLocatorGUID(outcome.BodyLocatorGUID);
						}
						if (outcome.MakeTakenItemCreatedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetMakeTakenItemCreatedItem(outcome.MakeTakenItemCreatedItem);
						}
						if (outcome.InjectSkinFromItemIntoInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetInjectSkinFromItemIntoInteraction(outcome.InjectSkinFromItemIntoInteraction);
						}
						if (outcome.MakeItemPlacedOnClickedItem)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetMakeItemPlacedOnClickedItem(outcome.MakeItemPlacedOnClickedItem);
						}
						if (outcome.InjectSkinnedSkin)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetInjectSkinnedSkin(outcome.InjectSkinnedSkin);
						}
						if (outcome.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkinPropertyTagToGrabSkinFrom(outcome.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome.Duration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetDuration(outcome.Duration);
						}
						if (outcome.PullCovers)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetPullCovers(outcome.PullCovers);
						}
						if (outcome.RemoveFromDeformation)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetRemoveFromDeformation(outcome.RemoveFromDeformation);
						}
						if (outcome.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetItemDirtinessLogic(outcome.ItemDirtinessLogic);
						}
						if (outcome.SkinToInject != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkinToInject(outcome.SkinToInject);
						}
						if (outcome.ItemSkinType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetItemSkinType(outcome.ItemSkinType);
						}
						if (outcome.SkinSkillRequirementProperty != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkinSkillRequirementProperty(outcome.SkinSkillRequirementProperty);
						}
						if (outcome.AudioContainerSkinTag != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAudioContainerSkinTag(outcome.AudioContainerSkinTag);
						}
						if (outcome.Equipment != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetEquipment(outcome.Equipment);
						}
						if (outcome.NeedToAffect != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNeedToAffect(outcome.NeedToAffect);
						}
						if (outcome.StatusEffectGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetStatusEffectGUID(outcome.StatusEffectGUID);
						}
						if (outcome.StatusEffectHasOverrideDuration)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetStatusEffectHasOverrideDuration(outcome.StatusEffectHasOverrideDuration);
						}
						if (outcome.StatusEffectOverrideDuration != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetStatusEffectOverrideDuration(outcome.StatusEffectOverrideDuration);
						}
						if (outcome.ShowStatusEffectAdded)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetShowStatusEffectAdded(outcome.ShowStatusEffectAdded);
						}
						if (outcome.PersonalityExperienceGained != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetPersonalityExperienceGained(outcome.PersonalityExperienceGained);
						}
						if (outcome.BasedOnVariable)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetBasedOnVariable(outcome.BasedOnVariable);
						}
						if (outcome.Multiplier != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetMultiplier(outcome.Multiplier);
						}
						if (outcome.NeedDecayValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNeedDecayValue(outcome.NeedDecayValue);
						}
						if (outcome.NeedReliefValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNeedReliefValue(outcome.NeedReliefValue);
						}
						if (outcome.NeedValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNeedValue(outcome.NeedValue);
						}
						if (outcome.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSkillPercentageValueToLevelUp(outcome.SkillPercentageValueToLevelUp);
						}
						if (outcome.FloatingTextProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetFloatingTextProfile(outcome.FloatingTextProfile);
						}
						if (outcome.FloatingTextTranslationKey != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetFloatingTextTranslationKey(outcome.FloatingTextTranslationKey);
						}
						if (outcome.NumberOfPoints != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNumberOfPoints(outcome.NumberOfPoints);
						}
						if (outcome.Domain != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetDomain(outcome.Domain);
						}
						if (outcome.Increment != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetIncrement(outcome.Increment);
						}
						if (outcome.UnlockableValue != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetUnlockableValue(outcome.UnlockableValue);
						}
						if (outcome.MakeTargetMainCharacter)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetMakeTargetMainCharacter(outcome.MakeTargetMainCharacter);
						}
						if (outcome.IgnoringSelf)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetIgnoringSelf(outcome.IgnoringSelf);
						}
						if (outcome.MinutesValue != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetMinutesValue(outcome.MinutesValue);
						}
						if (outcome.AngleOffset != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAngleOffset(outcome.AngleOffset);
						}
						if (outcome.SpecialLot != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSpecialLot(outcome.SpecialLot);
						}
						if (outcome.ScrollingEnvironmentSquence != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetScrollingEnvironmentSquence(outcome.ScrollingEnvironmentSquence);
						}
						if (outcome.AchievementToTrigger != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAchievementToTrigger(outcome.AchievementToTrigger);
						}
						if (outcome.Name != null)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetName(outcome.Name);
						}
						if (outcome.NormalizedPosition != 0f)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNormalizedPosition(outcome.NormalizedPosition);
						}
						if (outcome.Storyboard != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetStoryboard(outcome.Storyboard);
						}
						if (outcome.OutfitType != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetOutfitType(outcome.OutfitType);
						}
						if (outcome.SpecificOutfit != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetSpecificOutfit(outcome.SpecificOutfit);
						}
						if (outcome.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetLimitedCharacterCreatorAccess(outcome.LimitedCharacterCreatorAccess);
						}
						if (outcome.Value != 0)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetValue(outcome.Value);
						}
						if (outcome.CalendarEvent != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCalendarEvent(outcome.CalendarEvent);
						}
						if (outcome.Goal != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetGoal(outcome.Goal);
						}
						if (outcome.Letter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetLetter(outcome.Letter);
						}
						if (outcome.Aura != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAura(outcome.Aura);
						}
						if (outcome.AlsoUpdateInteraction)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAlsoUpdateInteraction(outcome.AlsoUpdateInteraction);
						}
						if (outcome.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetItemPlacementSlotsTypeGUID(outcome.ItemPlacementSlotsTypeGUID);
						}
						if (outcome.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome.PageToOpen != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetPageToOpen(outcome.PageToOpen);
						}
						if (outcome.AudioContainer != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetAudioContainer(outcome.AudioContainer);
						}
						if (outcome.TownAutonomyRule != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetTownAutonomyRule(outcome.TownAutonomyRule);
						}
						if (outcome.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetNotificationOnUserSelectedCharacter(outcome.NotificationOnUserSelectedCharacter);
						}
						if (outcome.DropOnFloor)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetDropOnFloor(outcome.DropOnFloor);
						}
						if (outcome.FastTravelMethod != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetFastTravelMethod(outcome.FastTravelMethod);
						}
						if (outcome.LotTypeToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetLotTypeToZoom(outcome.LotTypeToZoom);
						}
						if (outcome.CompanyLotToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCompanyLotToZoom(outcome.CompanyLotToZoom);
						}
						if (outcome.LotGUIDToZoom != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetLotGUIDToZoom(outcome.LotGUIDToZoom);
						}
						if (outcome.CameraShakeProfile != 0L)
						{
							Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID4)
								.SetCameraShakeProfile(outcome.CameraShakeProfile);
						}
					}
				}
				if (storyboardElement.PlayerView != null)
				{
					_ = storyboardElement.PlayerView.CameraPosition;
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).PlayerView.SetCameraPosition(storyboardElement.PlayerView.CameraPosition);
					_ = storyboardElement.PlayerView.CameraRotation;
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).PlayerView.SetCameraRotation(storyboardElement.PlayerView.CameraRotation);
					if (storyboardElement.PlayerView.CameraDistance != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).PlayerView.SetCameraDistance(storyboardElement.PlayerView.CameraDistance);
					}
					if (storyboardElement.PlayerView.CameraXAngleRatio != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).PlayerView.SetCameraXAngleRatio(storyboardElement.PlayerView.CameraXAngleRatio);
					}
					if (storyboardElement.PlayerView.CurrentSelectedFloorLayer != 0)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).PlayerView.SetCurrentSelectedFloorLayer(storyboardElement.PlayerView.CurrentSelectedFloorLayer);
					}
					if (storyboardElement.PlayerView.LockCamera)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).PlayerView.SetLockCamera(storyboardElement.PlayerView.LockCamera);
					}
				}
				if (storyboardElement.Fog != null)
				{
					if (storyboardElement.Fog.FogIntensity != 0f)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Fog.SetFogIntensity(storyboardElement.Fog.FogIntensity);
					}
					if (storyboardElement.Fog.OverrideFogColor)
					{
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Fog.SetOverrideFogColor(storyboardElement.Fog.OverrideFogColor);
					}
					_ = storyboardElement.Fog.FogColor;
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).StoryboardElements_GetArrayElement(i, gUID).Fog.SetFogColor(storyboardElement.Fog.FogColor);
				}
			}
		}
		if (item.LoopType != StoryboardLoopType.DoNotLoop)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetLoopType(item.LoopType);
		}
		if (item.TimeSpeed != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetTimeSpeed(item.TimeSpeed);
		}
		if (item.PlaybackSpeed != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetPlaybackSpeed(item.PlaybackSpeed);
		}
		if (item.ResetCharacterPositionWhenStoryboardEnds)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetResetCharacterPositionWhenStoryboardEnds(item.ResetCharacterPositionWhenStoryboardEnds);
		}
		if (item.ResetCharacterPositionWhenNotExplicitelySet)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetResetCharacterPositionWhenNotExplicitelySet(item.ResetCharacterPositionWhenNotExplicitelySet);
		}
		if (item.DoNotAnimateAndPositionCharactersOfOwnHousehold)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetDoNotAnimateAndPositionCharactersOfOwnHousehold(item.DoNotAnimateAndPositionCharactersOfOwnHousehold);
		}
		if (item.SnapToOtherElements)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetSnapToOtherElements(item.SnapToOtherElements);
		}
		if (item.SnapToTimeInterval)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetSnapToTimeInterval(item.SnapToTimeInterval);
		}
		if (item.SnapTimeInterval != 0f)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetSnapTimeInterval(item.SnapTimeInterval);
		}
		if (item.HidesUIWhenPlaying)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetHidesUIWhenPlaying(item.HidesUIWhenPlaying);
		}
		if (item.BlocksPlayerActionsWhenPlaying)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetBlocksPlayerActionsWhenPlaying(item.BlocksPlayerActionsWhenPlaying);
		}
	}
}
