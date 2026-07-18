public class UnloadCharacterVisualEvent : ParaMessageSystem<MessageUnloadCharacterVisual>
{
	public override void UpdateMessage(MessageUnloadCharacterVisual message)
	{
		CharacterManager.Instance.UnloadCharacterVisual(message.CharacterGUID);
	}
}
