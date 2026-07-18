using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class UIFieldEnum : UIField
{
	public Type EnumType { get; set; }

	public bool IsBitFlag { get; set; }

	public int CurrentEnumValue { get; private set; }

	public string TranslationKeyPrefix { get; set; } = string.Empty;

	public override void SetValue(object fieldObject)
	{
		CurrentEnumValue = (int)fieldObject;
		string[] enumItemNames = GetEnumItemNames();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (int value in Enum.GetValues(EnumType))
		{
			if ((IsBitFlag && (CurrentEnumValue & value) == value) || (!IsBitFlag && CurrentEnumValue == value))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				if (!IsBitFlag || value != 0 || CurrentEnumValue == 0)
				{
					stringBuilder.Append(enumItemNames[num]);
				}
			}
			num++;
		}
		UIFieldGameObject.ButtonActionLabel.text = stringBuilder.ToString();
	}

	public override void OnActionButtonClicked()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		string[] enumItemNames = GetEnumItemNames();
		int num = 0;
		foreach (int value in Enum.GetValues(EnumType))
		{
			bool isOn = (IsBitFlag && (CurrentEnumValue & value) == value) || (!IsBitFlag && CurrentEnumValue == value);
			list.Add(new UIContextMenuItemData
			{
				ItemName = enumItemNames[num],
				ItemIndex = num,
				IsOn = isOn
			});
			num++;
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
		uIContextMenuWidget.ShowInSelectionMode(UIFieldGameObject.ButtonAction.GetComponent<RectTransform>(), IsBitFlag, showSearchBox: true, base.FieldName, list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnItemsSelected;
	}

	public void OnItemsSelected(UIContextMenuItemData[] selectedItems)
	{
		int num = 0;
		int index = 0;
		foreach (int value in Enum.GetValues(EnumType))
		{
			if (IsBitFlag && selectedItems.Any((UIContextMenuItemData current) => current.ItemIndex == index))
			{
				num |= value;
			}
			else if (!IsBitFlag && index == selectedItems[0].ItemIndex)
			{
				num = value;
			}
			index++;
		}
		SetFieldValue(num);
	}

	private string[] GetEnumItemNames()
	{
		string[] names = Enum.GetNames(EnumType);
		if (TranslationKeyPrefix != string.Empty)
		{
			for (int i = 0; i < names.Length; i++)
			{
				string text = names[i];
				names[i] = TranslationManager.Get(TranslationKeyPrefix + text);
			}
		}
		return names;
	}
}
