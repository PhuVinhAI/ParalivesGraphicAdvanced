public class AssetLotPerimeters : AssetJSONBase<AssetSegmentData>
{
	public const string LotPerimetersFileExtension = "lotperimeters";

	public override AssetType AssetType => AssetType.LotPerimeters;

	public override bool LoadAtStart => true;
}
