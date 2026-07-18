namespace Setting;

[ArrayItemNameBasedOnBrainLogicLine]
[ClassGUID("GUID", "DisplayName", "")]
public class BrainLogicLine
{
	public ulong GUID;

	public BrainLogicType LogicType;

	[VisibilityBasedOnEnumField("LogicType", new int[] { 1, 5 }, false, false)]
	public ContextRequirement[] ContextRequirement;

	[VisibilityBasedOnEnumField("LogicType", new int[] { 1, 5 }, false, false)]
	public ConditionEvaluation ContextRequirementEvaluation;

	[VisibilityBasedOnEnumField("LogicType", 0, false, false)]
	public Outcome Outcome;

	[VisibilityBasedOnEnumField("LogicType", 6, false, false)]
	public PickSeedType SeedType;

	[VisibilityBasedOnEnumField("LogicType", 6, false, false)]
	public int PickAmount = 1;

	[AlwaysHidden]
	public int Indentation;
}
