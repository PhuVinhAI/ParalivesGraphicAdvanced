using UnityEngine;

public class TownManager : MonoBehaviour
{
	public ulong CurrentTownGUID => SavedGameManager.Instance.CurrentSavedGame.Data.CurrentTownGUID;

	public AssetTown CurrentTown => (AssetTown)AssetManager.Instance.GetAsset(CurrentTownGUID);

	public bool HasCurrentTown
	{
		get
		{
			if (SavedGameManager.Instance.HasLoadedSavedGame && CurrentTownGUID != 0L)
			{
				return CurrentTown != null;
			}
			return false;
		}
	}

	public static TownManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public void LoadTown(ulong townGUID)
	{
		SavedGameManager.Instance.CurrentSavedGame.Data.CurrentTownGUID = townGUID;
		CurrentTown.TriggerLoadProcess();
	}

	public void CreateNewEmptyTown(string townName)
	{
		UnloadCurrentTown();
		AssetTown assetTown = (AssetTown)AssetManager.Instance.CreateNewAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, "town", SavedGameManager.Instance.CurrentSavedGameGUID);
		assetTown.Name = townName;
		AssetManager.Instance.WriteMetaFile(assetTown);
		LoadTown(assetTown.GUID);
	}

	public void UnloadCurrentTown()
	{
		if (HasCurrentTown)
		{
			CurrentTown.Unload();
		}
	}
}
