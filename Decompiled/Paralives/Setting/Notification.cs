using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Notification
{
	public ulong GUID;

	[TranslatedText("Notification_", "")]
	public string DisplayName;

	[TranslatedText("NotificationSubtitle_", "DisplayName")]
	public ulong Subtitle;

	public NotificationDisplayType DisplayType;

	[VisibilityBasedOnEnumField("DisplayType", 1, false, false)]
	public bool OverridesColors;

	[VisibilityBasedOnBoolField("OverridesColors", true)]
	public Color TitleColor;

	[VisibilityBasedOnBoolField("OverridesColors", true)]
	public Color SubitleColor;

	public bool OverrideDefaultNotificationAudio;

	[VisibilityBasedOnBoolField("OverrideDefaultNotificationAudio", true)]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioToPlay;

	[Tooltip("If multiple instances of the same notification are sent in a short span but for different characters, they can be combined into one notification. In that case, different localization strings can be used to include the name of all the characters, for instance.")]
	public bool CanBeCombined;

	[VisibilityBasedOnBoolField("CanBeCombined", true)]
	[TranslatedText("NotificationTitleB_", "DisplayName")]
	public ulong CombinedTitleOverride;

	[VisibilityBasedOnBoolField("CanBeCombined", true)]
	[TranslatedText("NotificationSubtitleB_", "DisplayName")]
	public ulong CombinedSubtitleOverride;

	public bool CustomLocalizationParameterOrder;

	[VisibilityBasedOnBoolField("CustomLocalizationParameterOrder", true)]
	public NotificationLocalizationParameter[] LocalizationParametersOrder;

	[Header("Test")]
	public Action ActionTestNotification;
}
