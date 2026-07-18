using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemResizeSnapProfile
{
	public ulong GUID;

	public string DisplayName;

	public SnapTypes SnapType;

	public FixedSnapTypes FixedSnapType;

	public DynamicPictureAlignments DynamicPictureAlignment;

	public float3 Snap;
}
