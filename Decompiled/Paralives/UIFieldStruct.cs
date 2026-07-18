using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class UIFieldStruct : UIField
{
	private Dictionary<string, UIField> _fields = new Dictionary<string, UIField>();

	private bool _inited;

	public override bool CanUnfold => true;

	public List<string> UnfoldSearchStack { get; set; } = new List<string>();

	public SettingItemReferenceAttribute OverrideSettingReferenceAttribute { get; set; }

	public override void SetValue(object fieldObject)
	{
		if (!base.IsUnfolded)
		{
			return;
		}
		if (!_inited)
		{
			_inited = true;
			if (fieldObject == null)
			{
				Type fieldType = base.ObjectHierarchy[base.ObjectHierarchy.Count - 1].FieldType;
				fieldObject = ((fieldType == typeof(string)) ? string.Empty : Activator.CreateInstance(fieldType));
				SetFieldValue(fieldObject);
			}
			FieldInfo[] fields = base.FieldType.GetFields();
			string text = string.Empty;
			ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(base.FieldType, typeof(ClassGUIDAttribute));
			if (classGUIDAttribute != null)
			{
				text = classGUIDAttribute.GUIDFieldName;
			}
			TranslatedLabelAttribute[] array = (TranslatedLabelAttribute[])Attribute.GetCustomAttributes(base.FieldType, typeof(TranslatedLabelAttribute));
			int num = 0;
			foreach (FieldInfo fieldInfo in fields)
			{
				if (base.ComponentVisual.LimitedFieldVisibility && !Attribute.IsDefined(fieldInfo, typeof(VisibleInInspectorAttribute)))
				{
					continue;
				}
				UIField uIField = null;
				if (Attribute.IsDefined(fieldInfo, typeof(HeaderAttribute)))
				{
					uIField = base.ComponentVisual.InstantiateFieldPrefab(typeof(HeaderAttribute), fieldInfo, HierarchyDepthForSplitView + 1);
					uIField.UIFieldGameObject.transform.SetSiblingIndex(UIFieldGameObject.transform.GetSiblingIndex() + ++num);
					foreach (ObjectHierarchyItem item in base.ObjectHierarchy)
					{
						uIField.ObjectHierarchy.Add(item);
					}
					uIField.ObjectHierarchy.Add(new ObjectHierarchyItem(fieldInfo.Name, fieldInfo.FieldType, -1, 0uL));
					uIField.HierarchyDepthForSplitView = HierarchyDepthForSplitView + 1;
					uIField.Init(base.ComponentVisual);
					uIField.CanHideBasedOnFieldGameObjectIsActive = true;
					_fields.Add(fieldInfo.Name + "Header", uIField);
					string text2 = ((HeaderAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(HeaderAttribute))).header;
					if (array.Length != 0)
					{
						text2 = "UIControlPanelHeader_" + text2;
					}
					uIField.UIFieldGameObject.LabelFieldName.Key = text2;
				}
				UIField uIField2 = base.ComponentVisual.InstantiateFieldPrefab(fieldInfo.FieldType, fieldInfo, HierarchyDepthForSplitView + 1, globalObjectHasTranslatedLabel: false, OverrideSettingReferenceAttribute);
				uIField2.UIFieldGameObject.transform.SetSiblingIndex(UIFieldGameObject.transform.GetSiblingIndex() + ++num);
				foreach (ObjectHierarchyItem item2 in base.ObjectHierarchy)
				{
					uIField2.ObjectHierarchy.Add(item2);
				}
				uIField2.ObjectHierarchy.Add(new ObjectHierarchyItem(fieldInfo.Name, fieldInfo.FieldType, -1, 0uL));
				uIField2.HierarchyDepthForSplitView = HierarchyDepthForSplitView + 1;
				uIField2.HasDisableInspectorEditionAttribute = Attribute.IsDefined(fieldInfo, typeof(DisableInspectorEditionAttribute));
				uIField2.HasSettingNoSerializeEditionAttribute = Attribute.IsDefined(fieldInfo, typeof(SettingNoSerializeAttribute));
				if (array.Length != 0)
				{
					uIField2.TranslationAttribute = array[0].Prefix;
				}
				else
				{
					uIField2.TranslationAttribute = "";
				}
				if (Attribute.IsDefined(fieldInfo, typeof(TooltipAttribute)))
				{
					TooltipAttribute tooltipAttribute = (TooltipAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(TooltipAttribute));
					uIField2.TooltipText = tooltipAttribute.Text;
				}
				VisibilityBasedOnRootClassAttribute.SetFieldProperties(uIField2, fieldInfo);
				VisibilityBasedOnBoolFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fields);
				VisibilityBasedOnSkinTagBoolFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fields);
				VisibilityBasedOnEnumFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fields);
				VisibilityBasedOnUndefinedUlongFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fields);
				TranslatedTextAttribute.SetFieldProperties(uIField2, fieldInfo, _fields);
				AlwaysHiddenAttribute.SetFieldProperties(uIField2, fieldInfo);
				MainModOnlyAttribute.SetFieldProperties(uIField2, fieldInfo);
				if (uIField2 is UIFieldULong)
				{
					bool num2 = Attribute.IsDefined(fieldInfo, typeof(AutoGUIDAttribute));
					bool flag = text != string.Empty && text == fieldInfo.Name;
					if (num2 || flag)
					{
						((UIFieldULong)uIField2).AutoGenerateGUID = true;
					}
				}
				uIField2.Init(base.ComponentVisual);
				if (uIField != null)
				{
					uIField.HideBasedOnThisField = uIField2;
				}
				_fields.Add(fieldInfo.Name, uIField2);
				base.ComponentVisual.UIInspector.ProcessUnfoldSearchStack(UnfoldSearchStack, uIField2, fieldInfo.Name);
			}
		}
		if (fieldObject != null)
		{
			FieldInfo[] fields2 = base.FieldType.GetFields();
			foreach (FieldInfo fieldInfo2 in fields2)
			{
				if (!base.ComponentVisual.LimitedFieldVisibility || Attribute.IsDefined(fieldInfo2, typeof(VisibleInInspectorAttribute)))
				{
					UIField uIField3 = _fields[fieldInfo2.Name];
					uIField3.SetValue(fieldInfo2.GetValue(fieldObject));
					if (uIField3.HierarchyDepthForSplitView > base.ComponentVisual.UIInspector.HighestSplitViewPanelIndexUsed)
					{
						base.ComponentVisual.UIInspector.HighestSplitViewPanelIndexUsed = uIField3.HierarchyDepthForSplitView;
					}
				}
			}
		}
		foreach (KeyValuePair<string, UIField> field in _fields)
		{
			field.Value.RefreshFieldVisibilityBasedOnOtherFieldValue();
		}
	}

	public override void DestroyField()
	{
		foreach (KeyValuePair<string, UIField> field in _fields)
		{
			field.Value.DestroyField();
		}
		_fields.Clear();
		base.DestroyField();
	}

	public override void RefreshTransformSiblingOrderAndVisibility(ref int siblingIndex, bool visibleInHierarchty, int hierarchyDepth = 0)
	{
		base.RefreshTransformSiblingOrderAndVisibility(ref siblingIndex, visibleInHierarchty, hierarchyDepth);
		foreach (KeyValuePair<string, UIField> field in _fields)
		{
			field.Value.RefreshTransformSiblingOrderAndVisibility(ref siblingIndex, visibleInHierarchty && base.IsUnfolded && !base.IsFilteredOut && !IsCurrentlyHiddenByOtherField, (!base.ComponentVisual.UIInspector.IsUsingSplitView) ? (hierarchyDepth + 1) : 0);
		}
	}

	public override void ForceFoldAllFieldsButOne(UIField fieldToKeepUnfolded, int startingAtHierarchyIndex)
	{
		base.ForceFoldAllFieldsButOne(fieldToKeepUnfolded, startingAtHierarchyIndex);
		foreach (KeyValuePair<string, UIField> field in _fields)
		{
			field.Value.ForceFoldAllFieldsButOne(fieldToKeepUnfolded, startingAtHierarchyIndex);
		}
	}
}
