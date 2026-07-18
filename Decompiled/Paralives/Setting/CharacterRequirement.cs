namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CharacterRequirement
{
	public ulong GUID;

	public string DisplayName;

	public ContextRequirement[] ContextRequirements;
}
