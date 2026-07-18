public class SetTimeSpeedFastEvent : ParaMessageSystem<MessageSetTimeSpeedFast>
{
	public override void UpdateMessage(MessageSetTimeSpeedFast message)
	{
		ParaTime.SetTimeSpeed(1);
	}
}
