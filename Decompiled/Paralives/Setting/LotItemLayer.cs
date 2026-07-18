namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class LotItemLayer
{
	public bool Enabled = true;

	public ulong GUID;

	public string DisplayName;

	public ContextRequirement[] VisibilityRequirements;
}
