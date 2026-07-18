using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetAddressableCatalog : AssetData
{
	public const string AddressableCatalogExtension = "catalog";

	public List<string> AvailableAssets = new List<string>();

	public override AssetType AssetType => AssetType.AddressableCatalog;

	public override bool IsReimportable => true;

	protected override bool AlwaysLoadAtStart => true;

	public override bool IsReimportNeeded()
	{
		return !File.Exists(base.ImportFilePath);
	}

	public override void TriggerLoadProcess()
	{
		base.TriggerLoadProcess();
		if (!base.IsLoaded)
		{
			if (IsReimportNeeded())
			{
				Reimport();
			}
			base.IsLoaded = true;
			AsyncOperationHandle<IResourceLocator> asyncOperationHandle = Addressables.LoadContentCatalogAsync(base.ImportFilePath);
			asyncOperationHandle.Completed += OnAddressableCatalogLoaded;
		}
	}

	private void OnAddressableCatalogLoaded(AsyncOperationHandle<IResourceLocator> addressableCatalogLoadedHandle)
	{
		AddressableJSONData addressableJSONData = JsonUtility.FromJson<AddressableJSONData>(File.ReadAllText(base.ImportFilePath));
		foreach (string internalId in addressableJSONData.m_InternalIds)
		{
			AvailableAssets.Add(internalId);
		}
		foreach (string internalId2 in addressableJSONData.m_InternalIds)
		{
			AssetManager.Instance.RegisterAsset(internalId2, 0uL, autoLoad: true, GUID);
		}
	}

	public override void Reimport()
	{
		string text = File.ReadAllText(base.FilePath);
		text = text.Replace("BuiltAddressables\\\\defaultlocalgroup_assets_all.bundle", GUID.ToString());
		text = text.Replace("BuiltAddressables\\\\default_assets_all.bundle", GUID.ToString());
		text = text.Replace("BuiltAddressables\\\\defaultlocalgroup_unitybuiltinshaders.bundle", "defaultlocalgroup_unitybuiltinshaders.bundle");
		AssetManager.WriteAllText(base.ImportFilePath, text);
	}
}
