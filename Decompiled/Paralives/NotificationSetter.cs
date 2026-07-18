using System;
using Setting;
using UnityEngine;

public class NotificationSetter : SetterAdHoc
{
	public ActionSetter ActionTestNotification
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionTestNotification", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public NotificationSetter Reset()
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

	public void SetSubtitle(ulong subtitle)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Subtitle", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(subtitle);
	}

	public void SetDisplayType(NotificationDisplayType displayType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayType", typeof(NotificationDisplayType), -1, 0uL));
		Setter.SetFieldValue(displayType);
	}

	public void SetOverridesColors(bool overridesColors)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverridesColors", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overridesColors);
	}

	public void SetTitleColor(Color titleColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TitleColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(titleColor);
	}

	public void SetSubitleColor(Color subitleColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SubitleColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(subitleColor);
	}

	public void SetOverrideDefaultNotificationAudio(bool overrideDefaultNotificationAudio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideDefaultNotificationAudio", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideDefaultNotificationAudio);
	}

	public void SetAudioToPlay(ulong audioToPlay)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioToPlay", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioToPlay);
	}

	public void SetCanBeCombined(bool canBeCombined)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanBeCombined", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canBeCombined);
	}

	public void SetCombinedTitleOverride(ulong combinedTitleOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CombinedTitleOverride", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(combinedTitleOverride);
	}

	public void SetCombinedSubtitleOverride(ulong combinedSubtitleOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CombinedSubtitleOverride", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(combinedSubtitleOverride);
	}

	public void SetCustomLocalizationParameterOrder(bool customLocalizationParameterOrder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomLocalizationParameterOrder", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(customLocalizationParameterOrder);
	}

	public NotificationLocalizationParameterSetter LocalizationParametersOrder_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LocalizationParametersOrder", typeof(NotificationLocalizationParameter[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LocalizationParametersOrder", typeof(NotificationLocalizationParameter), index, guid));
		return new NotificationLocalizationParameterSetter
		{
			Setter = Setter
		};
	}

	public void LocalizationParametersOrder_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LocalizationParametersOrder", typeof(NotificationLocalizationParameter[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void LocalizationParametersOrder_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LocalizationParametersOrder", typeof(NotificationLocalizationParameter[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
