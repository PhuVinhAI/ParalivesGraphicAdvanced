using System;
using Setting;
using UnityEngine;

public class StatusEffectSetter : SetterAdHoc
{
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

	public ActionSetter ActionInjectToSelectedCharacter
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionInjectToSelectedCharacter", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public StatusEffectSetter Reset()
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

	public void SetDescription(ulong description)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Description", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(description);
	}

	public void SetHasSpecificDuration(bool hasSpecificDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasSpecificDuration", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasSpecificDuration);
	}

	public void SetDurationInMinutes(float durationInMinutes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DurationInMinutes", typeof(float), -1, 0uL));
		Setter.SetFieldValue(durationInMinutes);
	}

	public void SetUsesTogetherCardInterval(bool usesTogetherCardInterval)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsesTogetherCardInterval", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(usesTogetherCardInterval);
	}

	public void SetEmotionDisplay(EmotionDisplays emotionDisplay)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmotionDisplay", typeof(EmotionDisplays), -1, 0uL));
		Setter.SetFieldValue(emotionDisplay);
	}

	public void SetIcon(ulong icon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Icon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(icon);
	}

	public void SetBackgroundColor(Color backgroundColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BackgroundColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(backgroundColor);
	}

	public void SetIsShownAsMainEmotion(bool isShownAsMainEmotion)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsShownAsMainEmotion", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isShownAsMainEmotion);
	}

	public StatusEffectEffectSetter Effects_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Effects", typeof(StatusEffectEffect[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Effects", typeof(StatusEffectEffect), index, guid));
		return new StatusEffectEffectSetter
		{
			Setter = Setter
		};
	}

	public void Effects_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Effects", typeof(StatusEffectEffect[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Effects_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Effects", typeof(StatusEffectEffect[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetStackable(bool stackable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Stackable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(stackable);
	}
}
