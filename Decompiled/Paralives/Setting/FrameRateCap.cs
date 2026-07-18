using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class FrameRateCap
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("Maximum Frame Refresh. A value of 0 is unlimited frame rate.")]
	[Range(0f, 361f)]
	public int FrameRateCapValue;
}
