using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class RangeLimitersToApply
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(DeformationSliders), "DeformationRangeLimiters", true)]
	public ulong RangeLimiterGUID;

	public float2 RangeLimitsForStartValue = new float2(0f, 1f);

	public float2 RangeLimitsForEndValue = new float2(0f, 1f);
}
