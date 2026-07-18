using System;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class OccupiedHours
{
	[AlwaysHidden]
	public ulong GUID;

	[Minutes(false)]
	public float StartTime;

	[Tooltip("Leave empty for infinite duration - Not recommended")]
	[Minutes(true)]
	public float Duration;

	public bool IsDefault;
}
