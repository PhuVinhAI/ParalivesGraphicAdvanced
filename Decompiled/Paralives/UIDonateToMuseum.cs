using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIDonateToMuseum : UIWindow
{
	[Header("References")]
	public UIList UIListRewardCountMarkers;

	public UIList UIListRewardItems;

	public TextMeshProUGUI LabelTotalDonationCount;

	public Paralives.UIAnimations.AnimationUnit AnimationLabelTotalDonationCountChanged;

	public Transform ProgressBarDonation;

	public Image ProgressBarDonationImage;

	public RectTransform RectTransformContent;

	public ScrollRect Scroll;

	public GameObject DonateButton;

	private int _lastDonationCount = -1;

	private int _scrolled;

	protected override void OnShow()
	{
		_scrolled = 0;
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		Collectibles collectibles = Settings.Get<Collectibles>();
		Items items = Settings.Get<Items>();
		int numberOfMuseumDonations = DonationsManager.Instance.GetNumberOfMuseumDonations();
		int numberOfCollectionItems = items.GetNumberOfCollectionItems();
		if (numberOfMuseumDonations != _lastDonationCount)
		{
			LabelTotalDonationCount.text = numberOfMuseumDonations.ToString();
			_lastDonationCount = numberOfMuseumDonations;
		}
		int num = 5;
		int num2 = 0;
		int num3 = Mathf.CeilToInt((float)numberOfCollectionItems / (float)num);
		for (int i = 0; i < num3; i++)
		{
			UIListRewardCountMarkers.GetItemAtIndex<UIDonateToMuseumRewardCountMarkerItem>(num2++).Init((i + 1) * num);
		}
		UIListRewardCountMarkers.DeactivateAndPoolAllItemsAtIndexAndAfter(num2);
		int index = 0;
		MuseumDonationReward[] museumDonationRewards = collectibles.MuseumDonationRewards;
		foreach (MuseumDonationReward museumDonationReward in museumDonationRewards)
		{
			UIDonateToMuseumRewardItem itemAtIndex = UIListRewardItems.GetItemAtIndex<UIDonateToMuseumRewardItem>(index++);
			itemAtIndex.Init(museumDonationReward);
			itemAtIndex.RectTransform.anchoredPosition = new Vector3(0f, RectTransformContent.sizeDelta.y * 0.5f - 1f * (float)museumDonationReward.NumberOfDonationsRequired * UIListRewardCountMarkers.GetItemAtIndex<UIDonateToMuseumRewardCountMarkerItem>(0).RectTransform.sizeDelta.y / (float)num);
		}
		UIListRewardItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		ProgressBarDonation.SetAsLastSibling();
		float b = (float)numberOfMuseumDonations / ((float)num2 * (float)num);
		ProgressBarDonationImage.fillAmount = Mathf.Lerp(ProgressBarDonationImage.fillAmount, b, Time.unscaledDeltaTime * 5f);
		if (_scrolled < 2)
		{
			_scrolled++;
			Scroll.verticalNormalizedPosition = 1f - (float)numberOfMuseumDonations / (float)numberOfCollectionItems;
		}
		int num4 = 0;
		foreach (UIBuildModeItem currentItem in UI.Get<UIInventory>(base.PlayerOwnerIndex).ListItems.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				num4++;
			}
		}
		DonateButton.SetActive(num4 > 0);
	}

	public void ClickedDonate()
	{
		UIInventory uIInventory = UI.Get<UIInventory>(base.PlayerOwnerIndex);
		bool flag = false;
		foreach (UIBuildModeItem currentItem in uIInventory.ListItems.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				CatalogueItem itemData = currentItem.ItemData;
				if (!DonationsManager.Instance.IsItemDonatedToMuseum(itemData.GUID))
				{
					DonationsManager.Instance.DonateItemToMuseum(itemData.GUID, base.PlayerOwner.Player.GetSelectedCharacterGUID());
					InventoryManager.Instance.RemoveFromInventory(currentItem.InventoryItem);
					flag = true;
				}
			}
		}
		uIInventory.ListItems.DeselectAllItems();
		uIInventory.RefreshInventoryItems = true;
		if (flag)
		{
			AnimationLabelTotalDonationCountChanged.Play();
			Settings.Get<Audio>().LiveMode.AudioInventoryDonateToMuseum.Play();
		}
	}

	public void CloseClicked()
	{
		UI.Get<UIInventory>(base.PlayerOwnerIndex).Hide();
		Hide();
	}

	public override void Back()
	{
		UIInventory uIInventory = UI.Get<UIInventory>(base.PlayerOwnerIndex);
		if (uIInventory.IsVisible)
		{
			uIInventory.Back();
		}
		Hide();
	}
}
