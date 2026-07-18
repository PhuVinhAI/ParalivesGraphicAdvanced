using System;
using System.Collections.Generic;
using UnityEngine;

public class UIFieldItemObjectReference : UIField
{
	public bool ChildOnly { get; set; }

	public Type SpecificType { get; set; }

	public ulong CurrentGUIDValue { get; private set; } = ulong.MaxValue;

	public override void SetValue(object fieldObject)
	{
		ulong num = (ulong)fieldObject;
		if (num == CurrentGUIDValue)
		{
			return;
		}
		CurrentGUIDValue = num;
		string text = string.Empty;
		if (num == 0L)
		{
			text = TranslationManager.Get("UIFields_None");
		}
		else
		{
			ItemObject[] componentsInChildren = ItemManager.Instance.ItemInEditionRoot.GetComponentsInChildren<ItemObject>(includeInactive: true);
			foreach (ItemObject itemObject in componentsInChildren)
			{
				if (itemObject.GUID == CurrentGUIDValue && !itemObject.IsRepeated())
				{
					text = itemObject.name;
				}
			}
		}
		if (text == string.Empty)
		{
			text = num.ToString();
		}
		UIFieldGameObject.ButtonActionLabel.text = text;
	}

	public override void OnActionButtonClicked()
	{
		OpenAssetSelectionUI();
	}

	private void OpenAssetSelectionUI()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIFields_None"),
			IsOn = (CurrentGUIDValue == 0),
			AlwaysVisibleNoMatterTheSearchFilter = true
		});
		Transform transform = ItemManager.Instance.ItemInEditionRoot.transform;
		if (ChildOnly)
		{
			transform = ItemManager.Instance.ItemInEdition.transform;
		}
		ItemObject[] componentsInChildren = transform.GetComponentsInChildren<ItemObject>(includeInactive: true);
		foreach (ItemObject itemObject in componentsInChildren)
		{
			if (!(itemObject.GetComponent(SpecificType) == null) && (!(itemObject.transform == transform.transform) || !ChildOnly) && !itemObject.IsRepeated())
			{
				ulong gUID = itemObject.GUID;
				list.Add(new UIContextMenuItemData
				{
					ItemName = itemObject.name,
					ItemGUID = gUID,
					IsOn = (CurrentGUIDValue == gUID)
				});
			}
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>(base.ComponentVisual.UIInspector.PlayerOwnerIndex);
		uIContextMenuWidget.Show(UIFieldGameObject.ButtonAction.GetComponent<RectTransform>(), list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnItemObjectSelected;
	}

	public void OnItemObjectSelected(UIContextMenuItemData[] selectedItems)
	{
		int num = 0;
		if (num < selectedItems.Length)
		{
			UIContextMenuItemData uIContextMenuItemData = selectedItems[num];
			SetFieldValue(uIContextMenuItemData.ItemGUID);
		}
	}
}
