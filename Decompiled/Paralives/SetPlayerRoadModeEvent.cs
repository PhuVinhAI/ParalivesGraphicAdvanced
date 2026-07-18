public class SetPlayerRoadModeEvent : ParaMessageSystem<MessageSetPlayerRoadMode>
{
	public override void UpdateMessage(MessageSetPlayerRoadMode message)
	{
		PlayerManager.Instance.Players[message.PlayerIndex].State = GameStates.PlaceSegment;
		PlayerManager.Instance.Players[message.PlayerIndex].CurrentSegmentType = SegmentTypes.Road;
	}
}
