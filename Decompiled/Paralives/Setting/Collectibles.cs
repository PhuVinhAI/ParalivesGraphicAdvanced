using UnityEngine;

namespace Setting;

public class Collectibles : SettingBase
{
	public CollectibleCollection[] AllCollectibleCollections;

	[Header("Museum donations")]
	public MuseumDonationReward[] MuseumDonationRewards;

	[Header("Community bundle donations")]
	public CommunityBundle[] CommunityBundles;

	public CommunityBundleGroup[] CommunityBundleGroups;

	[Tooltip("If enabled, items with a CommunityBundle component will show an edition tool to change their linked community bundle")]
	public bool ShowEditionTool;

	[Header("Non-item collectibles")]
	public CollectibleCategory[] Categories;

	public CollectibleElement[] AllCollectibleElements;

	[Header("Notifications")]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong ItemFoundInsideChestNotification;

	public CollectibleCollection GetCollectibleCollectionByGUID(ulong collectionGUID)
	{
		CollectibleCollection[] allCollectibleCollections = AllCollectibleCollections;
		foreach (CollectibleCollection collectibleCollection in allCollectibleCollections)
		{
			if (collectibleCollection.GUID == collectionGUID)
			{
				return collectibleCollection;
			}
		}
		return null;
	}

	public CollectibleCategory GetCategoryByGUID(ulong categoryGUID)
	{
		CollectibleCategory[] categories = Categories;
		foreach (CollectibleCategory collectibleCategory in categories)
		{
			if (collectibleCategory.GUID == categoryGUID)
			{
				return collectibleCategory;
			}
		}
		return null;
	}

	public CollectibleElement GetCollectibleElementByGUID(ulong elementGUID)
	{
		CollectibleElement[] allCollectibleElements = AllCollectibleElements;
		foreach (CollectibleElement collectibleElement in allCollectibleElements)
		{
			if (collectibleElement.GUID == elementGUID)
			{
				return collectibleElement;
			}
		}
		return null;
	}

	public CommunityBundleGroup GetCommunityBundleGroupByGUID(ulong bundleGroupGUID)
	{
		CommunityBundleGroup[] communityBundleGroups = CommunityBundleGroups;
		foreach (CommunityBundleGroup communityBundleGroup in communityBundleGroups)
		{
			if (communityBundleGroup.GUID == bundleGroupGUID)
			{
				return communityBundleGroup;
			}
		}
		return null;
	}

	public CommunityBundle GetCommunityBundleByGUID(ulong bundleGUID)
	{
		CommunityBundle[] communityBundles = CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (communityBundle.GUID == bundleGUID)
			{
				return communityBundle;
			}
		}
		return null;
	}
}
