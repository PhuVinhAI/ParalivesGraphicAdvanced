using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class StoryCards : SettingBase
{
	public bool EnableStoryCards = true;

	[Header("Story cards")]
	public StoryCard[] AllStoryCards;

	public StoryCardHand[] AllStoryCardHands;

	public StoryCardPack[] AllStoryCardPacks;

	public StoryCardRarity[] AllStoryCardRarities;

	[AssetInspector(AssetType.Texture)]
	public ulong StoryCardPage;

	[Header("Conditions to get story cards")]
	[Minutes(false)]
	public float StartOfTimeToGiveDailyStoryCard;

	[Minutes(false)]
	public float EndOfTimeToGiveDailyStoryCard;

	public bool GiveStoryCardAutomaticallyAfterTimePeriod;

	public ContextRequirement[] RequirementsToGetDailyStoryCards;

	[Tooltip("Characters must meet this requirement to be offered storycards or be impacted by them")]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong GlobalRequirements;

	[Header("Notifications")]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong StoryCardNotificationWhenAsleep;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong StoryCardNotificationWhen5am;

	[Header("Other settings")]
	[Minutes(true)]
	public float StoryCardRequirementConsiderationPeriodInMinutes;

	[Header("Tutorial")]
	[SettingItemReference(typeof(StoryCards), "AllStoryCardHands", true)]
	public ulong ForcedFirstStorycardHand;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	[SettingItemReference(typeof(StoryCards), "AllStoryCards", true)]
	public ulong ForceStoryCard;

	public StoryCard GetStoryCardByGUID(ulong guid)
	{
		StoryCard[] allStoryCards = AllStoryCards;
		foreach (StoryCard storyCard in allStoryCards)
		{
			if (storyCard.GUID == guid)
			{
				return storyCard;
			}
		}
		return null;
	}

	public StoryCardHand GetStoryCardHandByGUID(ulong guid)
	{
		StoryCardHand[] allStoryCardHands = AllStoryCardHands;
		foreach (StoryCardHand storyCardHand in allStoryCardHands)
		{
			if (storyCardHand.GUID == guid)
			{
				return storyCardHand;
			}
		}
		return null;
	}

	public StoryCardPack GetStoryCardPackByGUID(ulong guid)
	{
		StoryCardPack[] allStoryCardPacks = AllStoryCardPacks;
		foreach (StoryCardPack storyCardPack in allStoryCardPacks)
		{
			if (storyCardPack.GUID == guid)
			{
				return storyCardPack;
			}
		}
		return null;
	}

	public StoryCardRarity GetStoryCardRarityByGUID(ulong guid)
	{
		StoryCardRarity[] allStoryCardRarities = AllStoryCardRarities;
		foreach (StoryCardRarity storyCardRarity in allStoryCardRarities)
		{
			if (storyCardRarity.GUID == guid)
			{
				return storyCardRarity;
			}
		}
		return null;
	}
}
