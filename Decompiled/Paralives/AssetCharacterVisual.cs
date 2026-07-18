public class AssetCharacterVisual : AssetJSONBase<AssetCharacterVisualData>
{
	public const string CharacterVisualFileExtension = "charactervisual";

	public override AssetType AssetType => AssetType.CharacterVisual;

	protected override void OnJSONLoaded()
	{
		base.OnJSONLoaded();
	}
}
