using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SpecialLot
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Lot)]
	public ulong AssetLot;

	public bool SaveSpecialLot;

	[Header("Storyboards")]
	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public UlongAndGuid[] StoryboardsToStart;

	[Header("Character Edition")]
	public bool OverridesEditInPlace;

	[VisibilityBasedOnBoolField("OverridesEditInPlace", true)]
	public Vector3 CharacterEditionPositionOffset;

	[VisibilityBasedOnBoolField("OverridesEditInPlace", true)]
	public float CharacterEditionAngle;

	[VisibilityBasedOnBoolField("OverridesEditInPlace", true)]
	public float CharacterLookAtAngle;

	public bool IgnoreTimePauseWhenEditingCharacter;

	[Header("Camera Movement")]
	public float LookTargetHeight;

	[Header("Audio")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioContainer;

	[Header("Debug")]
	[InspectorColor("#6CBDBD")]
	public Action ActionSpawn;
}
