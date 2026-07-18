using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Setting;
using UnityEngine;

public class GameSavingManager : RequestManagerBase<GameSavingRequest>
{
	public static GameSavingManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public GameSavingRequest CreateRequest(bool fromAutoSave, bool isCopyingSaveAsDefaultTown, bool shouldQuitAfterwards = false, bool shouldMainMenuAfterwards = false)
	{
		SavedGameManager.Instance.AutoSaveTimer = 0f;
		GameSavingRequest gameSavingRequest = CreateRequest();
		gameSavingRequest.FromAutoSave = fromAutoSave;
		gameSavingRequest.CopySaveAsDefaultTown = isCopyingSaveAsDefaultTown;
		gameSavingRequest.LotTypeSetting = Settings.Get<LotTypes>();
		gameSavingRequest.UseImpostors = Settings.Get<LotImpostors>().UseImpostors;
		gameSavingRequest.PrintSavingSteps = Settings.Get<NewGame>().PrintSavingSteps;
		gameSavingRequest.FileSavingBudget = Settings.Get<Performance>().SavingFileBudget;
		gameSavingRequest.ShouldQuitAfterwards = shouldQuitAfterwards;
		gameSavingRequest.ShouldMainMenuAfterwards = shouldMainMenuAfterwards;
		RunRequest(gameSavingRequest);
		return gameSavingRequest;
	}

	protected override void UpdateRequest(GameSavingRequest request)
	{
		if (request.CurrentPhase == GameSavingPhase.Init)
		{
			AssetTown assetTown = (request.CurrentTown = TownManager.Instance.CurrentTown);
			if (assetTown == null)
			{
				request.CurrentPhase = GameSavingPhase.Completed;
				return;
			}
			if (!request.FromAutoSave)
			{
				request.LoadingFloatingTextID = UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoadingFullScreen, TranslationManager.Get("UIPrompt_GameSaving")).ItemID;
			}
			else
			{
				UI.Get<UIGameAutoSave>(0).Show();
			}
			request.TownLotGUID = assetTown.TownLotGUID;
			request.LotsToSave = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetLot>(assetTown.GUID);
			request.LotsSaved = 0;
			request.CurrentPhase = GameSavingPhase.SaveLotImpostor;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveLotImpostor)
		{
			SaveLotImpostorStep(request);
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveLotFetchItems)
		{
			try
			{
				LotManager.Instance.FetchItems(request.CurrentLot);
			}
			catch (Exception message)
			{
				UnityEngine.Debug.LogError(message);
			}
			request.CurrentPhase = GameSavingPhase.SaveLotFetchData;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveLotFetchData)
		{
			try
			{
				if (request.CurrentLot.ImpostorObject == null && (request.IsCurrentLotOwned || !request.UseImpostors || !request.DoesCurrentLotTypeGeneratesImpostors))
				{
					LotManager.Instance.FetchLotData(request.CurrentLot);
				}
			}
			catch (Exception message2)
			{
				UnityEngine.Debug.LogError(message2);
			}
			request.LotsSaved++;
			request.CurrentPhase = GameSavingPhase.SaveLotImpostor;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveTownTerrain)
		{
			AssetTerrain terrain = request.CurrentTown.Terrain;
			if (terrain.IsSaveDirty)
			{
				foreach (AssetTerrainChunkData chunk in terrain.Data.Chunks)
				{
					chunk.Height = chunk.ComputedHeights.ToArray();
					chunk.TerrainMaterial = chunk.TerrainMaterialData.Select((int x) => (byte)x).ToArray();
				}
			}
			request.CurrentPhase = GameSavingPhase.SaveTownLotPerimeters;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveTownLotPerimeters)
		{
			AssetLotPerimeters lotPerimeters = request.CurrentTown.LotPerimeters;
			try
			{
				if (lotPerimeters.IsSaveDirty)
				{
					lotPerimeters.Data = FetchSegmentData(SegmentTypes.LotPerimeter);
				}
			}
			catch (Exception message3)
			{
				UnityEngine.Debug.LogError(message3);
			}
			request.CurrentPhase = GameSavingPhase.SaveTownRoads;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveTownRoads)
		{
			AssetRoads roads = request.CurrentTown.Roads;
			try
			{
				if (roads.IsSaveDirty)
				{
					roads.Data = FetchSegmentData(SegmentTypes.Road);
				}
			}
			catch (Exception message4)
			{
				UnityEngine.Debug.LogError(message4);
			}
			request.CurrentPhase = GameSavingPhase.SaveCharacters;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveCharacters)
		{
			if (request.CharactersSaved >= CharacterManager.Instance.Characters.Count)
			{
				request.CurrentPhase = GameSavingPhase.SaveGeneralData;
				return;
			}
			if (request.PrintSavingSteps)
			{
				UnityEngine.Debug.Log(" === New character frame === ");
			}
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			while ((float)stopwatch.ElapsedMilliseconds < request.FileSavingBudget && request.CharactersSaved < CharacterManager.Instance.Characters.Count)
			{
				AssetCharacter assetCharacter = CharacterManager.Instance.Characters[request.CharactersSaved];
				if (assetCharacter.MustBeDeleted)
				{
					assetCharacter.MustBeDeleted = false;
					AssetManager.Instance.WriteMetaFile(assetCharacter);
				}
				request.CharactersSaved++;
				if (!assetCharacter.IsDummy && !assetCharacter.DoNotLoadVisual)
				{
					if (request.PrintSavingSteps)
					{
						UnityEngine.Debug.Log(request.CharactersSaved + "/" + CharacterManager.Instance.Characters.Count + " characters to save; saving " + assetCharacter.Data.FullName);
					}
					assetCharacter.IsSaveDirty = true;
					try
					{
						assetCharacter.TriggerSave();
					}
					catch (Exception message5)
					{
						UnityEngine.Debug.LogError(message5);
					}
				}
			}
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveGeneralData)
		{
			try
			{
				AssetSavedGame currentSavedGame = SavedGameManager.Instance.CurrentSavedGame;
				currentSavedGame.Data.LatestInstanceID = InstanceIDManager.Instance.LatestInstanceID;
				currentSavedGame.Data.TotalMinutes = ParaTime.TotalMinutes;
				currentSavedGame.Data.LastTotalMinutes = ParaTime.LastTotalMinutes;
				currentSavedGame.LastSaveTime = DateTime.UtcNow.Ticks;
				currentSavedGame.Playtime = currentSavedGame.AssetSavedGameStats.Data.SecondsPlayedTotal;
				HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
				currentSavedGame.Data.PlayerCameraPos = hybridPlayer.HybridCamera.FreeCamera.LookTarget.position;
				currentSavedGame.Data.PlayerCameraRotation = hybridPlayer.HybridCamera.FreeCamera.LookTarget.localEulerAngles;
				currentSavedGame.Data.PlayerCameraDistance = hybridPlayer.HybridCamera.FreeCamera.Distance;
				currentSavedGame.Data.PlayerCameraXAngleRatio = hybridPlayer.HybridCamera.FreeCamera.XAngleRatio;
				currentSavedGame.Data.SpecialLotSpawned = 0uL;
				if (LotManager.Instance.CurrentSpecialLot != null && LotManager.Instance.GetCurrentSpecialLotData().SaveSpecialLot)
				{
					currentSavedGame.Data.SpecialLotSpawned = LotManager.Instance.CurrentSpecialLot.GUID;
				}
				AssetManager.Instance.WriteMetaFile(currentSavedGame);
				currentSavedGame.TriggerSave();
			}
			catch (Exception message6)
			{
				UnityEngine.Debug.LogError(message6);
			}
			request.CurrentPhase = GameSavingPhase.SaveThumbnail;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveThumbnail)
		{
			try
			{
				Texture2D texture = PlayerManager.Instance.GetHybridPlayer(0).HybridCamera.GenerateSavedGameThumbnail();
				SavedGameManager.Instance.CurrentSavedGame.SaveThumbnailTexture(texture);
			}
			catch (Exception message7)
			{
				UnityEngine.Debug.LogError(message7);
			}
			NextStepSaveFiles(request);
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveDirtyAssetsInGame)
		{
			SaveAssetsStep(request);
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveDirtyAssetsInHousehold)
		{
			SaveAssetsStep(request);
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveDirtyAssetsInTown)
		{
			SaveAssetsStep(request);
		}
		else if (request.CurrentPhase == GameSavingPhase.CopySaveAsDefaultTown)
		{
			try
			{
				AssetData asset = AssetManager.Instance.GetAsset(Settings.Get<NewGame>().DefaultTownGUID);
				string filePath = asset.FilePath;
				AssetManager.Instance.DeleteAsset(asset);
				AssetManager.Instance.CopyAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, filePath, ModManager.MainModGUID, autoLoad: false, changeChildAssetGUIDs: false, Settings.Get<NewGame>().DefaultTownGUID);
			}
			catch (Exception message8)
			{
				UnityEngine.Debug.LogError(message8);
			}
			request.CurrentPhase = GameSavingPhase.ShowEndFloatingText;
		}
		else if (request.CurrentPhase == GameSavingPhase.WaitForUnloadAssets)
		{
			if (!request.WaitingToUnloadAssets)
			{
				request.CurrentPhase = GameSavingPhase.ShowEndFloatingText;
			}
		}
		else
		{
			if (request.CurrentPhase != GameSavingPhase.ShowEndFloatingText)
			{
				return;
			}
			AssetSavedGame currentSavedGame2 = SavedGameManager.Instance.CurrentSavedGame;
			if (!request.FromAutoSave)
			{
				if (currentSavedGame2.IsAutosave)
				{
					SavedGameManager.Instance.ReplaceMainSaveWithAutoSave(currentSavedGame2);
				}
				UI.Get<UIFloatingText>().HideItemByID(request.LoadingFloatingTextID);
				if (!request.ShouldQuitAfterwards && !request.ShouldMainMenuAfterwards)
				{
					UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIPrompt_GameSaved"));
					Settings.Get<Audio>().General.AudioNotificationSaveGame.Play();
				}
			}
			else
			{
				UI.Get<UIGameAutoSave>(0).AutoSaveHasCompleted = true;
				SavedGameManager.Instance.CreateAutoSave(currentSavedGame2);
			}
			if (request.ShouldQuitAfterwards)
			{
				SystemManager.Instance.RegisterMessage(new MessageQuitApplication());
			}
			if (request.ShouldMainMenuAfterwards)
			{
				SystemManager.Instance.RegisterMessage(new MessageUnloadGame());
			}
			request.CurrentPhase = GameSavingPhase.Completed;
		}
	}

	private void SaveAssetsStep(GameSavingRequest request)
	{
		if (request.AssetsSaved >= request.AssetsToSave.count)
		{
			NextStepSaveFiles(request);
			return;
		}
		if (request.PrintSavingSteps)
		{
			UnityEngine.Debug.Log(" === New Asset Save frame === ");
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while ((float)stopwatch.ElapsedMilliseconds < request.FileSavingBudget && request.AssetsSaved < request.AssetsToSave.count)
		{
			try
			{
				AssetData assetData = request.AssetsToSave.assets[request.AssetsSaved];
				request.AssetsSaved++;
				if (assetData.IsSaveDirty)
				{
					if (request.PrintSavingSteps)
					{
						UnityEngine.Debug.Log(request.AssetsSaved + "/" + request.AssetsToSave.count + " assets of " + request.CurrentPhase.ToString() + " to save: " + request.AssetsToSave.assets[request.AssetsSaved].FileName);
					}
					assetData.TriggerSave();
				}
			}
			catch (Exception message)
			{
				UnityEngine.Debug.LogError(message);
			}
		}
	}

	private void SaveLotImpostorStep(GameSavingRequest request)
	{
		AssetData assetData;
		do
		{
			if (request.LotsSaved >= request.LotsToSave.count)
			{
				request.CurrentPhase = GameSavingPhase.SaveTownTerrain;
				return;
			}
			assetData = request.LotsToSave.assets[request.LotsSaved];
			if (!assetData.IsSaveDirty)
			{
				request.LotsSaved++;
			}
		}
		while (!assetData.IsSaveDirty);
		AssetLot assetLot = (request.CurrentLot = assetData as AssetLot);
		if (request.PrintSavingSteps)
		{
			UnityEngine.Debug.Log(request.LotsSaved + "/" + request.LotsToSave.count + " lots to save; " + assetLot.GUID + " is dirty");
		}
		bool flag = (request.IsCurrentLotOwned = HouseholdManager.Instance.OwnsLot(assetLot.GUID));
		bool flag2 = request.UseImpostors;
		if (request.UseImpostors)
		{
			LotType lotTypeByGUID = request.LotTypeSetting.GetLotTypeByGUID(assetLot.Data.LotTypeGUID);
			if (lotTypeByGUID != null)
			{
				flag2 = lotTypeByGUID.GenerateImpostor;
			}
			if (assetLot.GUID == request.TownLotGUID)
			{
				flag2 = false;
			}
		}
		request.DoesCurrentLotTypeGeneratesImpostors = flag2;
		try
		{
			if (assetLot.IsImpostorDirty && request.UseImpostors && assetLot.ImpostorObject == null && flag2 && (flag || !assetLot.ImpostorFileExists()))
			{
				if (request.PrintSavingSteps)
				{
					UnityEngine.Debug.Log("Saving impostor for " + assetLot.GUID);
				}
				LotManager.Instance.SaveImpostor(assetLot);
				assetLot.IsImpostorDirty = false;
			}
		}
		catch (Exception message)
		{
			UnityEngine.Debug.LogError(message);
		}
		request.CurrentPhase = GameSavingPhase.SaveLotFetchItems;
	}

	private void NextStepSaveFiles(GameSavingRequest request)
	{
		request.AssetsSaved = 0;
		if (request.CurrentPhase == GameSavingPhase.SaveThumbnail)
		{
			request.AssetsToSave = AssetManager.Instance.GetAssetsInPackage(SavedGameManager.Instance.CurrentSavedGameGUID);
			request.CurrentPhase = GameSavingPhase.SaveDirtyAssetsInGame;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveDirtyAssetsInGame)
		{
			request.AssetsToSave = AssetManager.Instance.GetAssetsInPackage(SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID);
			request.CurrentPhase = GameSavingPhase.SaveDirtyAssetsInHousehold;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveDirtyAssetsInHousehold)
		{
			request.AssetsToSave = AssetManager.Instance.GetAssetsInPackage(TownManager.Instance.CurrentTownGUID);
			request.CurrentPhase = GameSavingPhase.SaveDirtyAssetsInTown;
		}
		else if (request.CurrentPhase == GameSavingPhase.SaveDirtyAssetsInTown)
		{
			if (request.CopySaveAsDefaultTown)
			{
				request.CurrentPhase = GameSavingPhase.CopySaveAsDefaultTown;
				return;
			}
			StartCoroutine(WaitForUnloadAssets(request));
			request.CurrentPhase = GameSavingPhase.WaitForUnloadAssets;
		}
	}

	private IEnumerator WaitForUnloadAssets(GameSavingRequest request)
	{
		request.WaitingToUnloadAssets = true;
		yield return Resources.UnloadUnusedAssets();
		request.WaitingToUnloadAssets = false;
	}

	private AssetSegmentData FetchSegmentData(SegmentTypes segmentType)
	{
		AssetSegmentData assetSegmentData = new AssetSegmentData();
		foreach (NodeObject allNode in NodeManager.Instance.AllNodes)
		{
			if (allNode.gameObject.activeInHierarchy && allNode.SegmentType == segmentType)
			{
				assetSegmentData.Nodes.Add(new AssetSegmentDataNode
				{
					InstanceID = allNode.InstanceID,
					Position = allNode.Position
				});
			}
		}
		foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
		{
			if (allSegment.gameObject.activeInHierarchy && allSegment.SegmentType == segmentType)
			{
				Vector3 quadraticBezierPosition = Vector3.zero;
				if (allSegment.IsCurved)
				{
					quadraticBezierPosition = allSegment.CurveControlPoint;
				}
				assetSegmentData.Segments.Add(new AssetSegmentDataSegment
				{
					InstanceID = allSegment.InstanceID,
					NodeAInstanceID = allSegment.NodeA.InstanceID,
					NodeBInstanceID = allSegment.NodeB.InstanceID,
					QuadraticBezierPosition = quadraticBezierPosition
				});
			}
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.SegmentType != segmentType || allZone.IsGlobal)
			{
				continue;
			}
			List<AssetSegmentDataZoneSegment> list = new List<AssetSegmentDataZoneSegment>();
			foreach (ZoneSegment segment in allZone.Segments)
			{
				list.Add(new AssetSegmentDataZoneSegment
				{
					SegmentEntityInstanceID = segment.Segment.InstanceID,
					FirstNodeEntityInstanceID = segment.FirstNode.InstanceID,
					FromAToB = segment.FromAToB
				});
			}
			AssetSegmentDataLotSegmentZone assetSegmentDataLotSegmentZone = new AssetSegmentDataLotSegmentZone();
			if (segmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				assetSegmentDataLotSegmentZone.DisplayName = lotPerimeterZoneObject.DisplayName;
				assetSegmentDataLotSegmentZone.LotGUID = lotPerimeterZoneObject.LotGUID;
				assetSegmentDataLotSegmentZone.Description = lotPerimeterZoneObject.Description;
				assetSegmentDataLotSegmentZone.FrontSegmentIndex = lotPerimeterZoneObject.FrontSegmentIndex;
				assetSegmentDataLotSegmentZone.CameraPositionForThumbnail = lotPerimeterZoneObject.CameraPositionForThumbnail;
				assetSegmentDataLotSegmentZone.CameraRotationForThumbnail = lotPerimeterZoneObject.CameraRotationForThumbnail;
				assetSegmentDataLotSegmentZone.IsUsingProxyPremadeLot = lotPerimeterZoneObject.IsUsingProxyPremadeLot;
				assetSegmentDataLotSegmentZone.ProxyPremadeLotGUID = lotPerimeterZoneObject.ProxyPremadeLotGUID;
			}
			assetSegmentData.Zones.Add(new AssetSegmentDataZone
			{
				InstanceID = allZone.InstanceID,
				AveragePosition = allZone.AveragePosition,
				SurfaceArea = allZone.SurfaceArea,
				SegmentInstanceIDs = list,
				LotData = assetSegmentDataLotSegmentZone
			});
		}
		return assetSegmentData;
	}

	protected override bool IsCompleted(GameSavingRequest request)
	{
		return request.CurrentPhase == GameSavingPhase.Completed;
	}
}
