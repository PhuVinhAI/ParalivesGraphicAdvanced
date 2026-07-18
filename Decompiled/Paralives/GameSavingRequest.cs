using Setting;

public class GameSavingRequest : RequestBase
{
	public GameSavingPhase CurrentPhase;

	public bool FromAutoSave;

	public bool CopySaveAsDefaultTown;

	public bool PrintSavingSteps;

	public float FileSavingBudget;

	public bool ShouldQuitAfterwards;

	public bool ShouldMainMenuAfterwards;

	public int LoadingFloatingTextID;

	public bool UseImpostors;

	public LotTypes LotTypeSetting;

	public ulong TownLotGUID;

	public (AssetData[] assets, int count) LotsToSave;

	public int LotsSaved;

	public AssetLot CurrentLot;

	public bool IsCurrentLotOwned;

	public bool DoesCurrentLotTypeGeneratesImpostors;

	public AssetTown CurrentTown;

	public int CharactersSaved;

	public (AssetData[] assets, int count) AssetsToSave;

	public int AssetsSaved;

	public bool WaitingToUnloadAssets;
}
