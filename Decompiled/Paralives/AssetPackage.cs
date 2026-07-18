public class AssetPackage : AssetData
{
	public override bool IsPackageFolderAsset => true;

	public override void Unload()
	{
		if (base.IsLoaded)
		{
			base.Unload();
			AssetManager.Instance.UnloadAssetPackage(GUID);
		}
	}

	public override void TriggerLoadProcess()
	{
		base.TriggerLoadProcess();
		if (!base.IsLoaded)
		{
			base.IsLoaded = true;
			AssetManager.Instance.LoadAssetPackage(GUID);
		}
	}
}
