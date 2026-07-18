using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

internal static class IDTransformer
{
	private static string TransformModPaths(IResourceLocation location)
	{
		if (location.ResourceType == typeof(IAssetBundleResource))
		{
			return AssetManager.Instance.GetAddressableCatalogPathByBundleName(location.InternalId);
		}
		return location.InternalId;
	}

	[RuntimeInitializeOnLoadMethod]
	private static void SetInternalIdTransform()
	{
		Addressables.InternalIdTransformFunc = TransformModPaths;
	}
}
