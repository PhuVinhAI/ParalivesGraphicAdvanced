using Unity.Mathematics;

namespace Setting;

public class ParaMultiAimConstraint : AnimationConstraintBase
{
	public string ConstrainedBoneName;

	public ParaAxis AimAxis = ParaAxis.Z;

	public ParaAxis UpAxis = ParaAxis.Y;

	[Tooltip("If WorldUpType is None, will ignore WorldUpAxis and WorldUpObject")]
	public ParaWorldUpType WorldUpType;

	public ParaAxis WorldUpAxis = ParaAxis.Y;

	public string WorldUpObject;

	public ConstraintLocator[] SourceObjects;

	public ConstraintLocator TargetLocator;

	[Slider(0f, 1f)]
	[Round(2)]
	public float SourceObjectWeight = 1f;

	public bool MaintainRotationOffset;

	public float3 Offset = float3.zero;

	public bool3 ConstrainedAxes = new bool3(x: true, y: true, z: true);

	[Slider(-180f, 180f)]
	public int MinLimit = -180;

	[Slider(-180f, 180f)]
	public int MaxLimit = 180;
}
