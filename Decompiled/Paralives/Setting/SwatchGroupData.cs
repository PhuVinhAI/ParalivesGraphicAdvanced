namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SwatchGroupData
{
	[AlwaysHidden]
	public ulong GUID;

	[Tooltip("The swatch group you want to use this specialized color wheel")]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	[Tooltip("The color indexes in the swatch, used if you want to specify specific indexes that will use this specialized color wheel, leave empty if you want all colors to use the color wheel")]
	public IntAndGuid[] ColorIndexes;

	public bool HasIndex(int colorIndex)
	{
		if (ColorIndexes == null || ColorIndexes.Length == 0)
		{
			return true;
		}
		IntAndGuid[] colorIndexes = ColorIndexes;
		for (int i = 0; i < colorIndexes.Length; i++)
		{
			if (colorIndexes[i] == colorIndex)
			{
				return true;
			}
		}
		return false;
	}
}
