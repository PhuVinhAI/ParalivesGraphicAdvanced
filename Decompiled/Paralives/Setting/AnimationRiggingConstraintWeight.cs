namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationRiggingConstraintWeight
{
	[AlwaysHidden]
	public ulong GUID;

	public AnimationRiggingConstraintsWeightValueType WeightFunction;

	[VisibilityBasedOnEnumField("WeightFunction", 0, false, false)]
	public float ConstantWeight = 1f;

	[VisibilityBasedOnEnumField("WeightFunction", 1, false, false)]
	public ParaAnimationCurve WeightAnimationCurve;

	public AnimationRiggingConstraintWeightField[] ApplyOnFields;
}
