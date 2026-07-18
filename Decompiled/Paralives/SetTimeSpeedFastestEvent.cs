public class SetTimeSpeedFastestEvent : ParaMessageSystem<MessageSetTimeSpeedFastest>
{
	public override void UpdateMessage(MessageSetTimeSpeedFastest message)
	{
		ParaTime.SetTimeSpeed(2);
	}
}
