using System;
using UnityEngine;

namespace Setting;

[Serializable]
[TranslatedLabel("UIStoryteller_")]
[ClassGUID("GUID", "DisplayName", "")]
public class Storyteller
{
	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	public ulong GUID;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[TranslatedText("Storyteller_", "")]
	public string DisplayName;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[TranslatedText("StorytellerDescription_", "DisplayName")]
	public ulong Description;

	[SettingItemReference(typeof(Storytellers), "StorytellerPortraits", false)]
	public ulong Portrait;

	[Header("Story cards")]
	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[SettingItemReference(typeof(StoryCards), "AllStoryCardHands", true)]
	public UlongAndGuid[] StoryCardHands;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[SettingItemReference(typeof(StoryCards), "AllStoryCardPacks", true)]
	public UlongAndGuid[] BannedPacks;

	[Header("Audio")]
	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWhenStoryCardReady;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWhenClickingOnStoryteller;

	[Header("Time")]
	public bool HouseholdCharactersAge = true;

	public bool NonHouseholdCharactersAge;

	[SettingItemReference(typeof(LifeStages), "AllLifeStageDurations", false)]
	public ulong LifestageDuration;

	[Slider(0.01666f, 10f)]
	[Round(1)]
	public float MinutesPerRealLifeSeconds;

	[Header("Pregnancy")]
	[Minutes(true)]
	public float PregnancyTrimesterDuration = 480f;

	[Minutes(true)]
	public float LaborDuration = 180f;

	[Slider(0f, 100f)]
	[Round(1)]
	public float ChancesToGetPregnantWhenAttempting;

	[Slider(0f, 100f)]
	[Round(1)]
	public float ChancesToHaveTwins = 30f;

	[Slider(0f, 100f)]
	[Round(1)]
	public float ChancesToHaveTriplets = 5f;

	[Header("Careers")]
	[Slider(0f, 100f)]
	[Round(0)]
	public float JobPerformanceThresholdForStrike = 10f;

	public bool AutomaticallyEatAtWork = true;

	public bool AutomaticallyUseToiletAtWork = true;

	public int NumberOfStartingVacationDays = 3;

	public int NumberOfWorkDaysNeededToAccrueAVacationDay = 10;

	[Header("Money")]
	public int StartingFunds;

	[Header("Train Intro")]
	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[AssetInspector(AssetType.Character)]
	public ulong PhysicalPremadeCharacter;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	public ulong PhysicalItem;

	[VisibilityBasedOnRootClass(new Type[] { typeof(Storytellers) })]
	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong StoryboardZoomTrainIntro;
}
