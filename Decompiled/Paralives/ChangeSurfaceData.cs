using System;
using Setting;

[Serializable]
public class ChangeSurfaceData
{
	[Tooltip("Index of the corresponding to the surface list")]
	public int Index;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong Surface;
}
