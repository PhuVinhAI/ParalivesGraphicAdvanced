namespace Setting;

public class SpecializedColorWheels : SettingBase
{
	public SpecializedColorWheel[] ColorWheels;

	public SpecializedColorWheel GetColorWheelBySwatchGroupAndColorIndex(Swatch swatch, int colorIndex)
	{
		SpecializedColorWheel[] colorWheels = ColorWheels;
		foreach (SpecializedColorWheel specializedColorWheel in colorWheels)
		{
			if (specializedColorWheel.MatchesTagsAndColorIndex(swatch, colorIndex))
			{
				return specializedColorWheel;
			}
		}
		return null;
	}
}
