using Setting;
using Unity.Mathematics;

public class ItemPlacementProfile
{
	public bool WithWalls;

	[VisibilityBasedOnBoolField("WithWalls", true)]
	public bool WithOutsideOfWalls;

	[SettingItemReference(typeof(SnappingAndAlignment), "SnapAlignmentLayers", true)]
	public UlongAndGuid[] WithLayers;

	public bool3 AxisPositive;

	public bool3 AxisNegative;

	public bool IsEnabled()
	{
		if (!WithWalls)
		{
			if (WithLayers != null)
			{
				return WithLayers.Length != 0;
			}
			return false;
		}
		return true;
	}
}
