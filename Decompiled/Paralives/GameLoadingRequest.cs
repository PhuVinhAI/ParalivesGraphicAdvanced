using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GameLoadingRequest : RequestBase
{
	public GameLoadingPhase CurrentPhase;

	public ulong SaveGameGUID;

	public float ItemLoadingBudget;

	public bool ShowTutorial;

	public bool OnlyLoadTutorial;

	public bool FromNewGame;

	public bool PrintBenchmark;

	public AssetTown Town;

	public Action OnGameLoaded;

	public List<AssetLot> LotsToLoad = new List<AssetLot>();

	public AssetLot LotToLoad;

	public bool IsCurrentLotImpostor;

	public bool IsVisit;

	public int ItemsLoaded;

	public bool OnlyLoadLot;

	public ulong SpecialLotGUID;

	public bool ShouldWaitOneFrame = true;

	public SpecialLot SpecialLot;

	public Vector3 LotPosition;

	public float LotSteps;

	public float OtherSteps;

	public ulong LotItemLayerToLoad;

	public bool LoadAllLotItemLayers;

	public List<ulong> ValidLotLayers = new List<ulong>();

	public List<AssetLotDataItem> LotItemsToRemove = new List<AssetLotDataItem>();

	public CodeProfiler SpecificLoadingProfiler;

	public CodeProfiler GenericLoadingProfiler;

	public void StartBenchmark()
	{
		SpecificLoadingProfiler = new CodeProfiler();
		GenericLoadingProfiler = new CodeProfiler();
		GenericLoadingProfiler?.Start("Whole loading process", "StartBenchmark", 983, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\GameLoadingManager.cs");
	}

	public void RefreshUI(float progress)
	{
		UI.Get<UILoadingScreen>(0).ProgressBar.fillAmount += progress / (LotSteps + OtherSteps);
	}
}
