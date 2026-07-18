namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PostureScorings
{
	public ulong GUID;

	public string DisplayName;

	public PostureScoring[] Scorings = new PostureScoring[0];
}
