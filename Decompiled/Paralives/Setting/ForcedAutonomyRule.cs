namespace Setting;

public class ForcedAutonomyRule : AutonomyRule
{
	public bool IsDisablableInSettings;

	public float CooldownTime = 20f;

	public bool OnlyInjectInteractionIfIdleAutonomyIsOn;

	public HasToExecuteEveryFrame HasToExecuteEveryFrame;
}
