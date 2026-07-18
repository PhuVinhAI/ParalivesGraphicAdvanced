using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TogetherCardCategory
{
	public ulong GUID;

	public string DisplayName;

	public Color BackgroundColor;

	public Color TextColor;

	public TogetherCardLimitPerCharacter LimitPerCharacter;

	[VisibilityBasedOnEnumField("LimitPerCharacter", new int[] { 1, 2 }, false, false)]
	public int LimitValue;

	public int MaximumPerGroup = -1;

	[Header("Character conversation")]
	[SettingItemReference(typeof(Together), "ConversationTags", true)]
	public ulong ConversationTag;

	[SettingItemReference(typeof(Together), "ConversationTags", true)]
	public ulong ConversationTagIfFailed;

	[Header("Audio")]
	public bool OverrideDefaultCardPickedAudio;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	[VisibilityBasedOnBoolField("OverrideDefaultCardPickedAudio", true)]
	public ulong CardPickedAudio;
}
