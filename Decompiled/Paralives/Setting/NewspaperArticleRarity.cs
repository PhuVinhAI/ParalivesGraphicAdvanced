namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class NewspaperArticleRarity
{
	public ulong GUID;

	public string DisplayName;

	public bool IsFallbackIfNoOtherArticles;

	public bool IsForced;

	[VisibilityBasedOnBoolField("IsForced", false)]
	public int Weight;
}
