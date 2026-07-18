namespace Setting;

public class ParaChainIKConstraint : AnimationConstraintBase
{
	public string TipBoneName;

	public string RootBoneName;

	public ConstraintLocator TargetLocator;

	public bool MaintainTargetPositionOffset;

	public bool MaintainTargetRotationOffset;

	[Slider(0f, 1f)]
	[Round(2)]
	public float ChainPositionWeight = 1f;

	[Slider(0f, 1f)]
	[Round(2)]
	public float TipRotationWeight = 1f;

	[Slider(1f, 50f)]
	public int MaxIterations = 15;

	[Slider(0f, 0.01f)]
	public float Tolerance = 0.001f;
}
