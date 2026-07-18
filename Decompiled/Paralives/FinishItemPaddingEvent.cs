using UnityEngine;

public class FinishItemPaddingEvent : ParaMessageSystem<MessageFinishItemPadding>
{
	public override void UpdateMessage(MessageFinishItemPadding message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (!(itemSelected == null))
		{
			Vector3 originalPadding = itemSelected.MeshReferences[message.MeshGUID].OriginalPadding;
			UndoRedoManager.Instance.AddAction(new ChangeItemPaddingAction
			{
				Item = itemSelected,
				OldPadding = originalPadding,
				NewPadding = itemSelected.MeshReferences[message.MeshGUID].CurrentPadding,
				MeshGUID = message.MeshGUID
			}, player.PlayerIndex);
			itemSelected.MeshReferences[message.MeshGUID].OriginalPadding = itemSelected.MeshReferences[message.MeshGUID].CurrentPadding;
		}
	}
}
