using Unity.Mathematics;

namespace Setting;

public class ParaMultiPositionConstraint : AnimationConstraintBase
{
	public string ConstrainedBoneName;

	public bool3 ConstrainedAxes;

	public ConstraintLocator[] SourceObjects;

	public bool MaintainPositionOffset;

	public float3 Offset;
}
