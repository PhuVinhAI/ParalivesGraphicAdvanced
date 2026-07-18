using System.Collections.Generic;
using Setting;
using UnityEngine;

public class NeedsTutorialManager : MonoBehaviour
{
	public NeedsTutorialStep TutorialStep;

	private int _foodFlashingRectangleInstanceID = 7659;

	private int _sandwichInstanceID = 6488;

	private ulong _sandwichCatalogueGUID = 5781988149569135359uL;

	private ItemObjectRoot _foodFlashingRectangle;

	private ItemObjectRoot _sandwich;

	public static NeedsTutorialManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	public void InitSandwich()
	{
		_sandwich = ItemManager.Instance.GetItemByInstanceID(_sandwichInstanceID);
		_sandwich.CatalogueGUID = 0uL;
	}

	public void StartTutorial()
	{
		_foodFlashingRectangle = ItemManager.Instance.GetItemByInstanceID(_foodFlashingRectangleInstanceID);
		ItemManager.Instance.ProcessStateEffectRule(_foodFlashingRectangle, new ItemEffects
		{
			Duration = 0f,
			State = Settings.Get<ItemStates>().ItemIsOn,
			StateEffect = StateRuleEffect.SetValue,
			Value = 0f
		});
		LifeStages lifeStages = Settings.Get<LifeStages>();
		List<ulong> list = new List<ulong>();
		LifeStage[] allLifeStages = lifeStages.AllLifeStages;
		foreach (LifeStage lifeStage in allLifeStages)
		{
			if (lifeStage.RequiredToExitCharacterCreation)
			{
				list.Add(lifeStage.GUID);
			}
		}
		ulong characterGUID = 0uL;
		foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(item);
			if (list.Contains(currentLifeStageOfCharacter.GUID))
			{
				characterGUID = item;
				break;
			}
		}
		CharacterManager.Instance.SelectCharacter(characterGUID, 0, force: true);
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
		NewGame newGame = Settings.Get<NewGame>();
		NeedManager.Instance.SetNeedToValue(newGame.NeedsTutorialNeedToAffect, characterByGUID, newGame.NeedsTutorialNeedValue, force: true);
		TutorialStep = NeedsTutorialStep.NeedDescription;
	}

	public void AdvanceTutorial()
	{
		if (TutorialStep == NeedsTutorialStep.NeedDescription)
		{
			UI.Get<UIClickOnFoodToEatItTutorial>(0).Show();
			ItemManager.Instance.ProcessStateEffectRule(_foodFlashingRectangle, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 1f
			});
			_sandwich.CatalogueGUID = _sandwichCatalogueGUID;
			TutorialStep = NeedsTutorialStep.WaitingToEat;
		}
		else if (TutorialStep == NeedsTutorialStep.WaitingToEat)
		{
			TutorialStep = NeedsTutorialStep.IsEating;
			UI.Get<UIClickOnFoodToEatItTutorial>(0).Hide();
			ItemManager.Instance.ProcessStateEffectRule(_foodFlashingRectangle, new ItemEffects
			{
				Duration = 0f,
				State = Settings.Get<ItemStates>().ItemIsOn,
				StateEffect = StateRuleEffect.SetValue,
				Value = 0f
			});
		}
		else if (TutorialStep == NeedsTutorialStep.IsEating)
		{
			_sandwich.CatalogueGUID = 0uL;
			TutorialStep = NeedsTutorialStep.NeedsToPickStoryteller;
			UI.Get<UIPickStorytellerTutorial>(0).Show();
			PlayerManager.Instance.Players[0].IsInSelectStoryteller = true;
			StoryboardManager.Instance.Play(Settings.Get<Storyboards>().TrainIntroFocusCamStorytellers);
		}
		else if (TutorialStep == NeedsTutorialStep.NeedsToPickStoryteller)
		{
			TutorialStep = NeedsTutorialStep.AfterStoryteller;
		}
	}

	public bool CanClickOnItem(ItemObjectRoot item)
	{
		if (TutorialStep != NeedsTutorialStep.Inactive && TutorialStep != NeedsTutorialStep.NeedsToPickStoryteller)
		{
			return item.InstanceID == _sandwichInstanceID;
		}
		return true;
	}
}
