using UnityEngine;

public class AddPrefabEditorObjectEvent : ParaMessageSystem<MessageAddPrefabEditorObject>
{
	public override void UpdateMessage(MessageAddPrefabEditorObject message)
	{
		(string, GameObject) tuple = AssetPrefabUtils.Create(ItemManager.Instance.ItemInEdition.transform);
		ItemManager.Instance.ItemInEdition = tuple.Item2;
		UI.Get<UIPrefabEditor>(message.PlayerIndex).Hierarchy.RecalculateNextFrame();
		UI.Get<UIPrefabEditor>(message.PlayerIndex).SetSaveFlag();
	}
}
