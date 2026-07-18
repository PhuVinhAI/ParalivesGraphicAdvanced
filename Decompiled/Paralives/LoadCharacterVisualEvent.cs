public class LoadCharacterVisualEvent : ParaMessageSystem<MessageLoadCharacterVisual>
{
	public override void UpdateMessage(MessageLoadCharacterVisual message)
	{
		CharacterManager.Instance.ReloadCharacterVisual(message.CharacterGUID);
	}
}
