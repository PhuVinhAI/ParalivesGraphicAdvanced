using UnityEngine;

namespace Setting;

public class LiveModeAudio
{
	[Header("Interaction menu")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInteractionMenuOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInteractionMenuSubmenuOpen;

	[Header("Interaction queue")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioStartDragInInteractionQueue;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEndDragInInteractionQueue;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCancelInteractionQueue;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInteractionQueueAdd;

	[Header("Together cards")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsBarMaxed;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsMenuOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsVariant;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsPicked;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsPickedButNowNeedsToSelectTarget;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsTargetPicked;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsWheelSpinSmall;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsWheelSpinBig;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsWheelSuccess;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsWheelFail;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsOutcomeSuccess;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTogetherCardsOutcomeFail;

	[Header("Occupations")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationUpgradeMenuOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationUpgradeRank;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationUpgradePerk;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationUpgradeInstantBonus;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationUpgradeCantAddNoEmptySlot;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationUpgradePerkDelete;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationScheduleChange;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationQuitPopup;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationQuitPopupConfirm;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationNotificationDayEnded;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationNotificationGotStrike;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOccupationNotificationGotFired;

	[Header("Needs")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioNeedDecayToWarning;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioNeedDecayToCritical;

	[Header("Wants")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantOfferMenuOpened;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantAdded;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantCantAdd;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantDelete;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantPin;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantUnpin;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantComplete;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWantFail;

	[Header("Personality upgrade")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityUpgradeReady;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityUpgradePopupOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityUpgradePopupClose;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityUpgradePicked;

	[Header("Storytellers")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioStorytellerConfirmSelection;

	public AudioEffectDuckChannel[] ChannelsToDuckWhileSelectingStoryteller;

	[Header("Story cards")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioStoryCardsMenuOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioStoryCardsPackOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioStoryCardsPicked;

	[Header("Inventory")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryMenuOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryMenuClose;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryCollectGiftReward;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryDonateToMuseum;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryDonateToBundle;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryCollectBundleReward;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryCollectMuseumReward;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventorySell;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioInventoryPlace;

	[Header("Menus")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMenuTabsOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMenuTabsClose;

	[Header("Feed")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedNewspaperOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedNewspaperClose;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedNewspaperSwitch;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedMailOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedMailClose;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedMailSwitch;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedMailStamp;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFeedMailSettleBill;

	[Header("Goals")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioGoalsClaimRewards;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioGoalsCompleteObjective;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioGoalsAcceptRequest;

	[Header("Map View")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMapViewLotPurchase;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMapViewLotSell;
}
