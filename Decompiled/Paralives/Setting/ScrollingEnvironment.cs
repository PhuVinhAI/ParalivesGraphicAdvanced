using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class ScrollingEnvironment : SettingBase
{
	public ScrollingEnvironmentUnit[] AllScrollingEnvironment;

	public ScrollingEnvironmentSquence[] ScrollingEnvironmentSquences;

	public ItemSpawnGroup[] ItemSpawnGroups;

	public float WidthToCover;

	public float ScrollingSpeed;

	public Vector3 SpawnPosition;

	public int ItemToSpawnPerFrame = 10;

	public float IntroScrollStart = 100f;

	public ScrollingEnvironmentUnit GetScrollingEnvironmentUnitByGUID(ulong guid)
	{
		ScrollingEnvironmentUnit[] allScrollingEnvironment = AllScrollingEnvironment;
		foreach (ScrollingEnvironmentUnit scrollingEnvironmentUnit in allScrollingEnvironment)
		{
			if (scrollingEnvironmentUnit.GUID == guid)
			{
				return scrollingEnvironmentUnit;
			}
		}
		return null;
	}

	public ScrollingEnvironmentSquence GetScrollingEnvironmentSquenceByGUID(ulong guid)
	{
		ScrollingEnvironmentSquence[] scrollingEnvironmentSquences = ScrollingEnvironmentSquences;
		foreach (ScrollingEnvironmentSquence scrollingEnvironmentSquence in scrollingEnvironmentSquences)
		{
			if (scrollingEnvironmentSquence.GUID == guid)
			{
				return scrollingEnvironmentSquence;
			}
		}
		return null;
	}

	public ItemSpawnGroup GetItemSpawnGroupByGUID(ulong guid)
	{
		ItemSpawnGroup[] itemSpawnGroups = ItemSpawnGroups;
		foreach (ItemSpawnGroup itemSpawnGroup in itemSpawnGroups)
		{
			if (itemSpawnGroup.GUID == guid)
			{
				return itemSpawnGroup;
			}
		}
		return null;
	}
}
