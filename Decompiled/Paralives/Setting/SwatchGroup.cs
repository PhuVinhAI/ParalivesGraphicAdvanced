namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SwatchGroup
{
	public ulong GUID;

	public string DisplayName;

	public ColorsVisibility ColorsVisibility = ColorsVisibility.Color1 | ColorsVisibility.Color2 | ColorsVisibility.Color3 | ColorsVisibility.Color4 | ColorsVisibility.Color5 | ColorsVisibility.Color6;
}
