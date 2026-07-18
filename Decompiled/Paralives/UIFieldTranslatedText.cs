using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Setting;
using TMPro;
using UnityEngine;

public class UIFieldTranslatedText : UIField
{
	private const string _displayTextCreateNew = "CREATE NEW...";

	private const string _displayTextNoneSelected = "None";

	public string TranslationKeyPrefix { get; set; } = "";

	public bool IsStringKeyBased { get; set; }

	public bool IsGUIDBased { get; set; }

	public ulong CurrentGUIDValue { get; private set; } = ulong.MaxValue;

	public string CurrentStringValue { get; private set; }

	public string CurrentStringKey => TranslationKeyPrefix + CurrentStringValue;

	public UIField DependsOnOtherFieldForDisplayNameKey { get; set; }

	public override void SetValue(object fieldObject)
	{
		UIFieldGameObject.InputField1.gameObject.SetActive(IsStringKeyBased);
		UIFieldGameObject.ButtonAction.gameObject.SetActive(IsGUIDBased);
		if (IsStringKeyBased)
		{
			if (!UIFieldGameObject.InputField1.isFocused)
			{
				CurrentStringValue = (string)fieldObject;
				UIFieldGameObject.InputField1.text = CurrentStringValue;
			}
			UIFieldGameObject.InputField1.contentType = TMP_InputField.ContentType.Standard;
		}
		else
		{
			if (!IsGUIDBased)
			{
				return;
			}
			ulong num = (ulong)fieldObject;
			if (num != CurrentGUIDValue)
			{
				CurrentGUIDValue = num;
				string empty = string.Empty;
				if (num == 0L)
				{
					empty = "None";
				}
				else
				{
					TranslationItem translationItem = TranslationManager.GetTranslationItem(num);
					empty = ((translationItem != null) ? translationItem.Key : num.ToString());
				}
				if (empty == string.Empty)
				{
					empty = num.ToString();
				}
				UIFieldGameObject.ButtonActionLabel.text = empty;
			}
		}
	}

	public override void OnEndEdit()
	{
		if (!IsStringKeyBased)
		{
			return;
		}
		int num = TranslationManager.IndexOf(CurrentStringKey);
		TranslationItem translationItem = TranslationManager.GetTranslationItem(CurrentStringKey);
		string fieldValue = (CurrentStringValue = UIFieldGameObject.InputField1.text);
		SetFieldValue(fieldValue);
		if (num != -1)
		{
			if (ModManager.Instance.ModBeingEdited == 0L)
			{
				Settings.TranslationsSetterAPI.Items_GetArrayElement(num, CurrentGUIDValue).SetKey(CurrentStringKey);
			}
			else
			{
				Settings.TranslationsSetterAPI.InMod(ModManager.Instance.ModBeingEdited).Items_GetArrayElement(num, translationItem.GUID).SetKey(CurrentStringKey);
				Settings.TranslationsSetterAPI.InMod(ModManager.Instance.ModBeingEdited).Items_GetArrayElement(num, translationItem.GUID).SetValue(translationItem.Value);
			}
			Settings.Get<Translations>().RebuildDictionnary();
		}
	}

	public override void OnActionButtonClicked()
	{
		OpenTranslationItemSelectionMenu();
	}

	private void OpenTranslationItemSelectionMenu()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = "CREATE NEW...",
			ClickAction = delegate
			{
				CurrentGUIDValue = 0uL;
				OpenChangeTranslationPopup();
			},
			AlwaysVisibleNoMatterTheSearchFilter = true
		});
		list.Add(new UIContextMenuItemData
		{
			ItemName = "None",
			ClickAction = delegate
			{
				OnItemSelected(0uL);
			},
			AlwaysVisibleNoMatterTheSearchFilter = true
		});
		Type typeFromHandle = typeof(Translations);
		string text = "Items";
		SettingBase obj = Settings.Get(typeFromHandle);
		FieldInfo field = typeFromHandle.GetField(text);
		bool flag = field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>);
		Array array = (flag ? null : ((Array)field.GetValue(obj)));
		object value = field.GetValue(obj);
		IList list2 = (flag ? (value as IList) : null);
		PropertyInfo propertyInfo = (flag ? value.GetType().GetProperty("Item") : null);
		Type element = (flag ? field.FieldType.GetGenericArguments()[0] : array.GetType().GetElementType());
		int num = (flag ? list2.Count : array.Length);
		ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(element, typeof(ClassGUIDAttribute));
		if (classGUIDAttribute != null)
		{
			string gUIDFieldName = classGUIDAttribute.GUIDFieldName;
			string displayNameFieldName = classGUIDAttribute.DisplayNameFieldName;
			for (int num2 = 0; num2 < num; num2++)
			{
				object obj2 = (flag ? propertyInfo.GetValue(value, new object[1] { num2 }) : array.GetValue(num2));
				FieldInfo field2 = obj2.GetType().GetField(gUIDFieldName);
				if (field2 == null || field2.FieldType != typeof(ulong))
				{
					break;
				}
				FieldInfo field3 = obj2.GetType().GetField(displayNameFieldName);
				if (field3 == null)
				{
					break;
				}
				object guidFieldValue = field2.GetValue(obj2);
				object value2 = field3.GetValue(obj2);
				if (value2 != null && guidFieldValue != null)
				{
					list.Add(new UIContextMenuItemData
					{
						ItemName = value2.ToString(),
						ClickAction = delegate
						{
							OnItemSelected((ulong)guidFieldValue);
						}
					});
				}
			}
		}
		UI.Get<UIContextMenuWidget>().Show(UIFieldGameObject.ButtonAction.GetComponent<RectTransform>(), showSearchBox: true, text, list.ToArray());
	}

	private void OnItemSelected(ulong guid)
	{
		SetFieldValue(guid);
	}

	public override void OnButtonPressedAtIndex(int index)
	{
		OpenChangeTranslationPopup();
	}

	public void OpenChangeTranslationPopup()
	{
		Translations translations = Settings.Get<Translations>();
		if (IsStringKeyBased)
		{
			TranslationManager.OpenEditTranslationPopup(base.ComponentVisual.UIInspector.PlayerOwnerIndex, CurrentStringKey);
		}
		else
		{
			if (!IsGUIDBased)
			{
				return;
			}
			ulong num = CurrentGUIDValue;
			if (CurrentGUIDValue == 0L || TranslationManager.GetTranslationItem(CurrentGUIDValue) == null)
			{
				num = AssetManager.GetNewGUID();
				SetFieldValue(num);
				int index = translations.Items.Length;
				Settings.TranslationsSetterAPI.Items_SetArraySize(translations.Items.Length + 1);
				Settings.TranslationsSetterAPI.Items_GetArrayElement(index, num).SetGUID(num);
				string text = ((TranslationKeyPrefix == null) ? "" : TranslationKeyPrefix);
				if (DependsOnOtherFieldForDisplayNameKey != null)
				{
					text += (DependsOnOtherFieldForDisplayNameKey as UIFieldTranslatedText).CurrentStringValue;
				}
				while (TranslationManager.Has(text))
				{
					text += "(1)";
				}
				Settings.TranslationsSetterAPI.Items_GetArrayElement(index, num).SetKey(text);
				translations.RebuildDictionnary();
			}
			TranslationManager.OpenEditTranslationPopup(base.ComponentVisual.UIInspector.PlayerOwnerIndex, num, delegate
			{
				CurrentGUIDValue = ulong.MaxValue;
			}, allowKeyEditing: true);
		}
	}
}
