using UnityEngine;

namespace Setting;

public class NewGame : SettingBase
{
	[Header("Save files")]
	[AssetInspector(AssetType.SavedGame)]
	public ulong DefaultNewGameGUID;

	[AssetInspector(AssetType.SavedGame)]
	public ulong DefaultSimpleGameGUID;

	[AssetInspector(AssetType.SavedGame)]
	public ulong DefaultTownGUID;

	[Header("Town Default Settings")]
	[Minutes(true)]
	public float StartingTime;

	[SettingItemReference(typeof(CharacterOutfits), "OutfitTypes", true)]
	public ulong OutfitTypeToChangeEveryoneIntoWhenConvertingSave;

	[Header("Intro tutorial")]
	public bool EnableTutorial = true;

	[VisibilityBasedOnBoolField("EnableTutorial", true)]
	public Outcome[] OnStartTutorialOutcomes;

	[VisibilityBasedOnBoolField("EnableTutorial", true)]
	[SettingItemReference(typeof(SpecialLots), "Lots", true)]
	public ulong SpecialLotToSpawnInTutorial;

	[VisibilityBasedOnBoolField("EnableTutorial", true)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemToCreateNewHouseholdInTutorial;

	[VisibilityBasedOnBoolField("EnableTutorial", true)]
	public Vector3 NewHouseholdPositionInTutorial;

	[VisibilityBasedOnBoolField("EnableTutorial", true)]
	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong StoryBoardToPlayWhenIntroSelectHousehold;

	[VisibilityBasedOnBoolField("EnableTutorial", true)]
	[Minutes(true)]
	public float IntroTutorialStartingTime;

	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ulong EmotionTutorialStatusEffect;

	[SettingItemReference(typeof(Wants), "AllWants", true)]
	public UlongAndGuid[] EmotionTutorialWants;

	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public ulong EmotionTutorialWantEmotion;

	[SettingItemReference(typeof(BrainLogic), "BrainTriggersAndLogics", true)]
	public ulong EmotionTutorialFakeBrainLogic;

	[SettingItemReference(typeof(BrainLogic), "BrainTriggersAndLogics", true)]
	public ulong WantTutorialFakeBrainLogic;

	[SettingItemReference(typeof(Needs), "AllNeeds", true)]
	public ulong NeedsTutorialNeedToAffect;

	public float NeedsTutorialNeedValue;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	public bool PauseOnIntroStart;

	[Tooltip("If checked, the game will not load the town when starting the tutorial")]
	[Dangerous(true, 0f)]
	public bool OnlyLoadTrainIntro;

	[Dangerous(true, 0f)]
	public bool PrintSavingSteps;

	[Dangerous(true, 0f)]
	public bool SkipCameraTutorial;
}
