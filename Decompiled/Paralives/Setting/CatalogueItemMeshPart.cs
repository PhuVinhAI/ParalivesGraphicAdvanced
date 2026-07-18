namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CatalogueItemMeshPart
{
	[AlwaysHidden]
	public ulong GUID;

	public int MeshReferenceIndex;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong IconOverrideGUID;

	[SettingItemReference(typeof(ItemAlternateMeshGroups), "AlternateMeshGroups", true)]
	public ulong AlternateMeshGroup;

	public bool UsesIndexOfAnotherMeshGroup;

	[VisibilityBasedOnBoolField("UsesIndexOfAnotherMeshGroup", true)]
	public int IndexOfAnotherMeshGroup;

	public ItemAlternateMesh[] GetAlternateMeshes()
	{
		return Settings.Get<ItemAlternateMeshGroups>().GetGroupByGUID(AlternateMeshGroup).AlternateMeshes;
	}
}
