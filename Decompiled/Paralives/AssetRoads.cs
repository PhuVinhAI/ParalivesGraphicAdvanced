public class AssetRoads : AssetJSONBase<AssetSegmentData>
{
	public const string RoadsFileExtension = "roads";

	public override AssetType AssetType => AssetType.Roads;

	public override bool LoadAtStart => true;
}
