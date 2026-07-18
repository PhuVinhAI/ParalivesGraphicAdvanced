using UnityEngine;

public class UnloadGameEvent : ParaMessageSystem<MessageUnloadGame>
{
	public override void UpdateMessage(MessageUnloadGame message)
	{
		UnloadGame();
	}

	public static void UnloadGame()
	{
		if (PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			SavedGameManager.Instance.StopIntroduction();
		}
		LotManager.Instance.DeleteNonValidLoadedLots();
		ZoneManager.Instance.DestroyAllZones();
		PlayerManager.Instance.ResetAllPlayers();
		TerrainFootprintManager.Instance.UnloadTerrainFootprint();
		TerrainManager.Instance.UnloadTerrain();
		CharacterManager.Instance.ClearAllCharacters();
		AstronomyManager.Instance.ClearStars();
		WidgetManager.Instance.DestroyAllWidgets();
		ItemManager.Instance.DestroyAllItems();
		NodeManager.Instance.DestroyAllNodes();
		SegmentManager.Instance.DestroyAllSegments();
		SavedGameManager.Instance.UnloadCurrentGame();
		ParticleManager.Instance.DestroyAllParticleEffects();
		NotificationManager.Instance.ClearAllNotifications();
		PathfindingManager.Instance.ClearAll();
		LotManager.Instance.ClearAllLoadedLots();
		TownManager.Instance.UnloadCurrentTown();
		WallHeightManager.Instance.Reset();
		ItemFadingManager.Instance.OnUnloadGame();
		PathRendererManager.Instance.OnUnloadGame();
		AuraManager.Instance.OnUnloadGame();
		ScrollingEnvironmentManager.Instance.OnUnloadGame();
		TrainTrackManager.Instance.OnUnloadGame();
		StoryboardManager.Instance.StopAllStoryboards();
		GoalsManager.Instance.ClearRequests();
		BuildModeRefreshManager.Reset();
		PlayerManager.Instance.HybridPlayer1.CharacterVisualInEdition.ResetObjects();
		UI.Get<UIDeveloperTools>(0).UICheatCommands.ClearAll();
		if (!UIManager.FromPrefabEditor)
		{
			UI.Instance.ClearInstanciedUIs();
		}
		TerrainManager.Instance.CanLoadTerrain = false;
		PathfindingManager.Instance.CanUpdateNavmesh = false;
		UIManager.FromPrefabEditor = false;
		GameLoadingManager.State = State.MainMenu;
		ParaTime.IsPausedByPlayer = false;
		ParaTime.TimeSpeedIndex = 0;
		Resources.UnloadUnusedAssets();
		SavedGameManager.Instance.CleanupSaves();
	}
}
