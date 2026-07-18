using System;
using UnityEngine;

namespace GameSettings;

[Serializable]
public class UI
{
	[Header("Gamepad Navigation and Selectables")]
	public float NavigationMaxAngle;

	public float NavigationMinMatchingAngleCoeficient;

	public float WrapExtraPositionOffset;
}
