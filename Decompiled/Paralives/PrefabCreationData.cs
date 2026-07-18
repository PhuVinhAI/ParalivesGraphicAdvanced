public class PrefabCreationData
{
	public string NewPrefabName = "";

	[AssetInspector(AssetType.Prefab, ShowEditButton = false)]
	public ulong PrefabToCopy;
}
