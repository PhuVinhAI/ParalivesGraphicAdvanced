namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Credit
{
	public ulong GUID;

	[TranslatedText("Credit_", "")]
	public string DisplayName;

	public CreditType Type;

	[VisibilityBasedOnEnumField("Type", new int[] { 1, 2 }, false, false)]
	[AssetInspector(AssetType.Text)]
	public ulong TextFile;

	[VisibilityBasedOnEnumField("Type", 2, false, false)]
	public int NumberOfLinesPerUIItem = 1;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public string Names;
}
