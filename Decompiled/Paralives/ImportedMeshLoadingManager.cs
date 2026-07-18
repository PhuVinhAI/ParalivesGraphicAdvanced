public class ImportedMeshLoadingManager : RequestManagerBase<ImportedMeshLoadingRequest>
{
	public static ImportedMeshLoadingManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public int CreateRequest(AssetMesh assetMesh, bool async = true)
	{
		ImportedMeshLoadingRequest importedMeshLoadingRequest = CreateRequest();
		importedMeshLoadingRequest.AssetMesh = assetMesh;
		importedMeshLoadingRequest.Async = async;
		if (!async)
		{
			ForceRunRequest(importedMeshLoadingRequest.RequestID);
		}
		return importedMeshLoadingRequest.RequestID;
	}

	protected override void RunRequest(ImportedMeshLoadingRequest request)
	{
		request.StartLoading();
	}

	protected override bool IsCompleted(ImportedMeshLoadingRequest request)
	{
		if (!request.IsSynchronousDone)
		{
			if (request.IsAsynchronousStarted)
			{
				return request.ThreadLoadMeshFile.IsComplete;
			}
			return false;
		}
		return true;
	}
}
