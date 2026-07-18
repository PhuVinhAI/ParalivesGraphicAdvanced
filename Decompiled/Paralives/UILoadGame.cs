using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UILoadGame : UIWindow
{
	[Header("References")]
	public UIList ItemList;

	private List<AssetSavedGame> _cachedSavedGamesAssetList = new List<AssetSavedGame>();

	private Dictionary<string, List<AssetSavedGame>> _cachedAutoSaveList = new Dictionary<string, List<AssetSavedGame>>();

	private List<AssetSavedGame> _emptyList = new List<AssetSavedGame>();

	public bool CanClick { get; set; }

	private void Update()
	{
		if (base.IsVisible)
		{
			RefreshSavedGamesUIList();
		}
	}

	private void RefreshSavedGamesUIList()
	{
		int num = 0;
		foreach (AssetSavedGame cachedSavedGamesAsset in _cachedSavedGamesAssetList)
		{
			ItemList.GetItemAtIndex<UILoadGameItem>(num).Init(this, cachedSavedGamesAsset, num, _cachedAutoSaveList.ContainsKey(cachedSavedGamesAsset.FilePath) ? _cachedAutoSaveList[cachedSavedGamesAsset.FilePath] : _emptyList);
			num++;
		}
		ItemList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	protected override void OnShow()
	{
		base.OnShow();
		CanClick = true;
		RefreshCachedSavedGameAssetList();
	}

	public void RefreshCachedSavedGameAssetList()
	{
		_cachedSavedGamesAssetList.Clear();
		_cachedAutoSaveList.Clear();
		(AssetData[], int) assetsOfTypeInPackage = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetSavedGame>(ModManager.Instance.MySavedGamesMod.GUID);
		for (int i = 0; i < assetsOfTypeInPackage.Item2; i++)
		{
			AssetSavedGame assetSavedGame = (AssetSavedGame)assetsOfTypeInPackage.Item1[i];
			if (assetSavedGame.IsAutosave)
			{
				string key = assetSavedGame.FilePathNoName + assetSavedGame.FileNameNoExtension.Substring(0, assetSavedGame.FileNameNoExtension.IndexOf(" (autosave")) + "." + assetSavedGame.FileExtension;
				if (!_cachedAutoSaveList.ContainsKey(key))
				{
					_cachedAutoSaveList.Add(key, new List<AssetSavedGame>());
				}
				_cachedAutoSaveList[key].Add(assetSavedGame);
			}
			else
			{
				_cachedSavedGamesAssetList.Add(assetSavedGame);
			}
		}
		_cachedSavedGamesAssetList = _cachedSavedGamesAssetList.OrderByDescending((AssetSavedGame o) => o.LastSaveTime).ToList();
	}

	public override void Back()
	{
		Hide();
	}
}
