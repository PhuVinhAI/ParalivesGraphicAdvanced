namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AutoRecoloringRule
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public UlongAndGuid[] BaseSwatchGroups;

	public AutoColorIndexRule ColorRuleType = AutoColorIndexRule.Specific;

	[VisibilityBasedOnEnumField("ColorRuleType", 4, false, false)]
	public int BaseColorID;

	public AutoRecoloringRuleTarget[] Targets;
}
