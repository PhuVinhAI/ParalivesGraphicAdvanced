using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Setting;
using UnityEngine;

public class UIFieldULongSettingItemReference : UIField
{
	public Type SettingType { get; set; }

	public string SettingArrayFieldName { get; set; }

	public bool ShowNoneOption { get; set; }

	public bool ShowTranslatedText { get; set; }

	public ulong CurrentGUIDValue { get; private set; } = ulong.MaxValue;

	public override void SetValue(object fieldObject)
	{
		ulong num = (ulong)fieldObject;
		if (num != CurrentGUIDValue)
		{
			CurrentGUIDValue = num;
			string empty = string.Empty;
			empty = ((num != 0L) ? GetSettingItemReferenceDisplayName(SettingType, SettingArrayFieldName, num, ShowTranslatedText) : TranslationManager.Get("UIFields_None"));
			if (empty == string.Empty)
			{
				empty = num.ToString();
			}
			UIFieldGameObject.ButtonActionLabel.text = empty;
		}
		if (SettingType == typeof(Audio) && SettingArrayFieldName == "AudioContainers")
		{
			if (UIFieldGameObject.ButtonSearch != null)
			{
				UIFieldGameObject.ButtonSearch.gameObject.SetActive(CurrentGUIDValue == 0);
			}
			UIFieldGameObject.PanelSearch.gameObject.SetActive(CurrentGUIDValue != 0);
		}
		else if (UIFieldGameObject.ButtonSearch != null)
		{
			UIFieldGameObject.ButtonSearch.gameObject.SetActive(CurrentGUIDValue != 0);
		}
	}

	public static string GetSettingItemReferenceDisplayName(Type settingType, string settingArrayFieldName, ulong guid, bool showTranslatedText = false)
	{
		SettingBase obj = Settings.Get(settingType);
		FieldInfo field = settingType.GetField(settingArrayFieldName);
		bool flag = field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>);
		Array array = (flag ? null : ((Array)field.GetValue(obj)));
		object value = field.GetValue(obj);
		IList list = (flag ? (value as IList) : null);
		PropertyInfo propertyInfo = (flag ? value.GetType().GetProperty("Item") : null);
		Type element = (flag ? field.FieldType.GetGenericArguments()[0] : array.GetType().GetElementType());
		int num = (flag ? list.Count : array.Length);
		ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(element, typeof(ClassGUIDAttribute));
		if (classGUIDAttribute != null)
		{
			string gUIDFieldName = classGUIDAttribute.GUIDFieldName;
			string displayNameFieldName = classGUIDAttribute.DisplayNameFieldName;
			for (int i = 0; i < num; i++)
			{
				object obj2 = (flag ? propertyInfo.GetValue(value, new object[1] { i }) : array.GetValue(i));
				FieldInfo field2 = obj2.GetType().GetField(gUIDFieldName);
				if (field2 == null || field2.FieldType != typeof(ulong))
				{
					Debug.LogError("Invalid setting item GUID reference");
					break;
				}
				FieldInfo field3 = obj2.GetType().GetField(displayNameFieldName);
				if (field3 == null)
				{
					Debug.LogError("Invalid setting item Display Name reference");
					break;
				}
				object value2 = field2.GetValue(obj2);
				object obj3 = field3.GetValue(obj2);
				if ((ulong)value2 != guid)
				{
					continue;
				}
				if (showTranslatedText)
				{
					TranslatedTextAttribute translatedTextAttribute = (TranslatedTextAttribute)Attribute.GetCustomAttribute(field3, typeof(TranslatedTextAttribute));
					if (translatedTextAttribute != null)
					{
						obj3 = TranslationManager.Get(translatedTextAttribute.Prefix + obj3);
					}
				}
				return obj3.ToString();
			}
		}
		return string.Empty;
	}

	public override void OnActionButtonClicked()
	{
		OpenItemSelectionClicked();
	}

	private void OpenItemSelectionClicked()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		if (ShowNoneOption)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIFields_None"),
				ClickAction = delegate
				{
					OnItemSelected(0uL);
				},
				AlwaysVisibleNoMatterTheSearchFilter = true
			});
		}
		SettingBase obj = Settings.Get(SettingType);
		FieldInfo field = SettingType.GetField(SettingArrayFieldName);
		bool flag = field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>);
		Array array = (flag ? null : ((Array)field.GetValue(obj)));
		object value = field.GetValue(obj);
		IList list2 = (flag ? (value as IList) : null);
		PropertyInfo propertyInfo = (flag ? value.GetType().GetProperty("Item") : null);
		Type element = (flag ? field.FieldType.GetGenericArguments()[0] : array.GetType().GetElementType());
		int num = (flag ? list2.Count : array.Length);
		ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(element, typeof(ClassGUIDAttribute));
		TranslatedLabelAttribute translatedLabelAttribute = (TranslatedLabelAttribute)Attribute.GetCustomAttribute(field.FieldType, typeof(TranslatedLabelAttribute));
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
				object obj3 = field3.GetValue(obj2);
				if (obj3 == null)
				{
					continue;
				}
				if (ShowTranslatedText)
				{
					TranslatedTextAttribute translatedTextAttribute = (TranslatedTextAttribute)Attribute.GetCustomAttribute(field3, typeof(TranslatedTextAttribute));
					if (translatedTextAttribute != null)
					{
						obj3 = TranslationManager.Get(translatedTextAttribute.Prefix + obj3);
						if (translatedLabelAttribute != null)
						{
							obj3 = obj3?.ToString() + "Global had translation atttribute.";
						}
					}
				}
				list.Add(new UIContextMenuItemData
				{
					ItemName = obj3.ToString(),
					ClickAction = delegate
					{
						OnItemSelected((ulong)guidFieldValue);
					}
				});
			}
		}
		UI.Get<UIContextMenuWidget>().Show(UIFieldGameObject.ButtonAction.GetComponent<RectTransform>(), showSearchBox: true, SettingArrayFieldName, list.ToArray());
	}

	private void OnItemSelected(ulong guid)
	{
		SetFieldValue(guid);
	}

	public override void OnButtonPressedAtIndex(int index)
	{
		if (SettingType == typeof(Audio))
		{
			if (CurrentGUIDValue == 0L || AudioManager.Instance.GetAudioUnitByGUID(CurrentGUIDValue) == null || InputManager.ControlOrCommand)
			{
				NewAudioContainerWizardData newAudioContainerWizardData = new NewAudioContainerWizardData();
				UI.Get<UIInspectorPopup>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Show(newAudioContainerWizardData, "UIInspectorPopup_NewAudioContainer", null, null, delegate
				{
					bool flag = newAudioContainerWizardData.Type == AudioUnitType.Single;
					if (flag && newAudioContainerWizardData.AudioAsset == 0L)
					{
						UI.Get<UIPrompt>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).ShowErrorOk("UIPrompt_SelectAnAudioFile", null, 0uL);
					}
					else
					{
						int num = Settings.Get<Audio>().AudioContainers.Length + 1;
						ulong newGUID = AssetManager.GetNewGUID();
						string fieldName = base.FieldName;
						Settings.AudioSetterAPI.AudioContainers_SetArraySize(num);
						Settings.AudioSetterAPI.AudioContainers_GetArrayElement(num - 1, newGUID).SetGUID(newGUID);
						Settings.AudioSetterAPI.AudioContainers_GetArrayElement(num - 1, newGUID).SetDisplayName(fieldName);
						Settings.AudioSetterAPI.AudioContainers_GetArrayElement(num - 1, newGUID).SetType(newAudioContainerWizardData.Type);
						if (flag)
						{
							Settings.AudioSetterAPI.AudioContainers_GetArrayElement(num - 1, newGUID).SetAudioAsset(newAudioContainerWizardData.AudioAsset);
						}
						base.ComponentVisual.IsLayoutDirty = true;
						SetFieldValue(newGUID);
					}
				});
			}
			else
			{
				AudioManager.Instance.Play(CurrentGUIDValue);
			}
		}
		else
		{
			SettingSearchManager.Instance.CreateRequest(CurrentGUIDValue, SettingType.ToString());
		}
	}
}
