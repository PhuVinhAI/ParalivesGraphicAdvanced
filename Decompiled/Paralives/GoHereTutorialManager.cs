using System;
using Setting;

public class GoHereTutorialManager
{
	private enum TutorialStep
	{
		None,
		FirstWagon,
		SecondWagon,
		SecondWagonStoryBoard,
		ThirdWagon
	}

	private static readonly Lazy<GoHereTutorialManager> lazy = new Lazy<GoHereTutorialManager>(() => new GoHereTutorialManager());

	private const int _firstItem = 4761;

	private const int _secondItem = 5858;

	private const int _thirdItem = 5859;

	private TutorialStep _currentStep;

	public static GoHereTutorialManager Instance => lazy.Value;

	public void StartTutorial()
	{
		_currentStep = TutorialStep.None;
		SetItems();
	}

	public void NextTutorialStep()
	{
		_currentStep++;
		SetItems();
	}

	public void SetItems()
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(4761);
		ItemObjectRoot itemByInstanceID2 = ItemManager.Instance.GetItemByInstanceID(5858);
		ItemObjectRoot itemByInstanceID3 = ItemManager.Instance.GetItemByInstanceID(5859);
		switch (_currentStep)
		{
		case TutorialStep.None:
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 0f
			});
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID2, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 0f
			});
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID3, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 0f
			});
			UI.Get<UIGoHereTutorial>(0).Hide();
			break;
		case TutorialStep.FirstWagon:
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 1f
			});
			UI.Get<UIGoHereTutorial>(0).Show();
			break;
		case TutorialStep.SecondWagon:
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 0f
			});
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID2, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 1f
			});
			if (Settings.Get<Storyboards>().TrainIntroWagon2Unlocked != 0L)
			{
				StoryboardManager.Instance.Play(Settings.Get<Storyboards>().TrainIntroWagon2Unlocked);
			}
			break;
		case TutorialStep.SecondWagonStoryBoard:
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID2, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 0f
			});
			IntroSelectHouseholdTutorial();
			UI.Get<UIGoHereTutorial>(0).Hide();
			break;
		case TutorialStep.ThirdWagon:
			ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID3, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 1f
			});
			if (Settings.Get<Storyboards>().TrainIntroWagon3Unlocked != 0L)
			{
				StoryboardManager.Instance.Play(Settings.Get<Storyboards>().TrainIntroWagon3Unlocked);
			}
			UI.Get<UIGoHereTutorial>(0).Show();
			break;
		default:
			if (itemByInstanceID3 != null)
			{
				ItemManager.Instance.ProcessStateEffectRule(itemByInstanceID3, new ItemEffects
				{
					Duration = 0f,
					State = Settings.Get<ItemStates>().ItemIsOn,
					StateEffect = StateRuleEffect.SetValue,
					Value = 0f
				});
			}
			UI.Get<UIGoHereTutorial>(0).Hide();
			break;
		}
	}

	private void IntroSelectHouseholdTutorial()
	{
		Player player = PlayerManager.Instance.Players[0];
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(player.GetSelectedCharacterGUID());
		characterByGUID.Data.IsUnselectable = true;
		SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = 0uL;
		player.IsInSelectHouseholdTutorial = true;
		ulong storyBoardToPlayWhenIntroSelectHousehold = Settings.Get<NewGame>().StoryBoardToPlayWhenIntroSelectHousehold;
		StoryboardManager.Instance.Play(storyBoardToPlayWhenIntroSelectHousehold);
		foreach (AssetCharacterDataInteraction item in characterByGUID.Data.CurrentInteractionsInQueue)
		{
			item.State = AssetCharacterDataInteractionState.ToBeCanceled;
		}
	}
}
