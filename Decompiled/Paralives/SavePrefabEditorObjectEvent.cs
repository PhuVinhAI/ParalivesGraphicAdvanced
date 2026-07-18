using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SavePrefabEditorObjectEvent : ParaMessageSystem<MessageSavePrefabEditorObject>
{
	public override void UpdateMessage(MessageSavePrefabEditorObject message)
	{
		List<GameObject> list = new List<GameObject>();
		ItemObject[] componentsInChildren = UI.Get<UIPrefabEditor>(message.PlayerIndex).CurrentEditedObject.GetComponentsInChildren<ItemObject>(includeInactive: true);
		foreach (ItemObject itemObject in componentsInChildren)
		{
			if (!itemObject.IsRepeated())
			{
				list.Add(itemObject.gameObject);
			}
		}
		string data = AssetPrefabUtils.Serialize(list);
		UI.Get<UIPrefabEditor>(message.PlayerIndex).CurrentPrefab.WritePrefabData(data);
		if (message.CloseAfterwards)
		{
			UI.Get<UIPrefabEditor>(message.PlayerIndex).Close();
		}
		else
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIPrompt_PrefabSaved"));
		}
	}
}
