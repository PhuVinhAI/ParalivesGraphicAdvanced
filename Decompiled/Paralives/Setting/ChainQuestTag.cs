namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ChainQuestTag
{
	public ulong GUID;

	public string DisplayName;

	public bool CanResetUponCompletion;

	[VisibilityBasedOnBoolField("CanResetUponCompletion", true)]
	[Minutes(true)]
	public float ResetAfterTime;
}
