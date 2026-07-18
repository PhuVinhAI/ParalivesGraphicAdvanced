using System;

namespace GameSettings;

[Serializable]
public class ConstraintData
{
	public ConstraintType Type;

	public string BoneName;

	public float Weight;

	public float LimitX;

	public float LimitY;

	public bool MaintainRotationOffset;

	public CustomAimAxis AimAxis;
}
