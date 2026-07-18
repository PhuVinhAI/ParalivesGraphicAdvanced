using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AutoRecoloringRuleTarget
{
	[AlwaysHidden]
	public ulong GUID;

	public AutoColorIndexRule ColorRuleType = AutoColorIndexRule.Specific;

	[VisibilityBasedOnEnumField("ColorRuleType", 4, false, false)]
	public int AffectedColorID;

	[Tooltip("First value affects the base color's H, second value affects S, third value V")]
	public float3 HSVChange;
}
