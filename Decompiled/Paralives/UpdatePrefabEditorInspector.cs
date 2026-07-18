using System;
using System.Collections.Generic;
using UnityEngine;

public class UpdatePrefabEditorInspector : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		UIPrefabEditor orNull = UI.GetOrNull<UIPrefabEditor>(player.PlayerIndex);
		if (orNull == null)
		{
			return;
		}
		GameObject itemInEdition = ItemManager.Instance.ItemInEdition;
		UIInspector inspector = orNull.Inspector;
		bool flag = itemInEdition != null;
		orNull.ButtonAddComponent.SetActive(flag);
		inspector.SelectedObject = itemInEdition;
		inspector.EntityItemName.gameObject.SetActive(flag);
		if (flag)
		{
			if (inspector.IsAddButtonEmpty())
			{
				inspector.OnAddButtonClickedEvent += delegate
				{
					ShowAddComponentMenu(player.PlayerIndex);
				};
			}
			if (inspector.IsSkinButtonEmpty())
			{
				inspector.OnSkinButtonClickedEvent += delegate
				{
					ShowSkinsMenu(player.PlayerIndex);
				};
			}
			if (!inspector.EntityItemName.InputName.isFocused)
			{
				inspector.EntityItemName.InputName.text = itemInEdition.name;
			}
			if (inspector.SelectedObject != inspector.LastSelectedObject)
			{
				inspector.ClearAllComponentVisual();
				inspector.LastSelectedObject = inspector.SelectedObject;
			}
			RefreshComponentVisual(orNull);
		}
		else
		{
			inspector.ClearAddButton();
			inspector.ClearAllComponentVisual();
		}
	}

	private void RefreshComponentVisual(UIPrefabEditor uiPrefabEditor)
	{
		GameObject selectedObject = uiPrefabEditor.Inspector.SelectedObject;
		for (int i = 0; i < uiPrefabEditor.ValidTypes.Length; i++)
		{
			if (selectedObject.GetComponent(uiPrefabEditor.ValidTypes[i]) != null)
			{
				uiPrefabEditor.Inspector.CreateOrUpdateComponentVisualFromObject(selectedObject.GetComponent(uiPrefabEditor.ValidTypes[i]));
			}
			else
			{
				uiPrefabEditor.Inspector.DeleteComponentVisualFromObject(uiPrefabEditor.ValidTypes[i]);
			}
		}
	}

	public void ShowAddComponentMenu(int playerIndex)
	{
		UIPrefabEditor uIPrefabEditor = UI.Get<UIPrefabEditor>(playerIndex);
		UIInspector inspector = uIPrefabEditor.Inspector;
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>(playerIndex);
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		for (int i = 0; i < uIPrefabEditor.ValidTypes.Length; i++)
		{
			Type type = uIPrefabEditor.ValidTypes[i];
			if (!(inspector.SelectedObject.GetComponent(type) != null) && !(type == typeof(ItemObjectRoot)) && !type.ToString().Contains("ComponentBasedOnState"))
			{
				Type currentType = uIPrefabEditor.ValidTypes[i];
				list.Add(new UIContextMenuItemData
				{
					ItemName = UIInspectorComponentVisual.GetComponentNameWithoutNamespace(type),
					ClickAction = delegate
					{
						(inspector.AddComponent(currentType) as ItemObjectComponent).Item = inspector.SelectedObject.GetComponent<ItemObject>();
						UI.Get<UIPrefabEditor>(playerIndex).SetSaveFlag();
						UI.Get<UIPrefabEditor>(playerIndex).Inspector.ClearAllComponentVisual();
						RefreshComponentVisual(UI.Get<UIPrefabEditor>(playerIndex));
					}
				});
			}
		}
		list.Sort((UIContextMenuItemData a, UIContextMenuItemData b) => a.ItemName.CompareTo(b.ItemName));
		if (list.Count > 0)
		{
			uIContextMenuWidget.Show(inspector.ButtonAddRect, showSearchBox: true, "Components", list.ToArray());
		}
	}

	public void ShowSkinsMenu(int playerIndex)
	{
		UIInspector inspector = UI.Get<UIPrefabEditor>(playerIndex).Inspector;
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>(playerIndex);
		ItemObjectRoot itemInEditionRoot = ItemManager.Instance.ItemInEditionRoot;
		UIContextMenuItemData[] validSkinsAsContextMenuItems = itemInEditionRoot.GetValidSkinsAsContextMenuItems(itemInEditionRoot.SetupSkin);
		if (validSkinsAsContextMenuItems.Length != 0)
		{
			uIContextMenuWidget.Show(inspector.ButtonSkinRect, validSkinsAsContextMenuItems);
		}
	}
}
