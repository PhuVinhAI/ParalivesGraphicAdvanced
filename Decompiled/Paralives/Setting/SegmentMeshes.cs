using UnityEngine;

namespace Setting;

public class SegmentMeshes : SettingBase
{
	public float LotPerimeterThickness = 0.033f;

	[Header("Mesh Profiles")]
	public SegmentMeshProfile[] MeshProfiles;

	[Header("Sepcific profiles")]
	[SettingItemReference(typeof(SegmentMeshes), "MeshProfiles", true)]
	public ulong RoadProfile;

	[SettingItemReference(typeof(SegmentMeshes), "MeshProfiles", true)]
	public ulong LotPerimeterProfile;

	public SegmentMeshProfile GetSegmentMeshProfileByGUID(ulong guid)
	{
		SegmentMeshProfile[] meshProfiles = MeshProfiles;
		foreach (SegmentMeshProfile segmentMeshProfile in meshProfiles)
		{
			if (segmentMeshProfile.GUID == guid)
			{
				return segmentMeshProfile;
			}
		}
		return null;
	}
}
