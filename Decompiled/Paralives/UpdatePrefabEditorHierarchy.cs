using UnityEngine;

public class UpdatePrefabEditorHierarchy : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		UIPrefabEditor orNull = UI.GetOrNull<UIPrefabEditor>(player.PlayerIndex);
		if (orNull == null || !orNull.IsVisible)
		{
			return;
		}
		bool flag = false;
		GameObject gameObject = null;
		ItemObject[] componentsInChildren = ItemManager.Instance.ItemInEditionRoot.GetComponentsInChildren<ItemObject>(includeInactive: true);
		foreach (ItemObject itemObject in componentsInChildren)
		{
			if (!itemObject.IsRepeated())
			{
				orNull.Hierarchy.CreateHierarchyItem(itemObject.gameObject, itemObject.gameObject == ItemManager.Instance.ItemInEditionRoot.gameObject);
				UIPrefabEditorHierarchyItem hierarchyItem = orNull.Hierarchy.GetHierarchyItem(itemObject.gameObject);
				if (ItemManager.Instance.ItemInEdition == itemObject.gameObject)
				{
					hierarchyItem.PanelBackground.color = (hierarchyItem.IsHovered ? hierarchyItem.ColorSelectedHovered : hierarchyItem.ColorSelected);
				}
				else
				{
					hierarchyItem.PanelBackground.color = (hierarchyItem.IsHovered ? hierarchyItem.ColorHovered : hierarchyItem.ColorDefault);
				}
				bool activeInHierarchy = hierarchyItem.InputFieldName.gameObject.activeInHierarchy;
				bool inEditNameMode = hierarchyItem.InEditNameMode;
				hierarchyItem.LabelName.gameObject.SetActive(!inEditNameMode);
				hierarchyItem.InputFieldName.gameObject.SetActive(inEditNameMode);
				if (!activeInHierarchy && inEditNameMode)
				{
					hierarchyItem.InputFieldName.Select();
				}
				hierarchyItem.ImageHoveredParent.SetActive(value: false);
				int num = 0;
				Transform parent = itemObject.transform.parent;
				while (parent != null)
				{
					num++;
					parent = parent.parent;
				}
				hierarchyItem.Container.offsetMin = new Vector2(50f * (float)num, 0f);
				hierarchyItem.LabelName.text = itemObject.name;
				if (hierarchyItem.IsBeingDragged)
				{
					flag = true;
				}
				else if (hierarchyItem.IsHovered)
				{
					gameObject = itemObject.gameObject;
				}
			}
		}
		if (flag && gameObject != null)
		{
			orNull.Hierarchy.GetHierarchyItem(gameObject).ImageHoveredParent.SetActive(value: true);
		}
		if (PlayerManager.Instance.HybridPlayer1.ButtonDelete.Down && !PlayerManager.Instance.HybridPlayer1.HasInputFieldFocused)
		{
			SystemManager.Instance.RegisterMessage(new MessageDeletePrefabEditorObject
			{
				PlayerIndex = player.PlayerIndex
			});
		}
		orNull.Hierarchy.DeleteAllHierarchyItemsThatDoNotExist();
	}
}
