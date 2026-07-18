namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationRiggingConstraints
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(AnimationProceduralConstraints), "AllConstraintGroups", true)]
	public ulong ConstraintGroupGUID;

	public AnimationRiggingConstraintWeight[] WeightsToApply;

	public LocatorTagOverride[] OverrideLocators;
}
