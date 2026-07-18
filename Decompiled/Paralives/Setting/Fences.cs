namespace Setting;

[GenerateSettingAPI]
public class Fences : SettingBase
{
	public FenceData[] AllFences;

	public FenceData GetFenceByGUID(ulong fenceGUID)
	{
		for (int i = 0; i < AllFences.Length; i++)
		{
			if (AllFences[i].GUID == fenceGUID)
			{
				return AllFences[i];
			}
		}
		return null;
	}

	public (FenceData fence, int index) GetFenceAndIndexByGUID(ulong GUID)
	{
		for (int i = 0; i < AllFences.Length; i++)
		{
			if (AllFences[i].GUID == GUID)
			{
				return (fence: AllFences[i], index: i);
			}
		}
		return (fence: null, index: -1);
	}
}
