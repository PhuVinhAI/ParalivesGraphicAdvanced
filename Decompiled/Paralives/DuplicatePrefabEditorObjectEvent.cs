using UnityEngine;

public class DuplicatePrefabEditorObjectEvent : ParaMessageSystem<MessageDuplicatePrefabEditorObject>
{
	public override void UpdateMessage(MessageDuplicatePrefabEditorObject message)
	{
		GameObject gameObject = message.ItemToDuplicate;
		if (gameObject == null)
		{
			gameObject = ItemManager.Instance.ItemInEdition;
		}
		if (gameObject == ItemManager.Instance.ItemInEditionRoot.gameObject)
		{
			return;
		}
		string text = gameObject.name;
		if (text.Contains("("))
		{
			text = text.Split('(')[0];
		}
		int num = 0;
		foreach (Transform item in gameObject.transform.parent)
		{
			if (item.name.CustomStartsWith(text))
			{
				num++;
			}
		}
		text = text + "(" + num + ")";
		GameObject gameObject2 = Object.Instantiate(gameObject);
		gameObject2.transform.SetParent(gameObject.transform.parent);
		gameObject2.transform.SetAsLastSibling();
		gameObject2.name = text;
		ItemObject component = gameObject.GetComponent<ItemObject>();
		ItemObject component2 = gameObject2.GetComponent<ItemObject>();
		component2.GUID = AssetManager.GetNewGUID();
		component2.Root = component.Root;
		component2.CubeTransform = component2.GetComponent<ItemCubeTransform>();
		ItemObjectComponent[] componentsInChildren = component2.GetComponentsInChildren<ItemObjectComponent>();
		foreach (ItemObjectComponent obj in componentsInChildren)
		{
			obj.Item = obj.GetComponent<ItemObject>();
			obj.Item.GUID = AssetManager.GetNewGUID();
			obj.Item.Root = component2.Root;
			obj.Item.CubeTransform = component2.CubeTransform;
		}
		ItemManager.Instance.ItemInEdition = gameObject2;
		UI.Get<UIPrefabEditor>(message.PlayerIndex).Hierarchy.RecalculateNextFrame();
		UI.Get<UIPrefabEditor>(message.PlayerIndex).SetSaveFlag();
	}
}
