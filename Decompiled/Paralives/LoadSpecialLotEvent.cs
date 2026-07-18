public class LoadSpecialLotEvent : ParaMessageSystem<MessageLoadSpecialLot>
{
	public override void UpdateMessage(MessageLoadSpecialLot message)
	{
		LotManager.Instance.LoadSpecialLot(message.LotGUID);
	}
}
