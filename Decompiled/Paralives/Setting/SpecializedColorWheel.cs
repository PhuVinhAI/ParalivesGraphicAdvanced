namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SpecializedColorWheel
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("A list of swatch group rules to decide which ones will use this specialized color wheel")]
	public SwatchGroupData[] SwatchGroups;

	[Tooltip("The SpecializedColors that are part of this color wheel. Specify 4 colors for each that will be shown and")]
	public SpecializedColor[] SpecializedColors;

	public bool MatchesTagsAndColorIndex(Swatch swatch, int colorIndex)
	{
		SwatchGroupData[] swatchGroups = SwatchGroups;
		foreach (SwatchGroupData swatchGroupData in swatchGroups)
		{
			if (swatchGroupData.HasIndex(colorIndex) && swatchGroupData.SwatchGroup == swatch.SwatchGroup)
			{
				return true;
			}
		}
		return false;
	}
}
