using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Setting;
using TMPro;
using UnityEngine;

public class UIFieldArray : UIField
{
	private List<UIField> _elementFields = new List<UIField>();

	private int _arrayLength;

	private bool _wasDraggingAnArrayItem;

	private GameObject _draggedFieldVisual;

	private Vector3 _fieldPositionAtStartOfItemDrag;

	private Vector2 _cursorPositionAtStartOfItemDrag;

	private string _searchValue = "";

	public FieldInfo ArrayFieldInfo { get; set; }

	public bool IsGenericList { get; set; }

	public bool IsGUIDClassList { get; set; }

	public override bool CanUnfold => true;

	public string PlayerPrefsUnfolded => "InspectorArrayUnfolded_" + base.FieldName;

	public string PlayerPrefsSearchTerms => "InspectorArraySearch_" + base.FieldName;

	public List<string> UnfoldSearchStack { get; set; } = new List<string>();

	public override void Init()
	{
		if (base.ComponentVisual.UIInspector.FromSettingSearch)
		{
			base.IsUnfolded = false;
			UIFieldGameObject.PanelSearch.SetActive(value: false);
			_searchValue = "";
		}
		else
		{
			base.IsUnfolded = PlayerPrefs.HasKey(PlayerPrefsUnfolded) && PlayerPrefs.GetInt(PlayerPrefsUnfolded) > 0;
			_searchValue = PlayerPrefs.GetString(PlayerPrefsSearchTerms);
			UIFieldGameObject.InputField2.text = _searchValue;
			UIFieldGameObject.PanelSearch.SetActive(_searchValue != "");
		}
		bool flag = base.ComponentVisual.UIInspector.SelectedObject != null;
		UIFieldGameObject.ButtonAdd?.gameObject.SetActive(ModManager.Instance.IsMainModBeingEdited || flag || IsGUIDClassList);
		UIFieldGameObject.ButtonRemove?.gameObject.SetActive(ModManager.Instance.IsMainModBeingEdited || flag);
		UIFieldGameObject.InputField1?.gameObject.SetActive(ModManager.Instance.IsMainModBeingEdited || flag);
	}

	public override void SetValue(object fieldObject)
	{
		if (fieldObject == null)
		{
			base.ComponentVisual.SetFieldArraySize(0, base.ObjectHierarchy, saveSettingAsset: false);
			return;
		}
		Type type = fieldObject.GetType();
		SettingItemReferenceAttribute overrideSettingReferenceAttribute = null;
		if (ArrayFieldInfo.IsDefined(typeof(SettingItemReferenceAttribute), inherit: true))
		{
			overrideSettingReferenceAttribute = (SettingItemReferenceAttribute)ArrayFieldInfo.GetCustomAttribute(typeof(SettingItemReferenceAttribute));
		}
		Type type2 = (IsGenericList ? type.GetGenericArguments()[0] : type.GetElementType());
		bool flag = type2.IsDefined(typeof(ClassGUIDAttribute), inherit: true);
		bool flag2 = type2.IsDefined(typeof(ArrayItemNameBasedOnGUIDFieldAttribute), inherit: true);
		bool flag3 = type2.IsDefined(typeof(ArrayItemNameBasedOnFieldNameValueAttribute), inherit: true);
		bool flag4 = type2.IsDefined(typeof(ArrayItemNameBasedOnContextRequirement), inherit: true);
		bool flag5 = type2.IsDefined(typeof(ArrayItemNameBasedOnItemStateSubRule), inherit: true);
		bool flag6 = type2.IsDefined(typeof(ArrayItemNameBasedOnAssetName), inherit: true);
		bool flag7 = type2.IsDefined(typeof(ArrayItemNameBasedOnOutcome), inherit: true);
		bool flag8 = type2.IsDefined(typeof(ArrayItemNameBasedOnBrainLogicLine), inherit: true);
		bool flag9 = type2.IsDefined(typeof(ArrayItemNameBasedOnMemoryLogType), inherit: true);
		bool flag10 = type2.IsDefined(typeof(GUIDFilterAttribute), inherit: true);
		bool flag11 = type2.IsDefined(typeof(ComposedDisplayNameAttribute), inherit: true);
		Array array = (IsGenericList ? null : ((Array)fieldObject));
		IList list = (IsGenericList ? ((IList)fieldObject) : null);
		_arrayLength = (IsGenericList ? (fieldObject as IList).Count : array.Length);
		if (!UIFieldGameObject.InputField1.isFocused)
		{
			UIFieldGameObject.InputField1.text = _arrayLength.ToString();
		}
		if (!flag && !flag2 && UIFieldGameObject.ButtonSearch != null)
		{
			UIFieldGameObject.ButtonSearch.SetActive(value: false);
		}
		if (!base.IsUnfolded)
		{
			return;
		}
		for (int i = _arrayLength; i < _elementFields.Count; i++)
		{
			_elementFields[i].DestroyField();
			_elementFields.RemoveAt(i);
		}
		FieldInfo fieldInfo = null;
		ComposedDisplayNameAttribute composedDisplayNameAttribute = null;
		if (flag)
		{
			ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(type2, typeof(ClassGUIDAttribute));
			fieldInfo = type2.GetField(classGUIDAttribute.DisplayNameFieldName);
		}
		if (flag11)
		{
			composedDisplayNameAttribute = (ComposedDisplayNameAttribute)Attribute.GetCustomAttribute(type2, typeof(ComposedDisplayNameAttribute));
		}
		for (int j = 0; j < _elementFields.Count; j++)
		{
			ulong gUID = 0uL;
			if (flag)
			{
				gUID = ((!IsGenericList) ? ObjectHierarchyService.GetGuidFromArrayElement(array, j) : ObjectHierarchyService.GetGuidFromListElement(list, j));
			}
			UIField uIField = _elementFields[j];
			ObjectHierarchyItem value = uIField.ObjectHierarchy[uIField.ObjectHierarchy.Count - 1];
			value.ArrayIndex = j;
			value.GUID = gUID;
			uIField.ObjectHierarchy[uIField.ObjectHierarchy.Count - 1] = value;
		}
		for (int k = 0; k < _arrayLength; k++)
		{
			if (_elementFields.Count <= k)
			{
				UIField uIField2 = base.ComponentVisual.InstantiateFieldPrefab(type2, ArrayFieldInfo, HierarchyDepthForSplitView + ((!base.ComponentVisual.UIInspector.UnfoldArrayInTheSamePanelInSplitView) ? 1 : 0), globalObjectHasTranslatedLabel: false, overrideSettingReferenceAttribute);
				uIField2.UIFieldGameObject.transform.SetSiblingIndex(UIFieldGameObject.transform.GetSiblingIndex() + 1 + k);
				ulong guid = 0uL;
				if (flag)
				{
					guid = ((!IsGenericList) ? ObjectHierarchyService.GetGuidFromArrayElement(array, k) : ObjectHierarchyService.GetGuidFromListElement(list, k));
				}
				foreach (ObjectHierarchyItem item in base.ObjectHierarchy)
				{
					uIField2.ObjectHierarchy.Add(item);
				}
				uIField2.ObjectHierarchy.Add(new ObjectHierarchyItem(base.FieldName, type2, k, guid));
				uIField2.HierarchyDepthForSplitView = HierarchyDepthForSplitView + ((!base.ComponentVisual.UIInspector.UnfoldArrayInTheSamePanelInSplitView) ? 1 : 0);
				uIField2.ParentArray = this;
				uIField2.Init(base.ComponentVisual);
				_elementFields.Add(uIField2);
			}
			UIField fieldItem = _elementFields[k];
			object listItemObject = (IsGenericList ? list[k] : array.GetValue(k));
			if (flag2)
			{
				ArrayItemNameBasedOnGUIDFieldAttribute arrayItemNameBasedOnGUIDFieldAttribute = (ArrayItemNameBasedOnGUIDFieldAttribute)Attribute.GetCustomAttribute(type2, typeof(ArrayItemNameBasedOnGUIDFieldAttribute));
				FieldInfo field = type2.GetField(arrayItemNameBasedOnGUIDFieldAttribute.TargetFieldName);
				FieldInfo field2 = type2.GetField(arrayItemNameBasedOnGUIDFieldAttribute.BackupFieldName);
				string text = GetDisplayNameString(field);
				if (text == TranslationManager.Get("UIFields_None"))
				{
					text = GetDisplayNameString(field2);
				}
				ApplySearchFilters(text);
			}
			else if (flag && fieldInfo != null)
			{
				object value2 = fieldInfo.GetValue(listItemObject);
				string text2 = ((value2 == null) ? "" : ((value2 is string) ? (value2 as string) : value2.ToString()));
				if (composedDisplayNameAttribute != null)
				{
					value2 = type2.GetField(composedDisplayNameAttribute.DisplayNameOtherFieldName).GetValue(listItemObject);
					text2 += ((value2 == null) ? "" : (" " + ((value2 is string) ? (value2 as string) : value2.ToString())));
				}
				ApplySearchFilters(text2);
			}
			else if (flag3)
			{
				ArrayItemNameBasedOnFieldNameValueAttribute arrayItemNameBasedOnFieldNameValueAttribute = (ArrayItemNameBasedOnFieldNameValueAttribute)Attribute.GetCustomAttribute(type2, typeof(ArrayItemNameBasedOnFieldNameValueAttribute));
				FieldInfo field3 = type2.GetField(arrayItemNameBasedOnFieldNameValueAttribute.TargetFieldName);
				if (field3 != null)
				{
					object value3 = field3.GetValue(listItemObject);
					string displayNameString = "Element";
					if (value3 != null)
					{
						displayNameString = (arrayItemNameBasedOnFieldNameValueAttribute.DisplayProperty ? $"{arrayItemNameBasedOnFieldNameValueAttribute.TargetFieldName}:  {value3}" : value3.ToString());
					}
					ApplySearchFilters(displayNameString);
				}
			}
			else if (flag4)
			{
				ContextRequirement requirement = listItemObject as ContextRequirement;
				string controlPanelDisplayName = ContextEvaluationManager.Instance.GetControlPanelDisplayName(requirement);
				ApplySearchFilters(controlPanelDisplayName);
			}
			else if (flag7)
			{
				Outcome outcome = listItemObject as Outcome;
				string controlPanelDisplayName2 = OutcomeManager.Instance.GetControlPanelDisplayName(outcome);
				ApplySearchFilters($"{outcome.Timing}: {controlPanelDisplayName2}");
			}
			else if (flag8)
			{
				BrainLogicLine logicLine = listItemObject as BrainLogicLine;
				string controlPanelDisplayName3 = BrainLogicManager.Instance.GetControlPanelDisplayName(logicLine);
				ApplySearchFilters(controlPanelDisplayName3);
			}
			else if (flag9)
			{
				BrainTrigger trigger = listItemObject as BrainTrigger;
				string controlPanelString = MemoryManager.Instance.GetControlPanelString(trigger);
				ApplySearchFilters(controlPanelString);
			}
			else if (flag5)
			{
				ItemStateSubRule itemStateSubRule = listItemObject as ItemStateSubRule;
				string displayNameString2 = $"{itemStateSubRule.ComparaisonThreshold} {itemStateSubRule.Value} {itemStateSubRule.StateEvent}";
				ApplySearchFilters(displayNameString2);
			}
			else if (flag6)
			{
				ArrayItemNameBasedOnAssetName arrayItemNameBasedOnAssetName = (ArrayItemNameBasedOnAssetName)Attribute.GetCustomAttribute(type2, typeof(ArrayItemNameBasedOnAssetName));
				FieldInfo field4 = type2.GetField(arrayItemNameBasedOnAssetName.TargetFieldName);
				if (field4 != null)
				{
					object value4 = field4.GetValue(listItemObject);
					AssetData asset = AssetManager.Instance.GetAsset((ulong)value4);
					if (asset != null)
					{
						ApplySearchFilters(asset.FileNameNoExtension);
					}
					else
					{
						ApplySearchFilters("No Asset");
					}
				}
			}
			if (flag10 && !fieldItem.IsFilteredOut)
			{
				bool flag12 = false;
				GUIDFilterAttribute[] array2 = (GUIDFilterAttribute[])Attribute.GetCustomAttributes(type2, typeof(GUIDFilterAttribute));
				foreach (GUIDFilterAttribute gUIDFilterAttribute in array2)
				{
					FieldInfo field5 = type2.GetField(gUIDFilterAttribute.TargetFieldName);
					if (!(field5 != null))
					{
						continue;
					}
					object value5 = field5.GetValue(listItemObject);
					if (field5.FieldType.IsArray && field5.FieldType.GetElementType() == typeof(ulong))
					{
						ulong[] guids = (ulong[])value5;
						if (!InspectorFilterManager.Instance.AreGUIDsAccepted(guids, gUIDFilterAttribute.FilterType))
						{
							flag12 = true;
						}
					}
					else if (field5.FieldType == typeof(ulong))
					{
						ulong guid2 = (ulong)value5;
						if (!InspectorFilterManager.Instance.IsGUIDAccepted(guid2, gUIDFilterAttribute.FilterType))
						{
							flag12 = true;
						}
					}
				}
				if (flag12)
				{
					fieldItem.IsFilteredOut = true;
					fieldItem.IsUnfolded = false;
					fieldItem.RefreshFoldButtonImage();
				}
			}
			if (fieldItem.HierarchyDepthForSplitView > base.ComponentVisual.UIInspector.HighestSplitViewPanelIndexUsed)
			{
				base.ComponentVisual.UIInspector.HighestSplitViewPanelIndexUsed = fieldItem.HierarchyDepthForSplitView;
			}
			fieldItem.SetValue(listItemObject);
			fieldItem.RefreshFieldVisibilityBasedOnOtherFieldValue();
			void ApplySearchFilters(string text4)
			{
				string text3 = "";
				if (!base.ComponentVisual.UIInspector.FromSettingSearch)
				{
					text3 = _searchValue;
				}
				bool flag14 = text3.Length <= 0 || (text4?.ToLower().Contains(text3) ?? false);
				fieldItem.IsFilteredOut = !flag14;
				if (flag14)
				{
					if (base.TranslationAttribute == "")
					{
						fieldItem.UIFieldGameObject.LabelFieldName.Text.text = text4;
					}
					else
					{
						fieldItem.UIFieldGameObject.LabelFieldName.Key = text4;
					}
				}
				else
				{
					fieldItem.UIFieldGameObject.LabelFieldName.Key = "";
					fieldItem.IsUnfolded = false;
					fieldItem.RefreshFoldButtonImage();
				}
			}
			string GetDisplayNameString(FieldInfo fieldInfo2)
			{
				string result = TranslationManager.Get("UIFields_None");
				if (fieldInfo2 == null)
				{
					return result;
				}
				if (fieldInfo2.GetValue(listItemObject) is ulong num && num != 0)
				{
					SettingItemReferenceAttribute settingItemReferenceAttribute = (SettingItemReferenceAttribute)Attribute.GetCustomAttribute(fieldInfo2, typeof(SettingItemReferenceAttribute));
					if (settingItemReferenceAttribute != null)
					{
						result = UIFieldULongSettingItemReference.GetSettingItemReferenceDisplayName(settingItemReferenceAttribute.SettingType, settingItemReferenceAttribute.SettingArrayFieldName, num);
					}
					else if (AssetManager.Instance.HasAsset(num))
					{
						result = AssetManager.Instance.GetAsset(num).FileNameNoExtension;
					}
				}
				return result;
			}
		}
		base.ComponentVisual.UIInspector.ProcessUnfoldSearchStackArray(UnfoldSearchStack, _elementFields);
		UpdateArrayItemInDrag();
		if (!base.ComponentVisual.IsDraggingAField && !_wasDraggingAnArrayItem)
		{
			return;
		}
		bool flag13 = IsTheArrayBeingDragged();
		UIField uIField3 = null;
		if (flag13 || _wasDraggingAnArrayItem)
		{
			for (int m = 0; m < _elementFields.Count; m++)
			{
				UIField uIField4 = _elementFields[m];
				uIField4.RefreshInDrag(uIField4.ArrayIndex == base.ComponentVisual.ArrayIndexOfFieldBeingDragged);
				if (uIField4.ArrayIndex == base.ComponentVisual.ArrayIndexOfFieldBeingDragged)
				{
					uIField3 = uIField4;
				}
			}
		}
		if (base.ComponentVisual.IsDraggingAField && flag13)
		{
			if (_draggedFieldVisual == null)
			{
				UIFieldGameObject uIFieldGameObject = uIField3.UIFieldGameObject;
				_draggedFieldVisual = UnityEngine.Object.Instantiate(base.ComponentVisual.FieldImposterForArrayItemDrag, uIFieldGameObject.transform.parent);
				_draggedFieldVisual.transform.FindGrandChild("LabelFieldName").GetComponent<TextMeshProUGUI>().text = uIFieldGameObject.LabelFieldName.Key;
				_draggedFieldVisual.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _draggedFieldVisual.transform.parent.GetComponent<RectTransform>().rect.width);
				_fieldPositionAtStartOfItemDrag = uIField3.UIFieldGameObject.RectTransform.localPosition;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(_draggedFieldVisual.transform.parent.GetComponent<RectTransform>(), Input.mousePosition, _draggedFieldVisual.GetComponentInParent<Canvas>().worldCamera, out _cursorPositionAtStartOfItemDrag);
				RectTransform component = _draggedFieldVisual.transform.FindGrandChild("Content").GetComponent<RectTransform>();
				component.offsetMin = new Vector2(34f + 30f * (float)base.ObjectHierarchy.Count - 1f, component.offsetMin.y);
			}
			_draggedFieldVisual.transform.SetAsLastSibling();
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_draggedFieldVisual.transform.parent.GetComponent<RectTransform>(), Input.mousePosition, _draggedFieldVisual.GetComponentInParent<Canvas>().worldCamera, out var localPoint);
			RectTransform component2 = _draggedFieldVisual.GetComponent<RectTransform>();
			component2.localPosition = _fieldPositionAtStartOfItemDrag + new Vector3(0f, localPoint.y - _cursorPositionAtStartOfItemDrag.y);
			component2.localEulerAngles = new Vector3(0f, 0f, 2f);
		}
		else if (!base.ComponentVisual.IsDraggingAField && _draggedFieldVisual != null)
		{
			UnityEngine.Object.Destroy(_draggedFieldVisual);
		}
		_wasDraggingAnArrayItem = base.ComponentVisual.IsDraggingAField && flag13;
		if (flag13 && Input.GetMouseButtonUp(0))
		{
			base.ComponentVisual.ArrayIndexOfFieldBeingDragged = -1;
			base.ComponentVisual.ObjectHierarchyOfArrayBeingDragged.Clear();
		}
		void UpdateArrayItemInDrag()
		{
			if (base.ComponentVisual.IsDraggingAField)
			{
				int arrayIndexOfFieldBeingDragged = base.ComponentVisual.ArrayIndexOfFieldBeingDragged;
				if (arrayIndexOfFieldBeingDragged != -1 && IsTheArrayBeingDragged())
				{
					UIFieldGameObject uIElementUnderPointer = InputManager.Instance.GetUIElementUnderPointer<UIFieldGameObject>(0, checkFirstRaycastHitOnly: false);
					if (!(uIElementUnderPointer == null))
					{
						UIField uIField5 = uIElementUnderPointer.UIField;
						if (uIField5.ArrayIndex != -1 && uIField5.ArrayIndex != arrayIndexOfFieldBeingDragged && uIField5.FieldName == base.FieldName)
						{
							uIField5.OnSetUnfoldPressed(isUnfold: false);
							RectTransformUtility.ScreenPointToLocalPointInRectangle(uIElementUnderPointer.RectTransform, Input.mousePosition, uIElementUnderPointer.GetComponentInParent<Canvas>().worldCamera, out var localPoint2);
							int num = ((localPoint2.y >= 0f) ? uIField5.ArrayIndex : (uIField5.ArrayIndex + 1));
							if (uIField5.ArrayIndex == _arrayLength - 1)
							{
								num = ((localPoint2.y >= 0f) ? (uIField5.ArrayIndex - 1) : uIField5.ArrayIndex);
							}
							if (num != arrayIndexOfFieldBeingDragged)
							{
								base.ComponentVisual.ReorderArrayElement(arrayIndexOfFieldBeingDragged, num, base.ObjectHierarchy);
								base.ComponentVisual.ArrayIndexOfFieldBeingDragged = num;
							}
						}
					}
				}
			}
		}
	}

	private bool IsTheArrayBeingDragged()
	{
		if (base.ObjectHierarchy.Count != base.ComponentVisual.ObjectHierarchyOfArrayBeingDragged.Count)
		{
			return false;
		}
		for (int i = 0; i < base.ObjectHierarchy.Count; i++)
		{
			ObjectHierarchyItem objectHierarchyItem = base.ObjectHierarchy[i];
			ObjectHierarchyItem objectHierarchyItem2 = base.ComponentVisual.ObjectHierarchyOfArrayBeingDragged[i];
			if (objectHierarchyItem.FieldName != objectHierarchyItem2.FieldName || objectHierarchyItem.FieldType != objectHierarchyItem2.FieldType || objectHierarchyItem.ArrayIndex != objectHierarchyItem2.ArrayIndex)
			{
				return false;
			}
		}
		return true;
	}

	public override void OnButtonPressedAtIndex(int index)
	{
		if (index == 0)
		{
			RemoveElement();
		}
		else
		{
			AddElement();
		}
	}

	public override void OnEndEdit()
	{
		string text = UIFieldGameObject.InputField1.text;
		_arrayLength = int.Parse(text);
		base.ComponentVisual.SetFieldArraySize(_arrayLength, base.ObjectHierarchy);
	}

	private void AddElement()
	{
		base.ComponentVisual.SetFieldArraySize(_arrayLength + 1, base.ObjectHierarchy);
	}

	private void RemoveElement()
	{
		base.ComponentVisual.SetFieldArraySize(_arrayLength - 1, base.ObjectHierarchy);
	}

	public override void RefreshTransformSiblingOrderAndVisibility(ref int siblingIndex, bool visibleInHierarchy, int hierarchyDepth = 0)
	{
		base.RefreshTransformSiblingOrderAndVisibility(ref siblingIndex, visibleInHierarchy, (!base.ComponentVisual.UIInspector.IsUsingSplitView) ? hierarchyDepth : 0);
		foreach (UIField elementField in _elementFields)
		{
			elementField.RefreshTransformSiblingOrderAndVisibility(ref siblingIndex, visibleInHierarchy && base.IsUnfolded && !base.IsFilteredOut && !IsCurrentlyHiddenByOtherField, base.ComponentVisual.UIInspector.IsUsingSplitView ? (base.ComponentVisual.UIInspector.UnfoldArrayInTheSamePanelInSplitView ? 1 : 0) : (hierarchyDepth + 1));
		}
	}

	public override void ForceFoldAllFieldsButOne(UIField fieldToKeepUnfolded, int startingAtHierarchyIndex)
	{
		base.ForceFoldAllFieldsButOne(fieldToKeepUnfolded, startingAtHierarchyIndex);
		foreach (UIField elementField in _elementFields)
		{
			elementField.ForceFoldAllFieldsButOne(fieldToKeepUnfolded, startingAtHierarchyIndex);
		}
	}

	public void RefreshUnfoldedItemsBeforeRemoveAtIndex(int index)
	{
		for (int i = index; i < _elementFields.Count - 2; i++)
		{
			UIField uIField = _elementFields[i];
			bool isUnfolded = _elementFields[i + 1].IsUnfolded;
			if (uIField.IsUnfolded != isUnfolded)
			{
				uIField.OnButtonUnfoldPressed();
			}
		}
	}

	public override void OnSearchTextChanged()
	{
		UIInspector uIInspector = base.ComponentVisual.UIInspector;
		_searchValue = UIFieldGameObject.InputField2.text.ToLower();
		if (base.ComponentVisual.UIInspector.FromSettingSearch)
		{
			base.ComponentVisual.UIInspector.UnfoldSearchStack.Clear();
			base.ComponentVisual.UIInspector.FromSettingSearch = false;
		}
		PlayerPrefs.SetString(PlayerPrefsSearchTerms, _searchValue);
		uIInspector.SetLayoutDirty();
	}

	public override void OnSetUnfoldPressed(bool isUnfold)
	{
		base.OnSetUnfoldPressed(isUnfold);
		if (isUnfold)
		{
			PlayerPrefs.SetInt(PlayerPrefsUnfolded, 1);
		}
		else
		{
			PlayerPrefs.DeleteKey(PlayerPrefsUnfolded);
		}
	}

	public override void DestroyField()
	{
		foreach (UIField elementField in _elementFields)
		{
			elementField.DestroyField();
		}
		_elementFields.Clear();
		base.DestroyField();
	}
}
