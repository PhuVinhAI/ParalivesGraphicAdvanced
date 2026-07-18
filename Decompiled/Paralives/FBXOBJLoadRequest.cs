using TriLibCore;
using TriLibCore.Mappers;
using UnityEngine;

public class FBXOBJLoadRequest : RequestBase
{
	public delegate void OnSetAssetLoaderOptions(AssetLoaderOptions assetLoaderOptions, FBXOBJLoadRequest request);

	public AssetData AssetData;

	public bool Async;

	public GameObject ParentTransform;

	public MaterialMapper MaterialMapper;

	public float _progress { get; set; }

	public bool IsDone { get; private set; }

	public GameObject RootGameObject { get; set; }

	public event OnSetAssetLoaderOptions ActionSetAssetLoaderOptions;

	public AssetUnloader GetAssetUnloader()
	{
		return RootGameObject.GetComponent<AssetUnloader>();
	}

	public void StartLoading()
	{
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		assetLoaderOptions.MaterialMappers = new MaterialMapper[1] { MaterialMapper };
		assetLoaderOptions.ImportMaterials = false;
		assetLoaderOptions.ForceGCCollectionWhileLoading = false;
		assetLoaderOptions.UseUnityNativeNormalCalculator = true;
		this.ActionSetAssetLoaderOptions?.Invoke(assetLoaderOptions, this);
		if (Async)
		{
			AssetLoader.LoadModelFromFile(AssetData.FilePath, OnMeshLoad, OnLoadComplete, null, OnError, ParentTransform, assetLoaderOptions);
		}
		else
		{
			OnLoadComplete(AssetLoader.LoadModelFromFileNoThread(AssetData.FilePath, OnError, ParentTransform, assetLoaderOptions));
		}
	}

	private void OnError(IContextualizedError obj)
	{
		Debug.LogError($"An error ocurred while loading your model {AssetData.FileName}: {obj.GetInnerException()}");
	}

	private void OnMeshLoad(AssetLoaderContext assetLoaderContext)
	{
	}

	private void OnLoadComplete(AssetLoaderContext assetLoaderContext)
	{
		RootGameObject = assetLoaderContext.RootGameObject;
		IsDone = true;
	}
}
