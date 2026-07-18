using System;
using UnityEngine;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class ArcConstraint
{
	[AlwaysHidden]
	public ulong GUID;

	[Range(0f, 360f)]
	[Tooltip("The angle offset of the center of the arc. The higher the value, the more the arc is offset to the right. The lower the value, the more the arc is offset to the left. A value of 0 means that the arc is centered.")]
	public float AngleOffset;

	[Range(0f, 360f)]
	[Tooltip("The angle of the arc. The higher the value, the wider the arc. The lower the value, the narrower the arc. A value of 360 means that the arc is a full circle. A value of 180 means that the arc is a half circle.")]
	public float ArcAngle = 360f;

	[Min(0f)]
	[Tooltip("Increase in arc angle for each group member. The higher the value, the more the arc angle increases. The lower the value, the less the arc angle increases. A value of 0 means that the arc angle will not change.")]
	public float ArcIncreasePerGroupMember;

	[Header("Scoring")]
	[Tooltip("The score of the distance between the target and the position.")]
	public GaussianParameters DistanceScore = new GaussianParameters
	{
		Amplitude = 0f,
		Mean = 0f,
		Width = 0f
	};

	[Tooltip("The score of the angle between the target's facing direction ( plus Angle Offset ) and the position.")]
	public GaussianParameters AngleScore = new GaussianParameters
	{
		Amplitude = 0f,
		Mean = 0f,
		Width = 0f
	};
}
