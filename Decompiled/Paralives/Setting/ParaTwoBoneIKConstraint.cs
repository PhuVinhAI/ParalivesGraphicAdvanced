namespace Setting;

public class ParaTwoBoneIKConstraint : AnimationConstraintBase
{
	public string RootBoneName;

	public string MidBoneName;

	public string TipBoneName;

	public ConstraintLocator TargetLocator;

	public ConstraintLocator HintLocator;

	public bool MaintainTargetPositionOffset;

	public bool MaintainTargetRotationOffset;

	[Slider(0f, 1f)]
	[Round(2)]
	public float TargetPositionWeight;

	[Slider(0f, 1f)]
	[Round(2)]
	public float TargetRotationWeight;

	[Slider(0f, 1f)]
	[Round(2)]
	public float HintWeight;
}
