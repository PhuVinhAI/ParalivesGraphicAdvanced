namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ConstraintObject
{
	public ulong GUID;

	public string DisplayName;

	public ConstraintObject[] Children;

	public ConstraintType Type;

	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	public ParaTwoBoneIKConstraint TwoBoneIKConstraint;

	[VisibilityBasedOnEnumField("Type", 2, false, false)]
	public ParaExtractTransformConstraint ExtractTransformConstraint;

	[VisibilityBasedOnEnumField("Type", 3, false, false)]
	public ParaMultiPositionConstraint MultiPositionConstraint;

	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	public ParaChainIKConstraint ChainIKConstraint;

	[VisibilityBasedOnEnumField("Type", 5, false, false)]
	public ParaMultiAimConstraint MultiAimConstraint;
}
