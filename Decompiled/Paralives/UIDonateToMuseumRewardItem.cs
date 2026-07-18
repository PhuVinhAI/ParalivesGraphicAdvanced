using Paralives.UIAnimations;
using Setting;
using UnityEngine;

public class UIDonateToMuseumRewardItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public GameObject AvailableReward;

	public GameObject UnavailableReward;

	public UIGiftItem GiftItem;

	public Paralives.UIAnimations.AnimationUnit AnimationGiftReadyToClaim;

	public TooltipOpenerSimple RewardTooltip;

	private bool _lastWasRewardAvailableAndUnclaimed;

	public void Init(MuseumDonationReward rewardItem)
	{
		bool flag = DonationsManager.Instance.GetNumberOfMuseumDonations() >= rewardItem.NumberOfDonationsRequired;
		bool flag2 = false;
		if (!flag)
		{
			AvailableReward.SetActive(value: false);
			UnavailableReward.SetActive(value: true);
		}
		else
		{
			AvailableReward.SetActive(value: true);
			UnavailableReward.SetActive(value: false);
			flag2 = DonationsManager.Instance.HasReceivedMuseumDonationReward(rewardItem.GUID);
			if (rewardItem.ItemRewarded != 0L)
			{
				GiftItem.InitItem(rewardItem.ItemRewarded, flag2, rewardItem.GUID);
			}
			else
			{
				GiftItem.InitMoney(rewardItem.MoneyAmountRewarded, flag2, rewardItem.GUID);
			}
			GiftItem.OnUIGiftItemOpened += ClaimGiftItem;
		}
		RewardTooltip.enabled = !flag;
		RewardTooltip.SetTranslationParameters(rewardItem.NumberOfDonationsRequired.ToString());
		if (flag && !flag2 && !_lastWasRewardAvailableAndUnclaimed)
		{
			AnimationGiftReadyToClaim.Play();
		}
		_lastWasRewardAvailableAndUnclaimed = flag && !flag2;
	}

	public void ClaimGiftItem(ulong guid)
	{
		DonationsManager.Instance.ReceiveMuseumDonationReward(guid);
	}
}
