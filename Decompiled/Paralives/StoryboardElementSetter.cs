using System;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;

public class StoryboardElementSetter : SetterAdHoc
{
	public ActionSetter ActionSetStartCameraPositionAndRotation
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionSetStartCameraPositionAndRotation", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionSetEndCameraPositionAndRotation
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionSetEndCameraPositionAndRotation", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardFadeInOutDurationSetter FadeInOut
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FadeInOut", typeof(StoryboardFadeInOutDuration), -1, 0uL));
			return new StoryboardFadeInOutDurationSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaAnimationCurveSetter CustomCurve
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomCurve", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardItemAppearAnimationSetter ItemAppearAnimation
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemAppearAnimation", typeof(StoryboardItemAppearAnimation), -1, 0uL));
			return new StoryboardItemAppearAnimationSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardDepthOfFieldSetter DepthOfField
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DepthOfField", typeof(StoryboardDepthOfField), -1, 0uL));
			return new StoryboardDepthOfFieldSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardPostProcessingFilterSetter Filter
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Filter", typeof(StoryboardPostProcessingFilter), -1, 0uL));
			return new StoryboardPostProcessingFilterSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardPlayerViewSetter PlayerView
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlayerView", typeof(StoryboardPlayerView), -1, 0uL));
			return new StoryboardPlayerViewSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardFogSetter Fog
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Fog", typeof(StoryboardFog), -1, 0uL));
			return new StoryboardFogSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardElementSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetType(StoryboardElementType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(StoryboardElementType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetTime(float time)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Time", typeof(float), -1, 0uL));
		Setter.SetFieldValue(time);
	}

	public void SetDuration(float duration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Duration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(duration);
	}

	public void SetStartPosition(Vector3 startPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartPosition", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(startPosition);
	}

	public void SetStartRotation(Quaternion startRotation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartRotation", typeof(Quaternion), -1, 0uL));
		Setter.SetFieldValue(startRotation);
	}

	public void SetEndPosition(Vector3 endPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndPosition", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(endPosition);
	}

	public void SetEndRotation(Quaternion endRotation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndRotation", typeof(Quaternion), -1, 0uL));
		Setter.SetFieldValue(endRotation);
	}

	public void SetStartPositionIsRelativeToCharacterOrItemOfGUID(ulong startPositionIsRelativeToCharacterOrItemOfGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartPositionIsRelativeToCharacterOrItemOfGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(startPositionIsRelativeToCharacterOrItemOfGUID);
	}

	public void SetEndPositionIsRelativeToACharacterOrItemOfGUID(ulong endPositionIsRelativeToACharacterOrItemOfGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndPositionIsRelativeToACharacterOrItemOfGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(endPositionIsRelativeToACharacterOrItemOfGUID);
	}

	public void SetTimeSpeed(float timeSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeSpeed);
	}

	public void SetTimeOfDay(float timeOfDay)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeOfDay", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeOfDay);
	}

	public void SetCameraShakeProfile(ulong cameraShakeProfile)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CameraShakeProfile", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(cameraShakeProfile);
	}

	public void SetIsOrthographic(bool isOrthographic)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsOrthographic", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isOrthographic);
	}

	public void SetOrthographicSizeAtStart(float orthographicSizeAtStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OrthographicSizeAtStart", typeof(float), -1, 0uL));
		Setter.SetFieldValue(orthographicSizeAtStart);
	}

	public void SetOrthographicSizeAtEnd(float orthographicSizeAtEnd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OrthographicSizeAtEnd", typeof(float), -1, 0uL));
		Setter.SetFieldValue(orthographicSizeAtEnd);
	}

	public void SetFieldOfViewAtStart(float fieldOfViewAtStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FieldOfViewAtStart", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fieldOfViewAtStart);
	}

	public void SetFieldOfViewAtEnd(float fieldOfViewAtEnd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FieldOfViewAtEnd", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fieldOfViewAtEnd);
	}

	public StoryboardCharacterSetter Characters_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Characters", typeof(StoryboardCharacter[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Characters", typeof(StoryboardCharacter), index, guid));
		return new StoryboardCharacterSetter
		{
			Setter = Setter
		};
	}

	public void Characters_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Characters", typeof(StoryboardCharacter[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Characters_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Characters", typeof(StoryboardCharacter[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetShouldResetPositionIfCharacterIsNotAnimated(bool shouldResetPositionIfCharacterIsNotAnimated)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShouldResetPositionIfCharacterIsNotAnimated", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(shouldResetPositionIfCharacterIsNotAnimated);
	}

	public void SetAnimation(ulong animation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Animation", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animation);
	}

	public void SetAnimationContainer(ulong animationContainer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationContainer", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animationContainer);
	}

	public void SetAnimationFadeInDuration(float animationFadeInDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationFadeInDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(animationFadeInDuration);
	}

	public void SetFreezeAnimationPose(bool freezeAnimationPose)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FreezeAnimationPose", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(freezeAnimationPose);
	}

	public void SetFreezeAnimationPoseNormalizedTime(float freezeAnimationPoseNormalizedTime)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FreezeAnimationPoseNormalizedTime", typeof(float), -1, 0uL));
		Setter.SetFieldValue(freezeAnimationPoseNormalizedTime);
	}

	public void SetInteraction(ulong interaction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Interaction", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interaction);
	}

	public void SetInteractionPosition(Vector3 interactionPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionPosition", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(interactionPosition);
	}

	public void SetInteractionItemInstanceID(int interactionItemInstanceID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionItemInstanceID", typeof(int), -1, 0uL));
		Setter.SetFieldValue(interactionItemInstanceID);
	}

	public void SetCurveType(CurveType curveType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CurveType", typeof(CurveType), -1, 0uL));
		Setter.SetFieldValue(curveType);
	}

	public void SetEasingPreset(AnimationEasing.EaseType easingPreset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EasingPreset", typeof(AnimationEasing.EaseType), -1, 0uL));
		Setter.SetFieldValue(easingPreset);
	}

	public void SetText(string text)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Text", typeof(string), -1, 0uL));
		Setter.SetFieldValue(text);
	}

	public void SetTextColor(Color textColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(textColor);
	}

	public void SetTextSize(float textSize)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextSize", typeof(float), -1, 0uL));
		Setter.SetFieldValue(textSize);
	}

	public void SetTextAlignment(TextAlignmentOptions textAlignment)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextAlignment", typeof(TextAlignmentOptions), -1, 0uL));
		Setter.SetFieldValue(textAlignment);
	}

	public void SetImage(ulong image)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Image", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(image);
	}

	public void SetScale(float scale)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Scale", typeof(float), -1, 0uL));
		Setter.SetFieldValue(scale);
	}

	public void SetOffset(Vector2 offset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Offset", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(offset);
	}

	public void SetAudioContainer(ulong audioContainer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainer", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioContainer);
	}

	public void SetAudioDiegeticTransitionSpatialBlend(float audioDiegeticTransitionSpatialBlend)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioDiegeticTransitionSpatialBlend", typeof(float), -1, 0uL));
		Setter.SetFieldValue(audioDiegeticTransitionSpatialBlend);
	}

	public StoryboardItemSetter Items_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(StoryboardItem[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(StoryboardItem), index, guid));
		return new StoryboardItemSetter
		{
			Setter = Setter
		};
	}

	public void Items_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(StoryboardItem[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Items_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(StoryboardItem[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public OutcomeSetter Outcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void Outcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Outcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
