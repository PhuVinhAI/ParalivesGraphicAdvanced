using System;
using Setting;

public class DonationsManager
{
	private static readonly Lazy<DonationsManager> lazy = new Lazy<DonationsManager>(() => new DonationsManager());

	public static DonationsManager Instance => lazy.Value;

	public bool ShowCollectibleItems { get; set; }

	public int CHEAT_DONATIONS { get; set; } = -1;

	private DonationsManager()
	{
	}

	public int GetNumberOfMuseumDonations()
	{
		if (CHEAT_DONATIONS != -1)
		{
			return CHEAT_DONATIONS;
		}
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return 0;
		}
		return SavedGameManager.Instance.CurrentSavedGame.Data.MuseumDonationData.Count;
	}

	public bool IsItemDonatedToMuseum(ulong itemGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		foreach (AssetSavedGameMuseumDonationData museumDonationDatum in SavedGameManager.Instance.CurrentSavedGame.Data.MuseumDonationData)
		{
			if (museumDonationDatum.ItemGUID == itemGUID)
			{
				return true;
			}
		}
		return false;
	}

	public void DonateItemToMuseum(ulong itemGUID, ulong characterGUID)
	{
		if (SavedGameManager.Instance.HasLoadedSavedGame && !IsItemDonatedToMuseum(itemGUID))
		{
			SavedGameManager.Instance.CurrentSavedGame.Data.MuseumDonationData.Add(new AssetSavedGameMuseumDonationData
			{
				DonationTimestamp = ParaTime.TotalMinutes,
				ItemGUID = itemGUID,
				DonatorGUID = characterGUID
			});
			RefreshCollectibleItems();
		}
	}

	public bool HasReceivedMuseumDonationReward(ulong donationRewardGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		foreach (ulong item in SavedGameManager.Instance.CurrentSavedGame.Data.MuseumRewardsClaimed)
		{
			if (item == donationRewardGUID)
			{
				return true;
			}
		}
		return false;
	}

	public void ReceiveMuseumDonationReward(ulong donationRewardGUID)
	{
		if (SavedGameManager.Instance.HasLoadedSavedGame && !HasReceivedMuseumDonationReward(donationRewardGUID))
		{
			SavedGameManager.Instance.CurrentSavedGame.Data.MuseumRewardsClaimed.Add(donationRewardGUID);
		}
	}

	public void ToggleShowCollectibleItems()
	{
		ShowCollectibleItems = !ShowCollectibleItems;
		RefreshCollectibleItems();
	}

	public int GetNumberOfMuseumDonations(ulong byCharacterGUID = 0uL)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return 0;
		}
		AssetSavedGameData data = SavedGameManager.Instance.CurrentSavedGame.Data;
		int num = 0;
		foreach (AssetSavedGameMuseumDonationData museumDonationDatum in data.MuseumDonationData)
		{
			if (byCharacterGUID == 0L || museumDonationDatum.DonatorGUID == byCharacterGUID)
			{
				num++;
			}
		}
		return num;
	}

	public int GetNumberOfCommunityBundleDonationsByCharacter(ulong characterGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return 0;
		}
		AssetSavedGameData data = SavedGameManager.Instance.CurrentSavedGame.Data;
		int num = 0;
		foreach (AssetSavedGameMuseumDonationData communityCenterDonation in data.CommunityCenterDonations)
		{
			if (communityCenterDonation.DonatorGUID == characterGUID)
			{
				num++;
			}
		}
		return num;
	}

	public void RefreshCollectibleItems()
	{
		foreach (VisibilityBasedOnItemWasDonatedToMuseum museumItem in ItemManager.Instance.MuseumItems)
		{
			if (!(museumItem == null))
			{
				museumItem.RefreshVisibility(0uL);
			}
		}
	}

	public bool IsItemInCommunityBundle(ulong itemGUID, ulong skinGUID, int price)
	{
		CommunityBundle[] communityBundles = Settings.Get<Collectibles>().CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (communityBundle.CommunityBundleItems == null)
			{
				continue;
			}
			CommunityBundleItem[] communityBundleItems = communityBundle.CommunityBundleItems;
			for (int j = 0; j < communityBundleItems.Length; j++)
			{
				if (communityBundleItems[j].ItemMeetsRequirements(itemGUID, skinGUID, price))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsItemCurrentlyOfferableInCommunityBundleGroup(ulong itemGUID, ulong skinGUID, ulong bundleGroupGUID, int price)
	{
		CommunityBundle[] communityBundles = Settings.Get<Collectibles>().CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (communityBundle.BundleGroup != bundleGroupGUID || communityBundle.CommunityBundleItems == null || !communityBundle.IsUnlocked() || IsBundleCompleted(communityBundle.GUID, 0uL))
			{
				continue;
			}
			CommunityBundleItem[] communityBundleItems = communityBundle.CommunityBundleItems;
			for (int j = 0; j < communityBundleItems.Length; j++)
			{
				if (communityBundleItems[j].ItemMeetsRequirements(itemGUID, skinGUID, price))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool WasItemOfferedToBundle(ulong itemGUID, ulong skinGUID, int price)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		CommunityBundle[] communityBundles = Settings.Get<Collectibles>().CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (communityBundle.CommunityBundleItems == null || IsBundleCompleted(communityBundle.GUID, 0uL))
			{
				continue;
			}
			CommunityBundleItem[] communityBundleItems = communityBundle.CommunityBundleItems;
			foreach (CommunityBundleItem communityBundleItem in communityBundleItems)
			{
				if (communityBundleItem.ItemMeetsRequirements(itemGUID, skinGUID, price))
				{
					return WasItemDonatedToCommunityCenterDonations(communityBundleItem.GUID, 0uL);
				}
			}
		}
		return false;
	}

	public bool WasItemOfferedToBundle(ulong bundleItemGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		return WasItemDonatedToCommunityCenterDonations(bundleItemGUID, 0uL);
	}

	public bool WasItemDonatedToCommunityCenterDonations(ulong itemGUID, ulong byCharacter = 0uL)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		foreach (AssetSavedGameMuseumDonationData communityCenterDonation in SavedGameManager.Instance.CurrentSavedGame.Data.CommunityCenterDonations)
		{
			if (communityCenterDonation.ItemGUID == itemGUID && (byCharacter == 0L || byCharacter == communityCenterDonation.DonatorGUID))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsBundleCompleted(ulong communityBundleGUID, ulong byCharacter = 0uL)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		CommunityBundle communityBundleByGUID = Settings.Get<Collectibles>().GetCommunityBundleByGUID(communityBundleGUID);
		if (communityBundleByGUID == null)
		{
			return false;
		}
		if (communityBundleByGUID.CommunityBundleItems == null)
		{
			return true;
		}
		CommunityBundleItem[] communityBundleItems = communityBundleByGUID.CommunityBundleItems;
		foreach (CommunityBundleItem communityBundleItem in communityBundleItems)
		{
			if (!WasItemDonatedToCommunityCenterDonations(communityBundleItem.GUID, byCharacter))
			{
				return false;
			}
		}
		return true;
	}

	public bool HasReceivedCommunityCenterDonationReward(ulong donationRewardGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		foreach (ulong item in SavedGameManager.Instance.CurrentSavedGame.Data.CommunityCenterRewardsClaimed)
		{
			if (item == donationRewardGUID)
			{
				return true;
			}
		}
		return false;
	}

	public void ReceiveCommunityCenterDonationReward(ulong donationRewardGUID)
	{
		if (SavedGameManager.Instance.HasLoadedSavedGame && !HasReceivedCommunityCenterDonationReward(donationRewardGUID))
		{
			SavedGameManager.Instance.CurrentSavedGame.Data.CommunityCenterRewardsClaimed.Add(donationRewardGUID);
		}
	}

	public void OfferItemToCommunityBundles(ulong itemGUID, ulong skinGUID, ulong bundleGroupGUID, int price, ulong characterGUID)
	{
		CommunityBundle[] communityBundles = Settings.Get<Collectibles>().CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (communityBundle.BundleGroup != bundleGroupGUID || !communityBundle.IsUnlocked() || IsBundleCompleted(communityBundle.GUID, 0uL))
			{
				continue;
			}
			CommunityBundleItem[] communityBundleItems = communityBundle.CommunityBundleItems;
			foreach (CommunityBundleItem communityBundleItem in communityBundleItems)
			{
				if (communityBundleItem.ItemMeetsRequirements(itemGUID, skinGUID, price))
				{
					SavedGameManager.Instance.CurrentSavedGame.Data.CommunityCenterDonations.Add(new AssetSavedGameMuseumDonationData
					{
						ItemGUID = communityBundleItem.GUID,
						DonationTimestamp = ParaTime.TotalMinutes,
						DonatorGUID = characterGUID
					});
					return;
				}
			}
		}
	}
}
