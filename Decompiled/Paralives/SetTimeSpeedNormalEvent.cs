public class SetTimeSpeedNormalEvent : ParaMessageSystem<MessageSetTimeSpeedNormal>
{
	public override void UpdateMessage(MessageSetTimeSpeedNormal message)
	{
		ParaTime.SetTimeSpeed(0);
	}
}
