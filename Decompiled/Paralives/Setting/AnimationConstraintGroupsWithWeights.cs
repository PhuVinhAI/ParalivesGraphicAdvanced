namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationConstraintGroupsWithWeights
{
	[AlwaysHidden]
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(AnimationProceduralConstraints), "AllConstraintGroups", true)]
	public ulong ConstraintGroupGUID;

	public AnimationRiggingConstraintWeight[] WeightsToApply;

	public LocatorTagOverride[] OverrideLocators;
}
