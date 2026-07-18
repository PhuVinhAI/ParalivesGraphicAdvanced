using System;
using System.Collections.Generic;
using System.Diagnostics;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameLoadingManager : RequestManagerBase<GameLoadingRequest>
{
	public static bool ShowLoadingStep;

	public static GameLoadingManager Instance { get; private set; }

	public static State State { get; set; } = State.MainMenu;

	private void Awake()
	{
		Instance = this;
		State = State.MainMenu;
	}

	public GameLoadingRequest CreateRequest(ulong saveGameGUID, Action onGameLoaded, bool showTutorial, bool fromNewGame)
	{
		GameLoadingRequest gameLoadingRequest = CreateRequest();
		gameLoadingRequest.SaveGameGUID = saveGameGUID;
		gameLoadingRequest.CurrentPhase = GameLoadingPhase.ShowLoadingScreen;
		gameLoadingRequest.OnGameLoaded = onGameLoaded;
		gameLoadingRequest.ItemLoadingBudget = Settings.Get<Performance>().LoadingScreenItemBudget;
		gameLoadingRequest.PrintBenchmark = Settings.Get<LotImpostors>().PrintLoadingBenchmark;
		gameLoadingRequest.ShowTutorial = showTutorial;
		gameLoadingRequest.OnlyLoadTutorial = Settings.Get<NewGame>().OnlyLoadTrainIntro;
		gameLoadingRequest.OnlyLoadLot = false;
		gameLoadingRequest.FromNewGame = fromNewGame;
		gameLoadingRequest.ValidLotLayers = Settings.Get<LotItemLayers>().GetValidLotItemLayers();
		gameLoadingRequest.LoadAllLotItemLayers = Settings.Get<LotItemLayers>().AlwaysViewAllLotLayerItems;
		if (gameLoadingRequest.PrintBenchmark)
		{
			gameLoadingRequest.StartBenchmark();
		}
		RunRequest(gameLoadingRequest);
		return gameLoadingRequest;
	}

	public GameLoadingRequest CreateRequest(AssetLot lot, bool fromVisit)
	{
		GameLoadingRequest gameLoadingRequest = CreateRequest();
		lot.UnloadedItems.Clear();
		lot.LoadedItems.Clear();
		lot.LoadedPlatforms.Clear();
		lot.LoadedWalls.Clear();
		lot.LoadedWallSections.Clear();
		lot.PlacementItemDatas.Clear();
		lot.AttachementItemDatas.Clear();
		lot.LoadingFromImpostor = true;
		gameLoadingRequest.CurrentPhase = ((!fromVisit) ? GameLoadingPhase.ShowLoadingScreen : GameLoadingPhase.LoadLotStructure);
		gameLoadingRequest.ItemLoadingBudget = Settings.Get<Performance>().GameplayItemBudget;
		gameLoadingRequest.PrintBenchmark = Settings.Get<LotImpostors>().PrintLoadingBenchmark;
		gameLoadingRequest.LotsToLoad.Add(lot);
		gameLoadingRequest.LotToLoad = lot;
		gameLoadingRequest.OnlyLoadLot = true;
		gameLoadingRequest.IsVisit = fromVisit;
		gameLoadingRequest.ShouldWaitOneFrame = !fromVisit;
		gameLoadingRequest.ValidLotLayers = Settings.Get<LotItemLayers>().GetValidLotItemLayers();
		gameLoadingRequest.LoadAllLotItemLayers = Settings.Get<LotItemLayers>().AlwaysViewAllLotLayerItems;
		if (gameLoadingRequest.PrintBenchmark)
		{
			gameLoadingRequest.StartBenchmark();
		}
		if (fromVisit)
		{
			BuildModeRefreshManager.DontActuallyRefreshOwnedZones = true;
		}
		RunRequest(gameLoadingRequest);
		return gameLoadingRequest;
	}

	public GameLoadingRequest CreateRequest(SpecialLot specialLot, Vector3 lotPosition)
	{
		GameLoadingRequest gameLoadingRequest = CreateRequest();
		AssetLot assetLot = AssetManager.Instance.GetAsset(specialLot.AssetLot) as AssetLot;
		assetLot.UnloadedItems.Clear();
		assetLot.LoadedItems.Clear();
		assetLot.LoadedPlatforms.Clear();
		assetLot.LoadedWalls.Clear();
		assetLot.LoadedWallSections.Clear();
		assetLot.PlacementItemDatas.Clear();
		assetLot.AttachementItemDatas.Clear();
		gameLoadingRequest.SpecialLot = specialLot;
		gameLoadingRequest.CurrentPhase = GameLoadingPhase.StartSpecialLot;
		gameLoadingRequest.LotsToLoad.Add(assetLot);
		gameLoadingRequest.ItemLoadingBudget = Settings.Get<Performance>().GameplayItemBudget;
		gameLoadingRequest.PrintBenchmark = Settings.Get<LotImpostors>().PrintLoadingBenchmark;
		gameLoadingRequest.LotPosition = lotPosition;
		gameLoadingRequest.ShouldWaitOneFrame = true;
		if (gameLoadingRequest.PrintBenchmark)
		{
			gameLoadingRequest.StartBenchmark();
		}
		LotManager.Instance.CurrentSpecialLot = assetLot;
		RunRequest(gameLoadingRequest);
		return gameLoadingRequest;
	}

	public GameLoadingRequest CreateRequest(AssetLot lot, ulong lotLayerToLoad)
	{
		GameLoadingRequest gameLoadingRequest = CreateRequest();
		gameLoadingRequest.LotToLoad = lot;
		gameLoadingRequest.PrintBenchmark = Settings.Get<LotImpostors>().PrintLoadingBenchmark;
		gameLoadingRequest.CurrentPhase = GameLoadingPhase.LoadLotItemsForItemLayer;
		gameLoadingRequest.LotItemLayerToLoad = lotLayerToLoad;
		gameLoadingRequest.IsCurrentLotImpostor = lot.ImpostorObject != null;
		gameLoadingRequest.ItemLoadingBudget = Settings.Get<Performance>().GameplayItemBudget;
		gameLoadingRequest.LoadAllLotItemLayers = Settings.Get<LotItemLayers>().AlwaysViewAllLotLayerItems;
		if (gameLoadingRequest.PrintBenchmark)
		{
			gameLoadingRequest.StartBenchmark();
		}
		RunRequest(gameLoadingRequest);
		return gameLoadingRequest;
	}

	protected override void UpdateRequest(GameLoadingRequest request)
	{
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loading request at step " + request.CurrentPhase, "UpdateRequest", 133, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
		request.GenericLoadingProfiler?.Start(request.CurrentPhase.ToString(), "UpdateRequest", 134, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
		if (request.ShouldWaitOneFrame)
		{
			request.ShouldWaitOneFrame = false;
			request.GenericLoadingProfiler?.StopOneLevel();
			return;
		}
		if (request.CurrentPhase == GameLoadingPhase.StartSpecialLot)
		{
			if (request.SpecialLot.AudioContainer != 0L)
			{
				request.SpecialLot.AudioContainer.Play();
			}
			request.CurrentPhase = GameLoadingPhase.LoadLotStructure;
		}
		else if (request.CurrentPhase == GameLoadingPhase.ShowLoadingScreen)
		{
			State = State.Loading;
			HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
			hybridPlayer.Player.State = GameStates.LiveMode;
			hybridPlayer.HybridCamera.Camera.enabled = false;
			hybridPlayer.UICameraData.renderType = CameraRenderType.Base;
			UI.Get<UILoadingScreen>(0).Show();
			request.ShouldWaitOneFrame = true;
			if (request.OnlyLoadLot)
			{
				request.LotSteps = 1f;
				request.OtherSteps = 0.4f;
				if (request.LotToLoad.ForceImpostor)
				{
					request.ItemsLoaded = 0;
					request.IsCurrentLotImpostor = LotManager.Instance.CheckIfLotIsImpostorAndLoadIfItIs(request.LotsToLoad[0]);
					request.CurrentPhase = GameLoadingPhase.LoadLotItems;
				}
				else
				{
					request.CurrentPhase = GameLoadingPhase.LoadLotStructure;
				}
			}
			else
			{
				request.CurrentPhase = GameLoadingPhase.LoadSave;
			}
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadSave)
		{
			SavedGameManager.Instance.CurrentSavedGameGUID = request.SaveGameGUID;
			SavedGameManager.Instance.CurrentSavedGame.TriggerLoadProcess();
			InstanceIDManager.Instance.LatestInstanceID = SavedGameManager.Instance.CurrentSavedGame.Data.LatestInstanceID;
			ParaTime.TotalMinutes = SavedGameManager.Instance.CurrentSavedGame.Data.TotalMinutes;
			ParaTime.LastTotalMinutes = SavedGameManager.Instance.CurrentSavedGame.Data.LastTotalMinutes;
			request.Town = TownManager.Instance.CurrentTown;
			request.CurrentPhase = GameLoadingPhase.LoadTown;
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadTown)
		{
			int stopwatchIndex = StopwatchManager.Start(StopwatchSubject.InitializeGame);
			foreach (Player player in PlayerManager.Instance.Players)
			{
				PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).UIManager.InitializeUIScale(Settings.Get<Accessibility>().UIScale * 0.01f);
			}
			AssetSavedGameData data = SavedGameManager.Instance.CurrentSavedGame.Data;
			HybridPlayer hybridPlayer2 = PlayerManager.Instance.GetHybridPlayer(0);
			hybridPlayer2.HybridCamera.FreeCamera.LookTarget.position = data.PlayerCameraPos;
			hybridPlayer2.HybridCamera.FreeCamera.TargetDistance = data.PlayerCameraDistance;
			hybridPlayer2.HybridCamera.FreeCamera.LookTarget.localEulerAngles = data.PlayerCameraRotation;
			hybridPlayer2.HybridCamera.FreeCamera.XAngleRatio = data.PlayerCameraXAngleRatio;
			if (!HouseholdManager.Instance.HasCurrentHousehold)
			{
				hybridPlayer2.HybridCamera.FreeCamera.TargetDistance = Settings.Get<FreeCamera>().MaxZoomDistance;
			}
			TownManager.Instance.LoadTown(data.CurrentTownGUID);
			if (data.SpecialLotSpawned != 0L)
			{
				LotManager.Instance.LoadSpecialLot(data.SpecialLotSpawned);
			}
			StopwatchManager.Stop(stopwatchIndex);
			LoadTown(request);
			request.CurrentPhase = GameLoadingPhase.LoadLotCheckImpostor;
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadLotCheckImpostor)
		{
			if (request.ShowTutorial && request.OnlyLoadTutorial)
			{
				request.RefreshUI(request.LotSteps - 1f);
				request.CurrentPhase = GameLoadingPhase.LoadTutorial;
				request.GenericLoadingProfiler?.StopOneLevel();
				return;
			}
			if (request.LotsToLoad == null || request.LotsToLoad.Count == 0)
			{
				if (request.ShowTutorial)
				{
					request.CurrentPhase = GameLoadingPhase.LoadTutorial;
				}
				else if (request.OnlyLoadLot)
				{
					request.CurrentPhase = GameLoadingPhase.LoadLotNavMesh;
				}
				else
				{
					request.CurrentPhase = GameLoadingPhase.LoadTerrain;
				}
				request.GenericLoadingProfiler?.StopOneLevel();
				return;
			}
			AssetLot assetLot = request.LotsToLoad[0];
			if (assetLot == null)
			{
				request.LotsToLoad.RemoveAt(0);
			}
			else
			{
				request.SpecificLoadingProfiler?.Start("Loading impostor lot " + assetLot.GUID, "UpdateRequest", 255, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
				request.ItemsLoaded = 0;
				request.IsCurrentLotImpostor = LotManager.Instance.CheckIfLotIsImpostorAndLoadIfItIs(assetLot);
				if (request.IsCurrentLotImpostor)
				{
					request.CurrentPhase = GameLoadingPhase.LoadLotItems;
				}
				else
				{
					request.CurrentPhase = GameLoadingPhase.LoadLotStructure;
				}
				request.SpecificLoadingProfiler?.StopOneLevel();
			}
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadLotStructure)
		{
			if (request.OnlyLoadLot && request.IsVisit)
			{
				UI.Get<UILoadingLot>(0).Show();
			}
			SegmentManager.Instance.ChangedWallHeightWaitFrames = 2;
			request.SpecificLoadingProfiler?.Start("Loading lot structure for lot " + request.LotsToLoad[0].GUID, "UpdateRequest", 274, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			AssetLot assetLot2 = request.LotsToLoad[0];
			Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loading lot structure for lot " + assetLot2.GUID, "UpdateRequest", 277, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			LotManager.Instance.LoadLotData(assetLot2, request.SpecialLot != null || assetLot2.IsProxyLot, assetLot2.IsProxyLot ? assetLot2.OverridePosition : request.LotPosition);
			LotManager.Instance.LoadLotStructure(assetLot2, request.OnlyLoadLot);
			Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loaded lot structure for lot " + assetLot2.GUID + " " + NodeManager.Instance.GetLotNodes(assetLot2.GUID).Count + " nodes " + SegmentManager.Instance.GetLotSegments(assetLot2.GUID).Count + " segments " + ZoneManager.Instance.GetLotZones(assetLot2.GUID).Count + " zones", "UpdateRequest", 282, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			if (request.SpecialLot != null)
			{
				foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(request.LotsToLoad[0].GUID))
				{
					lotZone.Position = new Vector3(lotZone.Position.x, request.LotPosition.y, lotZone.Position.z);
					lotZone.IsSpecialLot = true;
				}
			}
			Physics.SyncTransforms();
			ZoneManager.Instance.UpdateZonesForLot(assetLot2, updateForTown: false);
			LotManager.Instance.RefreshClustersForLot(assetLot2);
			request.CurrentPhase = GameLoadingPhase.LoadLotItems;
			if (request.OnlyLoadLot)
			{
				BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
				BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
			}
			request.SpecificLoadingProfiler?.StopOneLevel();
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadLotItems)
		{
			AssetLot assetLot3 = request.LotsToLoad[0];
			request.SpecificLoadingProfiler?.Start("Loading items for lot " + assetLot3.GUID, "UpdateRequest", 311, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			List<AssetLotDataItem> items = assetLot3.Data.Items;
			if (request.ItemsLoaded >= items.Count)
			{
				Logger<GameLoadingManager>.GetLogger()?.LogMsg("Done loading items for " + assetLot3.GUID + " " + request.ItemsLoaded + " items loaded", "UpdateRequest", 315, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
				if (request.SpecialLot != null)
				{
					request.GenericLoadingProfiler?.StopOneLevel();
					request.SpecificLoadingProfiler?.StopOneLevel();
					request.CurrentPhase = GameLoadingPhase.IsDoneSpecialLot;
					request.GenericLoadingProfiler?.StopOneLevel();
					return;
				}
				LotManager.Instance.RefreshItemPlacementData(assetLot3, isPremade: false);
				LotManager.Instance.RefreshItemAttachmentData(assetLot3);
				PlayerManager.Instance.Players[0].SetLayerInLot(assetLot3.GUID, assetLot3.Data.LayerOffset);
				BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
				BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
				BuildModeRefreshManager.IsZoneStateRefreshed = false;
				if (!request.IsCurrentLotImpostor && !assetLot3.IsProxyLot)
				{
					assetLot3.Data.CachedLotValue = LotManager.Instance.GetLotValue(assetLot3);
					assetLot3.Data.CachedBedrooms = LotManager.Instance.GetNbBedroomsInLot(assetLot3);
					assetLot3.Data.CachedBathrooms = LotManager.Instance.GetNbBathroomsInLot(assetLot3);
					assetLot3.Data.CachedSurface = LotManager.Instance.GetLotSurface(assetLot3);
				}
				request.LotsToLoad.RemoveAt(0);
				request.CurrentPhase = GameLoadingPhase.LoadLotCheckImpostor;
				request.RefreshUI(1f);
				request.GenericLoadingProfiler?.StopOneLevel();
				request.SpecificLoadingProfiler?.StopOneLevel();
				return;
			}
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			while ((float)stopwatch.ElapsedMilliseconds < request.ItemLoadingBudget && request.ItemsLoaded < items.Count)
			{
				AssetLotDataItem assetLotDataItem = items[request.ItemsLoaded];
				if (request.IsCurrentLotImpostor)
				{
					InstanceIDManager.Instance.SetHighestInstanceID(assetLotDataItem.InstanceID);
					if (assetLotDataItem.PlacedOn.Type != ColliderType.Terrain && !assetLotDataItem.ShouldBeShownOnImpostor && !assetLotDataItem.AlwaysShownOnImpostor)
					{
						request.LotsToLoad[0].UnloadedItems.Add(assetLotDataItem);
						request.ItemsLoaded++;
						continue;
					}
				}
				if (assetLotDataItem.LotLayerGUID != 0L)
				{
					if (!LotManager.Instance.LotsWithLotItemLayers.ContainsKey(assetLotDataItem.LotLayerGUID))
					{
						LotManager.Instance.LotsWithLotItemLayers.Add(assetLotDataItem.LotLayerGUID, new List<AssetLot>());
					}
					LotManager.Instance.LotsWithLotItemLayers[assetLotDataItem.LotLayerGUID].AddUnique(assetLot3);
					if (!request.LoadAllLotItemLayers && !request.ValidLotLayers.Contains(assetLotDataItem.LotLayerGUID))
					{
						request.LotsToLoad[0].UnloadedItems.Add(assetLotDataItem);
						request.ItemsLoaded++;
						continue;
					}
					LotManager.Instance.ActiveLotItemLayers.AddUnique(assetLotDataItem.LotLayerGUID);
				}
				bool isPremade = request.SpecialLot != null || assetLot3.IsProxyLot;
				Vector3 lotCenter = ((assetLot3.IsProxyLot && assetLotDataItem.LotLayerGUID == 0L) ? assetLot3.OverridePosition : request.LotPosition);
				ItemObjectRoot itemObjectRoot = LotManager.Instance.LoadOneItem(assetLot3, assetLotDataItem, isPremade, lotCenter, request.OnlyLoadLot);
				if (itemObjectRoot != null && request.IsCurrentLotImpostor && assetLotDataItem.PlacedOn.Type != ColliderType.Terrain)
				{
					foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
					{
						child.AddRaycastTarget(forEdition: false, itemObjectRoot.OverrideInteractionsOnImpostor ? null : assetLot3.ImpostorObject);
					}
				}
				request.ItemsLoaded++;
			}
			request.SpecificLoadingProfiler?.StopOneLevel();
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadLotItemsForItemLayer)
		{
			PathfindingManager.Instance.PauseUpdateNavmesh = true;
			AssetLot lotToLoad = request.LotToLoad;
			request.SpecificLoadingProfiler?.Start("Loading lot items in layer " + request.LotItemLayerToLoad + " for lot " + lotToLoad.GUID, "UpdateRequest", 404, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			List<AssetLotDataItem> unloadedItems = lotToLoad.UnloadedItems;
			Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loading layer " + request.LotItemLayerToLoad + " items for " + lotToLoad.GUID + ": " + unloadedItems.Count + " items to load", "UpdateRequest", 406, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			if (request.ItemsLoaded >= unloadedItems.Count)
			{
				Logger<GameLoadingManager>.GetLogger()?.LogMsg("Done loading items for " + lotToLoad.GUID + " " + request.ItemsLoaded + " items loaded", "UpdateRequest", 410, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
				LotManager.Instance.RefreshItemPlacementData(lotToLoad, isPremade: false);
				LotManager.Instance.RefreshItemAttachmentData(lotToLoad);
				foreach (AssetLotDataItem item in request.LotItemsToRemove)
				{
					unloadedItems.Remove(item);
				}
				LotManager.Instance.DirtyPathfindingForLot(lotToLoad.GUID);
				request.CurrentPhase = GameLoadingPhase.WaitToUnstuckCharacters;
				PathfindingManager.Instance.PauseUpdateNavmesh = false;
				request.SpecificLoadingProfiler?.StopOneLevel();
				request.GenericLoadingProfiler?.StopOneLevel();
				return;
			}
			Stopwatch stopwatch2 = new Stopwatch();
			stopwatch2.Start();
			while ((float)stopwatch2.ElapsedMilliseconds < request.ItemLoadingBudget && request.ItemsLoaded < unloadedItems.Count)
			{
				AssetLotDataItem assetLotDataItem2 = unloadedItems[request.ItemsLoaded];
				if (!request.LoadAllLotItemLayers && assetLotDataItem2.LotLayerGUID != request.LotItemLayerToLoad)
				{
					request.ItemsLoaded++;
					continue;
				}
				if (request.IsCurrentLotImpostor)
				{
					InstanceIDManager.Instance.SetHighestInstanceID(assetLotDataItem2.InstanceID);
					if (assetLotDataItem2.PlacedOn.Type != ColliderType.Terrain && !assetLotDataItem2.ShouldBeShownOnImpostor && !assetLotDataItem2.AlwaysShownOnImpostor)
					{
						request.ItemsLoaded++;
						continue;
					}
				}
				request.LotItemsToRemove.Add(assetLotDataItem2);
				ItemObjectRoot itemObjectRoot2 = LotManager.Instance.LoadOneItem(lotToLoad, assetLotDataItem2, request.SpecialLot != null, request.LotPosition, request.OnlyLoadLot);
				if (itemObjectRoot2 != null)
				{
					itemObjectRoot2.IsLotLayerItem = true;
					if (request.IsCurrentLotImpostor && assetLotDataItem2.PlacedOn.Type != ColliderType.Terrain)
					{
						foreach (ItemMeshReference child2 in itemObjectRoot2.GetChildren<ItemMeshReference>())
						{
							child2.AddRaycastTarget(forEdition: false, itemObjectRoot2.OverrideInteractionsOnImpostor ? null : lotToLoad.ImpostorObject);
						}
					}
				}
				request.ItemsLoaded++;
			}
			request.SpecificLoadingProfiler?.StopOneLevel();
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadTutorial)
		{
			request.SpecificLoadingProfiler?.Start("Loading tutorial", "UpdateRequest", 466, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			ScrollingEnvironment scrollingEnvironment = Settings.Get<ScrollingEnvironment>();
			ScrollingEnvironmentManager.Instance.FullySpawn(scrollingEnvironment.ScrollingEnvironmentSquences[0], scrollingEnvironment.IntroScrollStart);
			NewGame newGame = Settings.Get<NewGame>();
			if (newGame.SpecialLotToSpawnInTutorial != 0L)
			{
				SpecialLot specialLotByGUID = Settings.Get<SpecialLots>().GetSpecialLotByGUID(newGame.SpecialLotToSpawnInTutorial);
				if (specialLotByGUID != null)
				{
					request.SpecialLotGUID = newGame.SpecialLotToSpawnInTutorial;
					LotManager.Instance.LoadSpecialLot(specialLotByGUID.AssetLot);
					SpecialLot currentSpecialLotData = LotManager.Instance.GetCurrentSpecialLotData();
					if (currentSpecialLotData != null && currentSpecialLotData.StoryboardsToStart != null)
					{
						Storyboards storyboards = Settings.Get<Storyboards>();
						UlongAndGuid[] storyboardsToStart = currentSpecialLotData.StoryboardsToStart;
						foreach (UlongAndGuid ulongAndGuid in storyboardsToStart)
						{
							Storyboard storyboardByGUID = storyboards.GetStoryboardByGUID(ulongAndGuid);
							if (storyboardByGUID == null)
							{
								continue;
							}
							StoryboardElement[] storyboardElements = storyboardByGUID.StoryboardElements;
							foreach (StoryboardElement storyboardElement in storyboardElements)
							{
								if (storyboardElement.Characters == null)
								{
									continue;
								}
								StoryboardCharacter[] characters = storyboardElement.Characters;
								foreach (StoryboardCharacter storyboardCharacter in characters)
								{
									AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(storyboardCharacter.Character);
									if (characterByGUID != null)
									{
										characterByGUID.WaitingToBeUsedByStoryboard = true;
									}
								}
							}
						}
					}
				}
			}
			request.RefreshUI(1f);
			request.CurrentPhase = GameLoadingPhase.LoadTerrain;
			request.SpecificLoadingProfiler?.StopOneLevel();
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadLotNavMesh)
		{
			Logger<GameLoadingManager>.GetLogger()?.LogMsg("Refreshing navmesh for lot " + request.LotToLoad.GUID, "UpdateRequest", 512, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			LotManager.Instance.DirtyPathfindingForLot(request.LotToLoad.GUID);
			BuildModeRefreshManager.DontActuallyRefreshOwnedZones = false;
			BuildModeRefreshManager.IsZoneStateRefreshed = true;
			Logger<GameLoadingManager>.GetLogger()?.LogMsg("Done loading lot " + request.LotToLoad.GUID, "UpdateRequest", 518, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			request.ShouldWaitOneFrame = true;
			AutonomyManager.Instance.CheckToFillLotByTeleportingNPCs(request.LotToLoad);
			PlayerManager.Instance.Players[0].SetLayerInLot(request.LotToLoad.GUID, request.LotToLoad.Data.LayerOffset);
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
			BuildModeRefreshManager.ShouldSetLoadingFalse = true;
			request.CurrentPhase = GameLoadingPhase.WaitToSetTerrainDirty;
		}
		else if (request.CurrentPhase == GameLoadingPhase.WaitToSetTerrainDirty)
		{
			request.ShouldWaitOneFrame = true;
			request.CurrentPhase = GameLoadingPhase.WaitForTerrainToDestroyImpostor;
			TerrainManager.Instance.SetAllTerrain3DMeshesDirty();
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadTerrain)
		{
			request.CurrentPhase = GameLoadingPhase.WaitForTerrainToBeLoaded;
			BuildModeRefreshManager.IsClusterStateRefreshed = false;
			TerrainManager.Instance.SetAllTerrain3DMeshesDirty();
			TerrainManager.Instance.CanLoadTerrain = true;
		}
		else if (request.CurrentPhase == GameLoadingPhase.WaitForTerrainToBeLoaded)
		{
			if (!TerrainManager.Instance.IsOneChunkDirty() && TerrainMeshCreationManager.Instance.PendingRequestCount + TerrainMeshCreationManager.Instance.RunningRequestCount == 0)
			{
				PathfindingManager.Instance.CanUpdateNavmesh = true;
				request.CurrentPhase = GameLoadingPhase.LoadTerrainNavmesh;
				request.RefreshUI(request.OtherSteps * 0.3f);
			}
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadTerrainNavmesh)
		{
			if (!PathfindingManager.Instance.DirtyObjectLists.IsDone() || PathfindingManager.Instance.IsDirty)
			{
				request.GenericLoadingProfiler?.StopOneLevel();
				return;
			}
			request.RefreshUI(request.OtherSteps * 0.5f);
			request.CurrentPhase = GameLoadingPhase.LoadCharacters;
		}
		else if (request.CurrentPhase == GameLoadingPhase.LoadCharacters)
		{
			foreach (AssetCharacter character in CharacterManager.Instance.Characters)
			{
				AssetCharacterVisualData data2 = character.Visual.Data;
				if (data2 != null && character.IsVisualLoaded && (data2.IsTextureDirty || data2.IsMeshCompositionDirty))
				{
					Logger<GameLoadingManager>.GetLogger()?.LogMsg("Waiting to load character " + character.GUID + ": " + character.Data.FullName, "UpdateRequest", 574, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
					request.GenericLoadingProfiler?.StopOneLevel();
					return;
				}
			}
			SocialGroupData socialGroupData = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData;
			for (int l = 0; l < socialGroupData.SocialGroups.Count; l++)
			{
				SocialGroup socialGroup = socialGroupData.SocialGroups[l];
				socialGroup.CharactersInGroup.Clear();
				socialGroupData.DirtySocialGroup.Add(socialGroup);
			}
			Interactions interactions = Settings.Get<Interactions>();
			Actions actions = Settings.Get<Actions>();
			foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
			{
				foreach (AssetCharacterDataInteraction item2 in character2.Data.CurrentInteractionsInQueue)
				{
					InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item2.InteractionSettingGUID);
					if (interactionByGUID != null && !interactionByGUID.IsPlayerCancellable)
					{
						continue;
					}
					if (item2.State != AssetCharacterDataInteractionState.Running)
					{
						item2.State = AssetCharacterDataInteractionState.ToBeDeleted;
						continue;
					}
					foreach (CurrentAction currentAction in item2.CurrentActionList)
					{
						if (currentAction.State != AssetCharacterDataCurrentActionState.Running)
						{
							continue;
						}
						ActionUnit actionByGUID = actions.GetActionByGUID(currentAction.ActionSettingGUID);
						if (actionByGUID != null && actionByGUID.Outcomes != null)
						{
							try
							{
								CharacterManager.Instance.ProcessOutcomes(character2, item2, currentAction, actionByGUID, ActionTiming.Cancel);
								CharacterManager.Instance.ProcessOutcomes(character2, item2, currentAction, actionByGUID, ActionTiming.OnFinalDone);
							}
							catch (Exception)
							{
							}
						}
					}
					item2.State = AssetCharacterDataInteractionState.ToBeDeleted;
				}
				if (!PathfindingManager.IsPositionOnNavmesh(character2.Data.Position))
				{
					PathfindingManager.Instance.Unstuck(character2);
				}
				Vector3 eulerAngles = character2.Data.Rotation.eulerAngles;
				eulerAngles.x = 0f;
				eulerAngles.z = 0f;
				character2.Data.Rotation = Quaternion.Euler(eulerAngles);
			}
			request.RefreshUI(request.OtherSteps * 0.2f);
			request.CurrentPhase = GameLoadingPhase.ShowGame;
		}
		else if (request.CurrentPhase == GameLoadingPhase.ShowGame)
		{
			Resources.UnloadUnusedAssets();
			request.SpecificLoadingProfiler?.Start("Showing game", "UpdateRequest", 645, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
			HybridPlayer hybridPlayer3 = PlayerManager.Instance.HybridPlayer1;
			hybridPlayer3.HybridCamera.Camera.enabled = true;
			hybridPlayer3.UICameraData.renderType = CameraRenderType.Overlay;
			UI.Get<UILoadingScreen>(0).Hide();
			if (request.SpecialLotGUID != 0L)
			{
				SpecialLot currentSpecialLotData2 = LotManager.Instance.GetCurrentSpecialLotData();
				if (currentSpecialLotData2 != null && currentSpecialLotData2.StoryboardsToStart != null)
				{
					UlongAndGuid[] storyboardsToStart = currentSpecialLotData2.StoryboardsToStart;
					foreach (UlongAndGuid ulongAndGuid2 in storyboardsToStart)
					{
						StoryboardManager.Instance.Play(ulongAndGuid2);
					}
				}
			}
			if (request.ShowTutorial)
			{
				SavedGameManager.Instance.StartIntroduction();
			}
			else
			{
				SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.HybridPlayer1);
				LotManager.Instance.DeleteNonValidLoadedLots();
				if (request.FromNewGame)
				{
					SavedGameManager.Instance.StopIntroduction(stopTutorials: false);
				}
			}
			State = State.Game;
			request.OnGameLoaded?.Invoke();
			request.CurrentPhase = GameLoadingPhase.IsDone;
			request.SpecificLoadingProfiler?.StopOneLevel();
		}
		else if (request.CurrentPhase == GameLoadingPhase.IsDoneSpecialLot)
		{
			HybridCamera hybridCamera = PlayerManager.Instance.GetHybridPlayer(0).HybridCamera;
			HybridCameraFree freeCamera = hybridCamera.FreeCamera;
			Transform cameraTransform = hybridCamera.FreeCamera.CameraTransform;
			freeCamera.PositionBeforeSpecialLot = freeCamera.LookTarget.position;
			freeCamera.LookTarget.position = request.LotPosition;
			cameraTransform.transform.LookAt(freeCamera.LookTarget);
			request.CurrentPhase = GameLoadingPhase.IsDone;
		}
		else if (request.CurrentPhase == GameLoadingPhase.WaitForTerrainToDestroyImpostor)
		{
			if (!TerrainManager.Instance.IsOneChunkDirty() && TerrainMeshCreationManager.Instance.PendingRequestCount + TerrainMeshCreationManager.Instance.RunningRequestCount == 0)
			{
				if (request.IsVisit)
				{
					foreach (AssetCharacter character3 in CharacterManager.Instance.Characters)
					{
						if (character3.IsInImpostorLot && character3.Data.CurrentTownAutonomyTargetLot == request.LotToLoad.GUID)
						{
							character3.WaitingToLoadInLot = request.LotToLoad.GUID;
						}
					}
					UI.Get<UILoadingLot>(0).Hide();
				}
				else
				{
					HybridPlayer hybridPlayer4 = PlayerManager.Instance.HybridPlayer1;
					hybridPlayer4.HybridCamera.Camera.enabled = true;
					hybridPlayer4.UICameraData.renderType = CameraRenderType.Overlay;
					UI.Get<UILoadingScreen>(0).Hide();
					State = State.Game;
				}
				if (!request.LotToLoad.ForceImpostor)
				{
					request.LotToLoad.DestroyImpostor();
				}
				request.LotToLoad.ForceImpostor = false;
				request.CurrentPhase = GameLoadingPhase.IsDone;
			}
		}
		else if (request.CurrentPhase == GameLoadingPhase.WaitToUnstuckCharacters)
		{
			if (!PathfindingManager.Instance.DirtyObjectLists.IsDone() || PathfindingManager.Instance.IsDirty)
			{
				request.GenericLoadingProfiler?.StopOneLevel();
				return;
			}
			foreach (AssetCharacter character4 in CharacterManager.Instance.Characters)
			{
				if (CharacterManager.Instance.GetLotForCharacter(character4) == request.LotToLoad.GUID)
				{
					PathfindingManager.Instance.Unstuck(character4);
				}
			}
			request.CurrentPhase = GameLoadingPhase.IsDone;
		}
		request.GenericLoadingProfiler?.StopOneLevel();
	}

	private void SetupLotsToLoad(ulong townGUID, GameLoadingRequest request)
	{
		List<AssetSegmentDataZone> zones = AssetManager.Instance.GetAssetOfTypeInPackage<AssetLotPerimeters>(townGUID).Data.Zones;
		for (int i = 0; i < zones.Count; i++)
		{
			AssetSegmentDataLotSegmentZone lotData = zones[i].LotData;
			AssetLot assetLot = AssetManager.Instance.GetAsset(lotData.IsUsingProxyPremadeLot ? lotData.ProxyPremadeLotGUID : lotData.LotGUID) as AssetLot;
			if (assetLot == null && lotData.IsUsingProxyPremadeLot)
			{
				assetLot = AssetManager.Instance.GetAsset(lotData.LotGUID) as AssetLot;
				lotData.IsUsingProxyPremadeLot = false;
			}
			if (lotData.IsUsingProxyPremadeLot)
			{
				assetLot.IsProxyLot = true;
				assetLot.OverridePosition = zones[i].AveragePosition;
			}
			request.LotsToLoad.Add(assetLot);
		}
		AssetTown town = request.Town;
		AssetLot item = AssetManager.Instance.GetAsset(town.IsUsingProxyPremadeLot ? town.ProxyPremadeLotGUID : town.TownLotGUID) as AssetLot;
		request.LotsToLoad.Add(item);
		request.LotSteps = request.LotsToLoad.Count;
		if (request.ShowTutorial)
		{
			request.LotSteps += 1f;
		}
		request.OtherSteps = request.LotSteps * 0.4f;
	}

	private void LoadTown(GameLoadingRequest request)
	{
		AssetTown town = request.Town;
		if (town.Terrain == null)
		{
			CreateNewTerrain(town);
		}
		LoadTerrain(town);
		if (town.LotPerimeters == null)
		{
			((AssetLotPerimeters)AssetManager.Instance.CreateNewAssetFile(town.FilePath, "lotperimeters", town.GUID, "", 0uL)).IsSaveDirty = true;
		}
		else
		{
			LoadAssetSegmentData(town.LotPerimeters.Data, SegmentTypes.LotPerimeter);
		}
		if (town.Roads == null)
		{
			((AssetRoads)AssetManager.Instance.CreateNewAssetFile(town.FilePath, "roads", town.GUID, "", 0uL)).IsSaveDirty = true;
		}
		else
		{
			LoadAssetSegmentData(town.Roads.Data, SegmentTypes.Road);
		}
		if (town.TownLotGUID == 0L)
		{
			ulong newGUID = AssetManager.GetNewGUID();
			AssetManager.Instance.CreateNewAssetFile(town.FilePath, "lot", town.GUID, "TownLot", newGUID);
			town.TownLotGUID = newGUID;
			AssetManager.Instance.WriteMetaFile(town);
		}
		SetupLotsToLoad(town.GUID, request);
	}

	private void CreateNewTerrain(AssetTown assetTown)
	{
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		AssetTerrain assetTerrain = (AssetTerrain)AssetManager.Instance.CreateNewAssetFile(assetTown.FilePath, "terrain", assetTown.GUID, "", 0uL);
		assetTerrain.Data.PointCountByChunk = terrain.NewGamePointCountByChunk;
		assetTerrain.Data.PointSpacing = terrain.NewGamePointSpacing;
		assetTerrain.Data.SplatMapPixels = terrain.NewGameSplatMapPixels;
		assetTerrain.Data.Terrain3DMeshPointCountByChunk = terrain.Terrain3DMeshPointCountByChunk;
		for (int i = 0; i < terrain.NewGameChunkCount.x; i++)
		{
			for (int j = 0; j < terrain.NewGameChunkCount.y; j++)
			{
				AssetTerrainChunkData item = TerrainManager.CreateNewTerrainChunkData(new int2(i, j), terrain.NewGamePointCountByChunk);
				assetTerrain.Data.Chunks.Add(item);
			}
		}
		assetTerrain.IsSaveDirty = true;
		assetTerrain.TriggerSave();
	}

	private void LoadTerrain(AssetTown town)
	{
		AssetTerrainData data = town.Terrain.Data;
		TerrainManager.Instance.LoadTerrain(data);
		LakeManager.Instance.LoadLakes();
	}

	private void LoadAssetSegmentData(AssetSegmentData assetSegmentData, SegmentTypes segmentType)
	{
		Dictionary<int, NodeObject> dictionary = new Dictionary<int, NodeObject>();
		foreach (AssetSegmentDataNode node in assetSegmentData.Nodes)
		{
			NodeObject nodeObject = NodeManager.Instance.CreateNodeObject(segmentType, -1);
			nodeObject.Position = node.Position;
			if (segmentType == SegmentTypes.LotPerimeter)
			{
				nodeObject.Position = new Vector3(nodeObject.Position.x, 0.02f, nodeObject.Position.z);
			}
			nodeObject.InstanceID = node.InstanceID;
			dictionary.Add(node.InstanceID, nodeObject);
			NodeManager.Instance.AllNodes.AddUnique(nodeObject);
		}
		Dictionary<int, SegmentObject> dictionary2 = new Dictionary<int, SegmentObject>();
		foreach (AssetSegmentDataSegment segment in assetSegmentData.Segments)
		{
			SegmentObject segmentObject = SegmentManager.Instance.CreateSegmentObject(segmentType, 0, 0, 0, -1, WallHeightType.FullWall, 0);
			segmentObject.NodeA = dictionary[segment.NodeAInstanceID];
			segmentObject.NodeA.ConnectedSegments.Add(segmentObject);
			segmentObject.NodeB = dictionary[segment.NodeBInstanceID];
			segmentObject.NodeB.ConnectedSegments.Add(segmentObject);
			segmentObject.InstanceID = segment.InstanceID;
			segmentObject.Position = segmentObject.NodeA.Position;
			SegmentManager.Instance.AllSegments.AddUnique(segmentObject);
			SegmentManager.Instance.DirtyPoints.AddUnique(segmentObject);
			SegmentManager.Instance.DirtyMeshes.AddUnique(segmentObject);
			if (segment.QuadraticBezierPosition != Vector3.zero)
			{
				segmentObject.IsCurved = true;
				segmentObject.CurveControlPoint = segment.QuadraticBezierPosition;
			}
			dictionary2.Add(segment.InstanceID, segmentObject);
		}
		foreach (AssetSegmentDataZone zone in assetSegmentData.Zones)
		{
			ZoneObject zoneObject = ZoneManager.Instance.CreateZone(segmentType, 0);
			zoneObject.AveragePosition = zone.AveragePosition;
			zoneObject.SurfaceArea = zone.SurfaceArea;
			zoneObject.InstanceID = zone.InstanceID;
			ZoneManager.Instance.AllZones.AddUnique(zoneObject);
			bool flag = true;
			foreach (AssetSegmentDataZoneSegment segmentInstanceID in zone.SegmentInstanceIDs)
			{
				if (dictionary.ContainsKey(segmentInstanceID.FirstNodeEntityInstanceID) && dictionary2.ContainsKey(segmentInstanceID.SegmentEntityInstanceID))
				{
					zoneObject.Segments.Add(new ZoneSegment
					{
						FirstNode = dictionary[segmentInstanceID.FirstNodeEntityInstanceID],
						FromAToB = segmentInstanceID.FromAToB,
						Segment = dictionary2[segmentInstanceID.SegmentEntityInstanceID]
					});
					continue;
				}
				flag = false;
				break;
			}
			if (!flag)
			{
				ZoneManager.Instance.AllZones.Remove(zoneObject);
				continue;
			}
			zoneObject.Position = zoneObject.Segments[0].FirstNode.Position;
			if (segmentType == SegmentTypes.LotPerimeter && zone.LotData != null)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = zoneObject as LotPerimeterZoneObject;
				lotPerimeterZoneObject.Description = zone.LotData.Description;
				lotPerimeterZoneObject.LotGUID = zone.LotData.LotGUID;
				lotPerimeterZoneObject.FrontSegmentIndex = zone.LotData.FrontSegmentIndex;
				lotPerimeterZoneObject.CameraPositionForThumbnail = zone.LotData.CameraPositionForThumbnail;
				lotPerimeterZoneObject.CameraRotationForThumbnail = zone.LotData.CameraRotationForThumbnail;
				if (lotPerimeterZoneObject.LotGUID == 0L)
				{
					lotPerimeterZoneObject.LotGUID = AssetManager.GetNewGUID();
					TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
				}
				lotPerimeterZoneObject.IsUsingProxyPremadeLot = zone.LotData.IsUsingProxyPremadeLot;
				lotPerimeterZoneObject.ProxyPremadeLotGUID = zone.LotData.ProxyPremadeLotGUID;
				if (!lotPerimeterZoneObject.IsUsingProxyPremadeLot && AssetManager.Instance.GetAsset(lotPerimeterZoneObject.LotGUID) == null)
				{
					AssetManager.Instance.CreateNewAssetFile(TownManager.Instance.CurrentTown.FilePath, "lot", TownManager.Instance.CurrentTown.GUID, lotPerimeterZoneObject.LotGUID.ToString(), lotPerimeterZoneObject.LotGUID);
				}
				lotPerimeterZoneObject.DisplayName = zone.LotData.DisplayName;
			}
		}
	}

	protected override bool IsCompleted(GameLoadingRequest request)
	{
		if (request.PrintBenchmark && request.CurrentPhase == GameLoadingPhase.IsDone)
		{
			request.GenericLoadingProfiler?.StopOneLevel();
			request.SpecificLoadingProfiler?.WriteToFile("Paralives Save Loading Benchmark" + Time.fixedTime);
			request.GenericLoadingProfiler?.PrintAll();
		}
		return request.CurrentPhase == GameLoadingPhase.IsDone;
	}
}
