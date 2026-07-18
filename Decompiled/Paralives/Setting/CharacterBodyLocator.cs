using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CharacterBodyLocator
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModel;

	public string BoneName;

	public Vector3 PositionOffset;

	public Vector3 RotationOffset;

	public bool IsSelfLocator;

	public bool UsesDeformations;

	[VisibilityBasedOnBoolField("UsesDeformations", true)]
	public Vector2 UVCoordinates;

	[Header("Bed Deformation")]
	public bool AppliesDeformation;

	[NonSerialized]
	[Header("Test the locator")]
	[InspectorColor("#6CBDBD")]
	public Action SpawnItemAtLocator;

	public bool ViewThisLocator;

	public bool OverrideWidgetColor;

	[VisibilityBasedOnBoolField("OverrideWidgetColor", true)]
	public Color WidgetColor;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;
}
