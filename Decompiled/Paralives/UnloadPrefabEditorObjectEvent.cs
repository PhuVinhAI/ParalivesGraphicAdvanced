using UnityEngine;

public class UnloadPrefabEditorObjectEvent : ParaMessageSystem<MessageUnloadPrefabEditorObject>
{
	public override void UpdateMessage(MessageUnloadPrefabEditorObject message)
	{
		Object.Destroy(ItemManager.Instance.ItemInEditionRoot.gameObject);
		ItemManager.Instance.ItemInEdition = null;
		ItemManager.Instance.ItemInEditionRoot = null;
		PathfindingManager.Instance.ClearAll();
	}
}
