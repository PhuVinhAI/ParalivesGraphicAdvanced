using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Setting;
using UnityEngine;

public class SavedGameManager : MonoBehaviour
{
	public float AutoSaveTimer;

	private List<string> _savesToDelete = new List<string>();

	public ulong CurrentSavedGameGUID { get; set; }

	public AssetSavedGame CurrentSavedGame => (AssetSavedGame)AssetManager.Instance.GetAsset(CurrentSavedGameGUID);

	public bool HasLoadedSavedGame => CurrentSavedGameGUID != 0;

	public static SavedGameManager Instance { get; private set; }

	public List<ulong> VisitedLots => CurrentSavedGame.Data.VisitedLots;

	public bool IsGameLoaded => GameLoadingManager.State == State.Game;

	private void Awake()
	{
		Instance = this;
	}

	public bool HasAtLeastOneSavedGame()
	{
		return AssetManager.Instance.GetAssetOfTypeInPackage<AssetSavedGame>(ModManager.Instance.MySavedGamesMod.GUID) != null;
	}

	public ulong LoadNewGame(ulong newGameGUID, bool createSaveFile = true, bool showTutorial = false, Action onGameLoaded = null, Action onError = null)
	{
		AssetSavedGame assetSavedGame = (AssetSavedGame)AssetManager.Instance.GetAsset(newGameGUID);
		string filePath = assetSavedGame.FilePath;
		string destinationPath = ModManager.Instance.MySavedGamesMod.FilePath + "/" + assetSavedGame.FileName;
		AssetSavedGame assetSavedGame2 = null;
		try
		{
			assetSavedGame2 = (AssetSavedGame)AssetManager.Instance.CopyAssetPackage(filePath, destinationPath, ModManager.Instance.MySavedGamesMod.GUID, autoLoad: true, changeChildAssetGUIDs: false, 0uL);
		}
		catch (IOException ex)
		{
			string message = ex.Message;
			if (ex.Message.Contains("112"))
			{
				message = TranslationManager.Get("UILoadGame_NotEnoughSpaceOnDisk");
				UI.Get<UIPrompt>(0).ShowErrorOk(message, null, 0uL);
			}
			onError?.Invoke();
			return 0uL;
		}
		assetSavedGame2.LastSaveTime = DateTime.Now.Ticks;
		int num = PlayerPrefs.GetInt("SaveFileCreatedCount", 0);
		num++;
		string text = TranslationManager.Get("UILoadGame_DefaultSaveFileName", num);
		while (Directory.Exists(ModManager.Instance.MySavedGamesMod.FilePath + "/" + text + ".saved"))
		{
			num++;
			text = TranslationManager.Get("UILoadGame_DefaultSaveFileName", num);
		}
		PlayerPrefs.SetInt("SaveFileCreatedCount", num);
		assetSavedGame2.IsNewGameTemplate = false;
		assetSavedGame2.CreationTime = DateTime.UtcNow.Ticks;
		assetSavedGame2.IsTown = assetSavedGame.IsTown;
		assetSavedGame2.Playtime = 0f;
		assetSavedGame2.Data.TotalMinutes = Settings.Get<NewGame>().StartingTime;
		if (createSaveFile)
		{
			AssetManager.Instance.WriteMetaFile(assetSavedGame2);
			Townies townies = Settings.Get<Townies>();
			if (assetSavedGame2.IsTown && townies.EnableTownFirstTimePatreonGeneration)
			{
				float num2 = (float)townies.PatronsToGenerate / townies.MinutesToStagger;
				for (int i = 0; i < townies.PatronsToGenerate; i++)
				{
					assetSavedGame2.Data.TimesToSpawnPatrons.Add(assetSavedGame2.Data.TotalMinutes + (float)i * num2);
				}
			}
		}
		AssetManager.Instance.RenameAsset(assetSavedGame2.GUID, text);
		LoadGame(assetSavedGame2.GUID, showTutorial, onGameLoaded, isNewGame: true);
		return assetSavedGame2.GUID;
	}

	public void LoadGame(ulong savedGameGUID, bool showTutorial = false, Action onGameLoaded = null, bool isNewGame = false)
	{
		UnloadCurrentGame();
		SystemManager.Instance.RegisterMessage(new MessageLoadGame(savedGameGUID, onGameLoaded, showTutorial, isNewGame));
	}

	public void UnloadCurrentGame()
	{
		AutoSaveTimer = 0f;
		if (CurrentSavedGame != null)
		{
			CurrentSavedGame.Unload();
			CurrentSavedGameGUID = 0uL;
		}
	}

	public AssetSavedGame GetMostRecentSavedData()
	{
		long num = 0L;
		AssetSavedGame result = null;
		(AssetData[], int) assetsOfTypeInPackage = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetSavedGame>(ModManager.Instance.MySavedGamesMod.GUID);
		for (int i = 0; i < assetsOfTypeInPackage.Item2; i++)
		{
			AssetSavedGame assetSavedGame = (AssetSavedGame)assetsOfTypeInPackage.Item1[i];
			if (!assetSavedGame.IsAutosave && assetSavedGame.LastSaveTime > num)
			{
				num = assetSavedGame.LastSaveTime;
				result = assetSavedGame;
			}
		}
		return result;
	}

	private void CancelAllInteractionsAndDeleteAllSocialGroups()
	{
		Actions actions = Settings.Get<Actions>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			CharacterManager.Instance.ResetTownAutonomy(character);
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				item.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
			character.Data.CurrentPosture = actions.GetDefaultPostureForCharacter(character.GUID);
		}
		CurrentSavedGame.Data.SocialGroupData = new SocialGroupData();
	}

	public void StartIntroduction()
	{
		NewGame newGame = Settings.Get<NewGame>();
		OutcomeData data = default(OutcomeData);
		if (newGame.OnStartTutorialOutcomes != null)
		{
			Outcome[] onStartTutorialOutcomes = newGame.OnStartTutorialOutcomes;
			foreach (Outcome outcome in onStartTutorialOutcomes)
			{
				OutcomeManager.Instance.ProcessOutcome(outcome, data);
			}
		}
		CancelAllInteractionsAndDeleteAllSocialGroups();
		ScrollingEnvironmentManager.Instance.StartScrollingEnvironment();
		CurrentSavedGame.Data.TotalMinutes = newGame.IntroTutorialStartingTime;
		GoHereTutorialManager.Instance.StartTutorial();
		PlayerManager.Instance.HybridPlayer1.Player.IsInIntro = true;
		HouseholdManager.Instance.SetIntroHousehold();
		SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.HybridPlayer1);
		if (Settings.Get<NewGame>().PauseOnIntroStart)
		{
			Debug.Break();
		}
	}

	public void StopIntroduction(bool stopTutorials = true)
	{
		ScrollingEnvironmentManager.Instance.PauseScrollingEnvironment();
		ScrollingEnvironmentManager.Instance.DestroyAndClearAll();
		LotManager.Instance.UnloadSpecialLot();
		if (stopTutorials)
		{
			CameraTutorialManager.Instance.StopTutorial();
			MultiselectTutorialManager.Instance.StopTutorial();
			UI.Get<UIGoHereTutorial>(0).Hide();
			EmotionsTutorialManager.Instance.IsInTutorial = false;
			NeedsTutorialManager.Instance.TutorialStep = NeedsTutorialStep.Inactive;
			WantsTutorialManager.Instance.TutorialStep = WantsTutorialSteps.Inactive;
		}
		PlayerManager.Instance.HybridPlayer1.Player.IsInSelectHouseholdTutorial = false;
		CancelAllInteractionsAndDeleteAllSocialGroups();
		LotTypes lotTypes = Settings.Get<LotTypes>();
		ulong num = 0uL;
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lot.Data.LotTypeGUID);
			if (lotTypeByGUID != null && lotTypeByGUID.IntroDestination)
			{
				num = lot.GUID;
			}
		}
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		Dictionary<ulong, List<AssetCharacter>> dictionary = new Dictionary<ulong, List<AssetCharacter>>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			character.WaitingToBeUsedByStoryboard = false;
			character.IsInHousehold = charactersInCurrentHousehold.Contains(character.GUID);
			character.Household = HouseholdManager.Instance.RefreshHousehold(character.GUID);
			ulong key = num;
			if (character.IsInHousehold)
			{
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, new List<AssetCharacter>());
				}
				dictionary[key].Add(character);
				character.Data.Age = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character).StartAge;
				character.Data.StatusEffectSaveData.Clear();
			}
		}
		foreach (KeyValuePair<ulong, List<AssetCharacter>> item in dictionary)
		{
			HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(item.Value, item.Key);
		}
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
			currentHousehold.Data.OwnedLots.Clear();
			currentHousehold.Data.Money = StorytellerManager.Instance.CurrentStoryteller.StartingFunds;
			currentHousehold.JustCameOutOfTheIntro = true;
			PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID.Clear();
			if (currentHousehold.Data.Characters.Count > 0)
			{
				PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID.Add(currentHousehold.Data.Characters[0]);
			}
			if (!CurrentSavedGame.IsTown)
			{
				currentHousehold.Data.OwnedLots.AddUnique(TownManager.Instance.CurrentTown.LotPerimeters.Data.Zones[0].LotData.LotGUID);
				currentHousehold.IsTemporaryHousehold = false;
				currentHousehold.JustCameOutOfTheIntro = false;
			}
		}
		PlayerManager.Instance.HybridPlayer1.Player.IsInIntro = false;
	}

	public void CreateAutoSave(AssetSavedGame save)
	{
		int autoSaveCount = Settings.Get<AutoSaves>().AutoSaveCount;
		int num = 1;
		List<string> list = new List<string>();
		string text = save.FileNameNoExtension;
		if (text.Contains(" (autosave"))
		{
			text = text.Substring(0, text.IndexOf(" (autosave"));
		}
		list.AddRange(Directory.GetDirectories(ModManager.Instance.MySavedGamesMod.FilePath, text + "*.saved"));
		list.Sort(delegate(string a, string b)
		{
			if (!a.Contains("(autosave") || !b.Contains("(autosave"))
			{
				return 0;
			}
			int num4 = int.Parse(a.Substring(a.IndexOf("(autosave") + 9).Split(')')[0]);
			int value = int.Parse(b.Substring(b.IndexOf("(autosave") + 9).Split(')')[0]);
			return num4.CompareTo(value);
		});
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			string text2 = list[num2];
			if (!text2.Contains("(autosave"))
			{
				list.RemoveAt(num2);
			}
			else
			{
				int num3 = int.Parse(text2.Substring(text2.IndexOf("(autosave") + 9).Split(')')[0]) + 1;
				if (num3 > num)
				{
					num = num3;
				}
				if (list[num2].Contains(save.FileName))
				{
					list.RemoveAt(num2);
				}
			}
		}
		if (list.Count + 1 > autoSaveCount)
		{
			foreach (string item in list.GetRange(0, list.Count - autoSaveCount + 1))
			{
				Directory.Delete(item, recursive: true);
				_savesToDelete.Add(item.Replace("\\", "/"));
			}
		}
		string autoSaveName = save.FilePathNoName + text + " (autosave" + num + ")." + save.FileExtension;
		new Thread((ThreadStart)delegate
		{
			try
			{
				AssetManager.Instance.CopyAssetPackage(save.FilePath, autoSaveName, ModManager.Instance.MySavedGamesMod.GUID, autoLoad: true, changeChildAssetGUIDs: false, 0uL);
			}
			catch (IOException ex)
			{
				if (ex.Message.Contains("112"))
				{
					NotificationData notificationData = new NotificationData
					{
						NotificationGUID = Settings.Get<AutoSaves>().HardDriveSpaceErrorNotification
					};
					NotificationManager.Instance.ShowNotification(notificationData, ignoreNonHouseholdCharacters: false);
				}
			}
		}).Start();
	}

	public void ReplaceMainSaveWithAutoSave(AssetSavedGame save)
	{
		string saveName = save.FilePathNoName + save.FileNameNoExtension.Substring(0, save.FileNameNoExtension.IndexOf(" (autosave")) + "." + save.FileExtension;
		Directory.Delete(saveName, recursive: true);
		_savesToDelete.Add(saveName.Replace("\\", "/"));
		new Thread((ThreadStart)delegate
		{
			AssetManager.Instance.CopyAssetPackage(save.FilePath, saveName, ModManager.Instance.MySavedGamesMod.GUID, autoLoad: true, changeChildAssetGUIDs: false, 0uL);
		}).Start();
	}

	public void CleanupSaves()
	{
		(AssetData[], int) assetsOfTypeInPackage = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetSavedGame>(ModManager.Instance.MySavedGamesMod.GUID);
		for (int i = 0; i < assetsOfTypeInPackage.Item2; i++)
		{
			if (_savesToDelete.Contains(assetsOfTypeInPackage.Item1[i].FilePath))
			{
				AssetManager.Instance.RemoveAsset(assetsOfTypeInPackage.Item1[i].GUID);
				_savesToDelete.Remove(assetsOfTypeInPackage.Item1[i].FilePath);
			}
		}
		_savesToDelete.Clear();
	}
}
