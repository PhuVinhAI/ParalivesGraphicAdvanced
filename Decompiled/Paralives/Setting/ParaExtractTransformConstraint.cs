using Unity.Mathematics;

namespace Setting;

public class ParaExtractTransformConstraint : AnimationConstraintBase
{
	public string BoneName;

	[Tooltip("(Optional) Offset is computed between the reference position on the body (to account for height) and the current target on the item")]
	public ConstraintLocator OffsetReferenceBodyTarget;

	public ConstraintLocator OffsetCurrentTarget;

	public float3 Position { get; set; }

	public float3 Rotation { get; set; }
}
