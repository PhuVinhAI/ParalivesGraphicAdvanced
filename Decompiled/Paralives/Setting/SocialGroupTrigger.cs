using System;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class SocialGroupTrigger
{
	public enum Triggers
	{
		None,
		IfAnyoneLeave,
		IfAlone
	}

	[AlwaysHidden]
	public ulong GUID;

	public Triggers Trigger;

	public Outcome[] Outcomes;
}
