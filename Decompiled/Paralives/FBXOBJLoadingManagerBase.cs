using TriLibCore;
using TriLibCore.Mappers;
using UnityEngine;

public class FBXOBJLoadingManagerBase<T> : RequestManagerBase<FBXOBJLoadRequest> where T : class
{
	public MaterialMapper MaterialMapper;

	public static T Instance { get; private set; }

	private void Awake()
	{
		Instance = this as T;
		base.transform.position = new Vector3(0f, -1000f, 0f);
	}

	public int CreateRequest(AssetData asset, bool async = true)
	{
		FBXOBJLoadRequest fBXOBJLoadRequest = CreateRequest();
		fBXOBJLoadRequest.AssetData = asset;
		fBXOBJLoadRequest.Async = async;
		fBXOBJLoadRequest.ParentTransform = base.gameObject;
		fBXOBJLoadRequest.MaterialMapper = MaterialMapper;
		if (!async)
		{
			ForceRunRequest(fBXOBJLoadRequest.RequestID);
		}
		return fBXOBJLoadRequest.RequestID;
	}

	protected override void RunRequest(FBXOBJLoadRequest request)
	{
		request.ActionSetAssetLoaderOptions += SetAssetLoaderOptions;
		request.StartLoading();
	}

	protected override bool IsCompleted(FBXOBJLoadRequest request)
	{
		return request.IsDone;
	}

	public virtual void SetAssetLoaderOptions(AssetLoaderOptions assetLoaderOptions, FBXOBJLoadRequest request)
	{
	}
}
