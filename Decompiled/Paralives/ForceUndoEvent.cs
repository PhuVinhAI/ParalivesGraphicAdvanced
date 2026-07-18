public class ForceUndoEvent : ParaMessageSystem<MessageForceUndo>
{
	public override void UpdateMessage(MessageForceUndo message)
	{
		int num = -1;
		num = ((message.PlayerIndex == -1) ? UndoRedoManager.Instance.LastActedPlayer : message.PlayerIndex);
		Player player = PlayerManager.Instance.GetHybridPlayer(num).Player;
		int targetActionID = UndoRedoManager.Instance.GetTargetActionID(num, undo: true);
		if (targetActionID != int.MinValue)
		{
			UndoRedoManager.Instance.UndoRedoActions(num, targetActionID, undo: true, changeMoney: false);
			UndoRedoManager.Instance.CleanupActionsBetweenIDs(num, targetActionID, targetActionID + 1);
			player.UndoRedo.ActionCursor = targetActionID;
		}
	}
}
