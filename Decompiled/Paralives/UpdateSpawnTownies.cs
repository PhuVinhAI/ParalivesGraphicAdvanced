using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateSpawnTownies : ParaSystemBase
{
	private List<TownWaypoint> _entryPoints = new List<TownWaypoint>();

	public override void Update()
	{
		if (!PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			Townies townies = Settings.Get<Townies>();
			if (townies.EnableTownPopulationAutoRefilling)
			{
				CheckToRefillTown(townies);
			}
			if (townies.EnableTownFirstTimePatreonGeneration)
			{
				CheckToSpawnFirstTimePatreons();
			}
		}
	}

	private void RefillWaypoints()
	{
		TownWaypoint[] componentsInChildren = TownWaypointManager.Instance.GetComponentsInChildren<TownWaypoint>();
		foreach (TownWaypoint townWaypoint in componentsInChildren)
		{
			if (townWaypoint.IsTownEntryPoint)
			{
				_entryPoints.Add(townWaypoint);
			}
		}
	}

	private void CheckToSpawnFirstTimePatreons()
	{
		AssetSavedGame currentSavedGame = SavedGameManager.Instance.CurrentSavedGame;
		if (currentSavedGame.Data.TimesToSpawnPatrons.Count != 0 && !(ParaTime.TotalMinutes < currentSavedGame.Data.TimesToSpawnPatrons[0]))
		{
			if (_entryPoints.Count == 0)
			{
				RefillWaypoints();
			}
			currentSavedGame.Data.TimesToSpawnPatrons.RemoveAt(0);
			ulong randomPremadeCharacterGUID = CharacterManager.Instance.GetRandomPremadeCharacterGUID(Settings.Get<CharacterModels>().DefaultModel, useDefaultLifestages: false, mustBePatronPremade: true);
			AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.CreateNewAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, "household", SavedGameManager.Instance.CurrentSavedGameGUID);
			assetHousehold.Data.Money = StorytellerManager.Instance.CurrentStoryteller.StartingFunds;
			assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
			AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(randomPremadeCharacterGUID, assetHousehold, clearName: false, setPersonality: true);
			int index = Random.Range(0, _entryPoints.Count);
			assetCharacter.Data.Position = _entryPoints[index].transform.position;
			_entryPoints.RemoveAt(index);
		}
	}

	private void CheckToRefillTown(Townies setting)
	{
		int num = 0;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.Data.IsDeadOrTakenAway && !character.IsInHousehold && !character.DoNotLoadVisual)
			{
				num++;
			}
		}
		if (num >= setting.TargetTownPopulation)
		{
			return;
		}
		ulong randomPremadeCharacterGUID = CharacterManager.Instance.GetRandomPremadeCharacterGUID(Settings.Get<CharacterModels>().DefaultModel);
		if (randomPremadeCharacterGUID == 0L)
		{
			Debug.LogError($"Tried to populate town with character #{num} out of {setting.TargetTownPopulation} but no more premades found, check logic or premade count");
			return;
		}
		string patreonKey = CharacterManager.Instance.GetCharacterByGUID(randomPremadeCharacterGUID).PatreonKey;
		AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.CreateNewAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, "household", SavedGameManager.Instance.CurrentSavedGameGUID);
		assetHousehold.Data.Money = StorytellerManager.Instance.CurrentStoryteller.StartingFunds;
		assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
		AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(randomPremadeCharacterGUID, assetHousehold, clearName: false, setPersonality: true);
		Debug.Log($"Created new household with {assetCharacter.Data.FullName} ({num}/{setting.TargetTownPopulation})");
		if (patreonKey == "")
		{
			return;
		}
		foreach (ulong item in CharacterManager.Instance.GetAllCharactersInPatreonHousehold(patreonKey))
		{
			if (item != assetCharacter.PremadeGUID)
			{
				assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(item, assetHousehold, clearName: false, setPersonality: true);
				Debug.Log("Added " + assetCharacter.Data.FullName + " in " + assetHousehold.Data.GetHouseholdName());
			}
		}
	}
}
