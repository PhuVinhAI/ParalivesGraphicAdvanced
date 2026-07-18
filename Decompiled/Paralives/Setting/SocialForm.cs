using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SocialForm
{
	public ulong GUID;

	public string DisplayName;

	[Header("Radius")]
	public bool UseAnimationForRadius;

	[VisibilityBasedOnBoolField("UseAnimationForRadius", false)]
	public float Radius;

	[VisibilityBasedOnBoolField("UseAnimationForRadius", false)]
	[Min(0f)]
	public float RadiusIncreasePerGroupMember;

	[Header("Generation Method")]
	public SocialClusterPositionGenerators.PointGenerationMethod FormGenerationMethod;

	[Min(0f)]
	[VisibilityBasedOnEnumField("FormGenerationMethod", 1, false, false)]
	public int CirclePointAmount;
}
