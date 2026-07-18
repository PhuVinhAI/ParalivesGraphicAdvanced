using Setting;
using UnityEngine;

public class UIDonateToCommunityBundleItem : UIListItemBase
{
	[Header("References")]
	public TranslatedText TranslatedTextBundleName;

	[Header("Locked")]
	public GameObject Locked;

	public TranslatedText LockedDescription;

	[Header("Unlocked")]
	public GameObject Unlocked;

	public GameObject BundlesContainer;

	[Header("Items Bundle")]
	public GameObject ItemsBundleContainer;

	public UIList ItemsBundleList;

	[Header("Money Bundle")]
	public GameObject MoneyBundleContainer;

	public ParaButton MoneyBundleButton;

	public TranslatedText MoneyBundleButtonLabel;

	public GameObject MoneyBundleCompleted;

	[Header("Reward")]
	public GameObject RewardAlone;

	public RectTransform RewardRectTransform;

	public GameObject AvailableReward;

	public GameObject UnavailableReward;

	public UIGiftItem GiftItem;

	public TooltipOpenerSimple RewardTooltip;

	private UIDonateToCommunityBundle _ui;

	public void Init(CommunityBundle communityBundle, UIDonateToCommunityBundle ui)
	{
		_ui = ui;
		TranslatedTextBundleName.Key = "CommunityBundle_" + communityBundle.DisplayName;
		bool flag = communityBundle.IsUnlocked();
		Locked.SetActive(!flag);
		Unlocked.SetActive(flag);
		if (!flag)
		{
			LockedDescription.Key = "BundleUnlockConditions_" + communityBundle.DescriptionOfUnlockConditions;
			return;
		}
		if (communityBundle.CommunityBundleItems == null || communityBundle.CommunityBundleItems.Length == 0)
		{
			BundlesContainer.SetActive(value: false);
			RewardAlone.SetActive(value: true);
		}
		else
		{
			BundlesContainer.SetActive(value: true);
			RewardAlone.SetActive(value: false);
			bool flag2 = communityBundle.CommunityBundleItems.Length == 1 && communityBundle.CommunityBundleItems[0].MoneyAmountToDonate > 0;
			ItemsBundleContainer.SetActive(!flag2);
			MoneyBundleContainer.SetActive(flag2);
			if (flag2)
			{
				CommunityBundleItem item = communityBundle.CommunityBundleItems[0];
				int amount = item.MoneyAmountToDonate;
				bool flag3 = DonationsManager.Instance.WasItemOfferedToBundle(item.GUID);
				MoneyBundleButton.Interactable = MoneyManager.Instance.CanPurchase(amount) && !flag3;
				MoneyBundleButton.ButtonClick.RemoveAllListeners();
				MoneyBundleButton.ButtonClick.AddListener(delegate
				{
					OfferMoney(amount, item.GUID);
				});
				MoneyBundleButtonLabel.SetParameters(amount.ToString());
				MoneyBundleButtonLabel.Text.color = (MoneyManager.Instance.CanPurchase(amount) ? Color.white : Color.red);
				MoneyBundleCompleted.SetActive(flag3);
			}
			else
			{
				int index = 0;
				CommunityBundleItem[] communityBundleItems = communityBundle.CommunityBundleItems;
				foreach (CommunityBundleItem communityBundleItem in communityBundleItems)
				{
					if (communityBundleItem.MoneyAmountToDonate > 0)
					{
						Debug.LogError("Bundle " + communityBundle.DisplayName + " has money AND item requests mixed together (or multiple money requests), this will not work");
					}
					UIBuildModeItem itemAtIndex = ItemsBundleList.GetItemAtIndex<UIBuildModeItem>(index++);
					if (_ui.RefreshAllBundles)
					{
						itemAtIndex.InitCommunityBundleBundleItem(communityBundleItem.ItemToDonate, communityBundleItem.ItemSkin, communityBundleItem.ItemHasSellValueRequirement, communityBundleItem.SellValueRequirement, communityBundleItem.SellValueRule, DonationsManager.Instance.WasItemOfferedToBundle(communityBundleItem.GUID));
					}
				}
				ItemsBundleList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			}
		}
		bool flag4 = DonationsManager.Instance.IsBundleCompleted(communityBundle.GUID, 0uL);
		bool flag5 = false;
		if (!flag4)
		{
			AvailableReward.SetActive(value: false);
			UnavailableReward.SetActive(value: true);
		}
		else
		{
			AvailableReward.SetActive(value: true);
			UnavailableReward.SetActive(value: false);
			flag5 = DonationsManager.Instance.HasReceivedCommunityCenterDonationReward(communityBundle.GUID);
			if (communityBundle.ItemRewarded != 0L)
			{
				GiftItem.InitItem(communityBundle.ItemRewarded, flag5, communityBundle.GUID);
			}
			else
			{
				GiftItem.InitMoney(communityBundle.MoneyAmountRewarded, flag5, communityBundle.GUID);
			}
			GiftItem.OnUIGiftItemOpened += ClaimGiftItem;
		}
		RewardTooltip.enabled = !flag4;
	}

	public void ClaimGiftItem(ulong guid)
	{
		DonationsManager.Instance.ReceiveCommunityCenterDonationReward(guid);
	}

	public override void OnDeactivateForPool()
	{
		ItemsBundleList.DeactivateAndPoolAllItems();
	}

	public void OfferMoney(int amount, ulong itemGUID)
	{
		if (!MoneyManager.Instance.CanPurchase(amount))
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughMoney"));
			return;
		}
		Settings.Get<Audio>().LiveMode.AudioInventoryDonateToBundle.Play();
		MoneyManager.Instance.ChangeMoney(-amount, 0, "OfferMoney", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\UIDonateToCommunityBundleItem.cs", 137);
		SavedGameManager.Instance.CurrentSavedGame.Data.CommunityCenterDonations.Add(new AssetSavedGameMuseumDonationData
		{
			ItemGUID = itemGUID,
			DonationTimestamp = ParaTime.TotalMinutes,
			DonatorGUID = _ui.PlayerOwner.Player.GetSelectedCharacterGUID()
		});
		_ui.RefreshAllBundles = true;
	}
}
