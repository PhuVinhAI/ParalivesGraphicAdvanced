using UnityEngine;

public class DeletePrefabEditorObjectEvent : ParaMessageSystem<MessageDeletePrefabEditorObject>
{
	public override void UpdateMessage(MessageDeletePrefabEditorObject message)
	{
		GameObject gameObject = message.ItemToDelete;
		if (gameObject == null)
		{
			gameObject = ItemManager.Instance.ItemInEdition;
		}
		if (!(gameObject == ItemManager.Instance.ItemInEditionRoot.gameObject))
		{
			GameObject gameObject2 = gameObject.transform.parent.gameObject;
			Object.Destroy(gameObject);
			ItemManager.Instance.ItemInEdition = gameObject2;
			UI.Get<UIPrefabEditor>(message.PlayerIndex).Hierarchy.DeleteAllHierarchyItemsThatDoNotExist();
			UI.Get<UIPrefabEditor>(message.PlayerIndex).Hierarchy.RecalculateNextFrame();
			UI.Get<UIPrefabEditor>(message.PlayerIndex).SetSaveFlag();
		}
	}
}
