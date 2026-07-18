using UnityEngine;

public class GameObjectRigLoadingManager : RequestManagerBase<GameObjectRigLoadingRequest>
{
	public static GameObjectRigLoadingManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		base.transform.position = new Vector3(0f, -1000f, 0f);
	}

	public int CreateRequest(AssetData asset, bool isAddressable, bool async = false)
	{
		GameObjectRigLoadingRequest gameObjectRigLoadingRequest = CreateRequest();
		gameObjectRigLoadingRequest.AssetData = asset as AssetRig;
		gameObjectRigLoadingRequest.IsAddressable = isAddressable;
		if (!async)
		{
			ForceRunRequest(gameObjectRigLoadingRequest.RequestID);
		}
		return gameObjectRigLoadingRequest.RequestID;
	}

	protected override bool IsCompleted(GameObjectRigLoadingRequest request)
	{
		return request.IsDone;
	}

	protected override void RunRequest(GameObjectRigLoadingRequest request)
	{
		request.LoadRig();
	}
}
