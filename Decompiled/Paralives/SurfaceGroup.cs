[ClassGUID("GUID", "DisplayName", "")]
public class SurfaceGroup
{
	public ulong GUID;

	[TranslatedText("SurfaceGroup_", "")]
	public string DisplayName;

	public string TranslationKey => "SurfaceGroup_" + DisplayName;
}
