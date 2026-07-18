using System;

[Serializable]
public class SaveDataCharacterSlider
{
	public ulong SliderGUID;

	public float SliderValue;

	public float LastSliderValue { get; set; } = -1f;

	public float LastDynamicValue { get; set; } = -1f;
}
