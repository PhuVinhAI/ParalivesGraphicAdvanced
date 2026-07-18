using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EmotionsTutorialManager : MonoBehaviour
{
	public bool IsInTutorial;

	public static EmotionsTutorialManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	public void StartTutorial()
	{
		IsInTutorial = true;
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		ulong[] array = new ulong[currentHousehold.Data.Characters.Count + 1];
		for (int i = 0; i < currentHousehold.Data.Characters.Count; i++)
		{
			ulong characterGUID = (array[i] = currentHousehold.Data.Characters[i]);
			CharacterManager.Instance.GetCharacterByGUID(characterGUID).Data.AnimationContainerNotTiedToAnAction = null;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.IsPartOfTutorialHousehold)
			{
				character.Data.IsUnselectable = false;
				array[currentHousehold.Data.Characters.Count] = character.GUID;
			}
		}
		foreach (SocialPlacementUnit item in SocialClusterManager.GetPositionsForCharactersByRuleAroundPoint(array, Settings.Get<NewGame>().NewHouseholdPositionInTutorial, 0uL, Settings.Get<SocialClusters>().GetPositionForCharactersRule).CharacterPlacement)
		{
			CharacterManager.Instance.GetCharacterByGUID(item.CharacterGUID).Data.Position = item.Position;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
		hybridPlayer.HybridCamera.FreeCamera.LookTarget.position = new Vector3(1002.15f, -998.5f, -0.61f);
		hybridPlayer.HybridCamera.FreeCamera.LookTarget.localEulerAngles = new Vector3(0f, 29f, 0f);
		hybridPlayer.HybridCamera.FreeCamera.Distance = 5.8f;
		hybridPlayer.HybridCamera.FreeCamera.TargetDistance = 5.8f;
		hybridPlayer.HybridCamera.FreeCamera.XAngleRatio = 0.75f;
		hybridPlayer.Player.SetLayerInLot(0uL, 0);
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
		ulong characterGUID2 = 0uL;
		foreach (ulong item2 in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(item2);
			if (list.Contains(currentLifeStageOfCharacter.GUID))
			{
				characterGUID2 = item2;
				break;
			}
		}
		CharacterManager.Instance.SelectCharacter(characterGUID2, 0);
		PlayerManager.Instance.Players[0].CanChangeSelectionIntro = false;
		NewGame newGame = Settings.Get<NewGame>();
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID2);
		characterByGUID.Data.StatusEffectSaveData.Clear();
		StatusEffectManager.Instance.AddStatusEffectToCharacter(characterByGUID, newGame.EmotionTutorialStatusEffect, new AddStatusEffectData
		{
			OverrideDuration = 60f,
			BrainLogic = newGame.EmotionTutorialFakeBrainLogic
		});
		UlongAndGuid[] emotionTutorialWants = newGame.EmotionTutorialWants;
		foreach (UlongAndGuid ulongAndGuid in emotionTutorialWants)
		{
			WantsManager.Instance.AddOfferedWant(characterByGUID, ulongAndGuid, 0uL, newGame.WantTutorialFakeBrainLogic, newGame.EmotionTutorialWantEmotion, 0uL, 0uL, 0uL, 0uL, 0uL);
		}
	}

	public void StopTutorial()
	{
		if (IsInTutorial)
		{
			IsInTutorial = false;
			WantsTutorialManager.Instance.StartTutorial();
		}
	}
}
