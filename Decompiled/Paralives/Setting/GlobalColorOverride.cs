using System;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class GlobalColorOverride
{
	[AlwaysHidden]
	public ulong GUID;

	public ContextRequirement[] Requirements;

	public ColorAndGuid[] OverrideColors;
}
