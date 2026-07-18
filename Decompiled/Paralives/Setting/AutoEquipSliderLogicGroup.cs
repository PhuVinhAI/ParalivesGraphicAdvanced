namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AutoEquipSliderLogicGroup
{
	[AlwaysHidden]
	public ulong GUID;

	[Tooltip("A slider logic is true if the slider is within the ranged configured")]
	public AutoEquipSliderLogic[] AutoEquipBasedOnSlider;

	[Tooltip("A delta slider logic is true if Slider2 - Slider1 meets the treshold operation for the given 'delta treshold' value")]
	public AutoEquipSliderDeltaLogic[] AutoEquipBasedOnDeltaSlider;
}
