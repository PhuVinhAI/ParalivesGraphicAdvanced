using System;
using Paralives.UIAnimations;
using TMPro;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StoryboardElement
{
	public ulong GUID;

	public string DisplayName;

	public StoryboardElementType Type;

	public float Time;

	[VisibilityBasedOnEnumField("Type", new int[] { 0, 1, 20, 21, 52, 31, 30 }, false, false)]
	public float Duration = 1f;

	[Header("Camera")]
	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[Tooltip("Set start camera position")]
	public Action ActionSetStartCameraPositionAndRotation;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[Tooltip("Set end camera position")]
	public Action ActionSetEndCameraPositionAndRotation;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public Vector3 StartPosition;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public Quaternion StartRotation = Quaternion.identity;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public Vector3 EndPosition;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public Quaternion EndRotation = Quaternion.identity;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public ulong StartPositionIsRelativeToCharacterOrItemOfGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public ulong EndPositionIsRelativeToACharacterOrItemOfGUID;

	[Header("Fade in/out")]
	[VisibilityBasedOnEnumField("Type", new int[] { 0, 52 }, false, false)]
	public StoryboardFadeInOutDuration FadeInOut;

	[Header("Time Speed")]
	[VisibilityBasedOnEnumField("Type", new int[] { 31 }, false, false)]
	public float TimeSpeed = 1f;

	[Header("Time of Day")]
	[VisibilityBasedOnEnumField("Type", new int[] { 30 }, false, false)]
	[Minutes(false)]
	public float TimeOfDay;

	[Header("Camera Shake")]
	[VisibilityBasedOnEnumField("Type", new int[] { 1 }, false, false)]
	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfile;

	[Header("Camera Perspective")]
	[VisibilityBasedOnEnumField("Type", new int[] { 2 }, false, false)]
	public bool IsOrthographic;

	[VisibilityBasedOnEnumField("Type", new int[] { 2 }, false, false)]
	[VisibilityBasedOnBoolField("IsOrthographic", true)]
	public float OrthographicSizeAtStart = 5f;

	[VisibilityBasedOnEnumField("Type", new int[] { 2 }, false, false)]
	[VisibilityBasedOnBoolField("IsOrthographic", true)]
	public float OrthographicSizeAtEnd = 5f;

	[VisibilityBasedOnEnumField("Type", new int[] { 2 }, false, false)]
	[VisibilityBasedOnBoolField("IsOrthographic", true, VisibleIfTargetBoolFieldValueIsTrue = false)]
	public float FieldOfViewAtStart = 45f;

	[VisibilityBasedOnEnumField("Type", new int[] { 2 }, false, false)]
	[VisibilityBasedOnBoolField("IsOrthographic", true, VisibleIfTargetBoolFieldValueIsTrue = false)]
	public float FieldOfViewAtEnd = 45f;

	[Header("Characters")]
	[VisibilityBasedOnEnumField("Type", new int[] { 10, 11, 12, 14 }, false, false)]
	public StoryboardCharacter[] Characters;

	[Header("Position of character")]
	[VisibilityBasedOnEnumField("Type", 12, false, false)]
	public bool ShouldResetPositionIfCharacterIsNotAnimated;

	[Header("Character Animations")]
	[VisibilityBasedOnEnumField("Type", 11, false, false)]
	[AssetInspector(AssetType.Animation)]
	public ulong Animation;

	[VisibilityBasedOnEnumField("Type", 11, false, false)]
	[SettingItemReference(typeof(Animations), "AllAnimations", true)]
	public ulong AnimationContainer;

	[VisibilityBasedOnEnumField("Type", 11, false, false)]
	public float AnimationFadeInDuration;

	[VisibilityBasedOnEnumField("Type", 11, false, false)]
	public bool FreezeAnimationPose;

	[VisibilityBasedOnEnumField("Type", 11, false, false)]
	[VisibilityBasedOnBoolField("FreezeAnimationPose", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float FreezeAnimationPoseNormalizedTime = 0.5f;

	[Header("Character Interactions")]
	[VisibilityBasedOnEnumField("Type", 10, false, false)]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong Interaction;

	[VisibilityBasedOnEnumField("Type", 10, false, false)]
	public Vector3 InteractionPosition;

	[VisibilityBasedOnEnumField("Type", 10, false, false)]
	public int InteractionItemInstanceID;

	[Header("Curve from start to end values")]
	[VisibilityBasedOnEnumField("Type", new int[] { 0, 2 }, false, false)]
	public CurveType CurveType;

	[VisibilityBasedOnEnumField("CurveType", 1, false, false)]
	public AnimationEasing.EaseType EasingPreset;

	[VisibilityBasedOnEnumField("CurveType", 2, false, false)]
	public ParaAnimationCurve CustomCurve;

	[Header("Text")]
	[VisibilityBasedOnEnumField("Type", 20, false, false)]
	[TranslatedText("Storyboards_", "")]
	public string Text;

	[VisibilityBasedOnEnumField("Type", 20, false, false)]
	public Color TextColor = Color.white;

	[VisibilityBasedOnEnumField("Type", 20, false, false)]
	public float TextSize = 42f;

	[VisibilityBasedOnEnumField("Type", 20, false, false)]
	public TextAlignmentOptions TextAlignment = TextAlignmentOptions.Center;

	[Header("Image")]
	[VisibilityBasedOnEnumField("Type", 21, false, false)]
	[AssetInspector(AssetType.Texture)]
	public ulong Image;

	[VisibilityBasedOnEnumField("Type", 21, false, false)]
	public float Scale = 1f;

	[VisibilityBasedOnEnumField("Type", 21, false, false)]
	public Vector2 Offset;

	[Header("Audio")]
	[VisibilityBasedOnEnumField("Type", 60, false, false)]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioContainer;

	[VisibilityBasedOnEnumField("Type", 61, false, false)]
	public float AudioDiegeticTransitionSpatialBlend;

	[Header("Items")]
	[VisibilityBasedOnEnumField("Type", new int[] { 40, 41, 42 }, false, false)]
	public StoryboardItem[] Items;

	[VisibilityBasedOnEnumField("Type", 42, false, false)]
	public StoryboardItemAppearAnimation ItemAppearAnimation;

	[Header("Depth of field")]
	[VisibilityBasedOnEnumField("Type", 51, false, false)]
	public StoryboardDepthOfField DepthOfField;

	[Header("Post processing filter")]
	[VisibilityBasedOnEnumField("Type", 50, false, false)]
	public StoryboardPostProcessingFilter Filter;

	[Header("Outcomes")]
	[VisibilityBasedOnEnumField("Type", new int[] { 101, 14 }, false, false)]
	public Outcome[] Outcomes;

	[Header("Player view")]
	[VisibilityBasedOnEnumField("Type", 3, false, false)]
	public StoryboardPlayerView PlayerView;

	[Header("Fog")]
	[VisibilityBasedOnEnumField("Type", 53, false, false)]
	public StoryboardFog Fog;

	[Header("Duplicate")]
	public Action ActionDuplicate;
}
