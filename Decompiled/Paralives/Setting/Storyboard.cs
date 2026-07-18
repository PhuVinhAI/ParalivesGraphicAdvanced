using System;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
[ClassGUID("GUID", "DisplayName", "")]
public class Storyboard
{
	public ulong GUID;

	public string DisplayName;

	[GenerateDuplicationAPI("AllStoryboards")]
	public StoryboardElement[] StoryboardElements;

	[Header("Time")]
	public StoryboardLoopType LoopType;

	[Tooltip("The speed of time that will be applied while this storyboard plays.")]
	public float TimeSpeed = 1f;

	[Tooltip("The speed at which the storyboard will play. 1 by default. If set to 2, the storyboard will play twice as fast.")]
	public float PlaybackSpeed = 1f;

	[Header("Position of characters")]
	public bool ResetCharacterPositionWhenStoryboardEnds = true;

	public bool ResetCharacterPositionWhenNotExplicitelySet;

	public bool DoNotAnimateAndPositionCharactersOfOwnHousehold;

	[Header("Snapping")]
	public bool SnapToOtherElements = true;

	public bool SnapToTimeInterval;

	[VisibilityBasedOnBoolField("SnapToTimeInterval", true)]
	public float SnapTimeInterval = 0.5f;

	[Header("UI and Input")]
	public bool HidesUIWhenPlaying = true;

	public bool BlocksPlayerActionsWhenPlaying;

	public bool SkippableByPressingEscape;

	[Header("Test")]
	[Tooltip("Play this storyboard")]
	public Action ActionPlayStoryboard;

	[Header("Duplicate")]
	public Action ActionDuplicate;
}
