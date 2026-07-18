using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIField
{
	public UIFieldGameObject UIFieldGameObject;

	public bool IsCurrentlyHiddenByOtherField;

	public bool CanHideBasedOnBoolField;

	public bool CanHideBasedOnBoolFieldIfTrue = true;

	public bool CanHideBasedOnUndefiniedUlongField;

	public bool CanHideBasedOnUndefiniedUlongFieldIfZero;

	public bool CanHideBasedOnEnumField;

	public bool CanHideBasedOnEnumFieldIsBitFlag;

	public int[] CanHideBasedOnEnumFieldValues;

	public bool CanHideBasedOnEnumFieldValuesNot;

	public bool CanHideBasedOnFieldGameObjectIsActive;

	public UIField HideBasedOnThisField;

	public UIField HideBasedOnThisUndefinedUlongField;

	public UIField HideBasedOnThisBoolField;

	public UIField HideBasedOnThisSkinTagField;

	public UIField HideBasedOnThisEnumField;

	public bool CanHideBasedOnRootClass;

	public Type[] HideBasedOnRootClasses;

	public bool CanHideBasedOnSkinTagBoolField;

	public string HideBasedOnSkinTagBoolField;

	public bool AlwaysHidden;

	public bool HideBasedOnEditingMainMod;

	protected const float _defaultOffsetX = 34f;

	protected const float _depthOffsetX = 30f;

	protected const float _deleteButtonContentOffset = -45f;

	public int HierarchyDepthForSplitView;

	public UIInspectorComponentVisual ComponentVisual { get; private set; }

	public bool IsUnfolded { get; set; }

	public bool IsFilteredOut { get; set; }

	public virtual bool CanUnfold => false;

	public UIFieldArray ParentArray { get; set; }

	public bool ParentIsArrayOrList => ParentArray != null;

	public bool HasDisableInspectorEditionAttribute { get; set; }

	public bool HasSettingNoSerializeEditionAttribute { get; set; }

	public string TranslationAttribute { get; set; }

	public int InspectorFieldOrder { get; set; }

	public string TooltipText { get; set; }

	public int RoundDecimal { get; set; } = -1;

	public List<ObjectHierarchyItem> ObjectHierarchy { get; private set; } = new List<ObjectHierarchyItem>();

	public string FieldName => ObjectHierarchy[ObjectHierarchy.Count - 1].FieldName;

	public Type FieldType => ObjectHierarchy[ObjectHierarchy.Count - 1].FieldType;

	public int ArrayIndex => ObjectHierarchy[ObjectHierarchy.Count - 1].ArrayIndex;

	public void Init(UIInspectorComponentVisual componentVisual)
	{
		ComponentVisual = componentVisual;
		if (UIFieldGameObject.LabelFieldName != null)
		{
			if (TranslationAttribute == "")
			{
				UIFieldGameObject.LabelFieldName.Text.text = GetFormattedFieldName();
			}
			else
			{
				UIFieldGameObject.LabelFieldName.Key = GetFormattedFieldName();
			}
		}
		else
		{
			Debug.LogError("UIFieldGameObject's LabelFieldName is null for " + GetType().Name + ".");
		}
		Init();
		RefreshFoldButtonImage();
		bool flag = ComponentVisual.UIInspector.SelectedObject != null;
		UIFieldGameObject.ButtonDelete?.gameObject.SetActive(ParentIsArrayOrList && (ModManager.Instance.IsMainModBeingEdited || flag || ParentArray.IsGUIDClassList));
		UIFieldGameObject.TooltipOpener.enabled = TooltipText != null && TooltipText.Length > 0;
		UIFieldGameObject.TooltipOpener.TextToShow = TooltipText;
		UIFieldGameObject.GameObject = UIFieldGameObject.gameObject;
	}

	public virtual void SetValue(object fieldObject)
	{
	}

	public virtual void DestroyField()
	{
		UnityEngine.Object.Destroy(UIFieldGameObject.gameObject);
	}

	public virtual void Init()
	{
	}

	public virtual void SetInspectorColor(Color color)
	{
		UIFieldGameObject.LabelFieldName.Text.color = color;
	}

	public virtual void OnSliderValueChanged()
	{
	}

	public virtual void OnActionButtonClicked()
	{
	}

	public virtual void OnButtonPressedAtIndex(int index)
	{
	}

	public virtual void OnSearchTextChanged()
	{
	}

	public virtual void OnDragStarted(Vector2 position)
	{
		if (ArrayIndex != -1)
		{
			ComponentVisual.ArrayIndexOfFieldBeingDragged = ArrayIndex;
			ComponentVisual.ObjectHierarchyOfArrayBeingDragged.Clear();
			ComponentVisual.ObjectHierarchyOfArrayBeingDragged.AddRange(ObjectHierarchy.GetRange(0, ObjectHierarchy.Count - 1));
			OnSetUnfoldPressed(isUnfold: false);
		}
	}

	public virtual void OnDragging(Vector2 position)
	{
	}

	public virtual void OnDragEnded(Vector2 position)
	{
	}

	protected void SetFieldValue(object value)
	{
		ComponentVisual.SetFieldValue(value, ObjectHierarchy, !HasSettingNoSerializeEditionAttribute);
	}

	public string GetFormattedFieldName()
	{
		if (ArrayIndex >= 0)
		{
			return "Item " + ArrayIndex;
		}
		if (TranslationAttribute != "")
		{
			return TranslationAttribute + FieldName;
		}
		if (FieldName.Contains("."))
		{
			return FormatService.AddSpacesBetweenUpperCamelCaseWords(FieldName.Substring(FieldName.LastIndexOf(".")));
		}
		return FormatService.AddSpacesBetweenUpperCamelCaseWords(FieldName);
	}

	public virtual void RefreshTransformSiblingOrderAndVisibility(ref int siblingIndex, bool visibleInHierarchy, int hierarchyDepth = 0)
	{
		bool flag = visibleInHierarchy && !IsFilteredOut && !IsCurrentlyHiddenByOtherField;
		UIFieldGameObject.GameObject.SetActive(flag);
		UIFieldGameObject.GameObjectActive = flag;
		UIFieldGameObject.transform.SetSiblingIndex(siblingIndex);
		UIFieldGameObject.ContentRectTransform.offsetMin = new Vector2(34f + 30f * (float)hierarchyDepth, UIFieldGameObject.ContentRectTransform.offsetMin.y);
		UIFieldGameObject.ContentRectTransform.offsetMax = new Vector2(ParentIsArrayOrList ? (-45f) : UIFieldGameObject.ContentRectTransform.offsetMax.x, UIFieldGameObject.ContentRectTransform.offsetMax.y);
		Selectable[] componentsInChildren = UIFieldGameObject.GetComponentsInChildren<Selectable>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
		}
		siblingIndex++;
	}

	public virtual void ForceFoldAllFieldsButOne(UIField fieldToKeepUnfolded, int startingAtHierarchyIndex)
	{
		if (this != fieldToKeepUnfolded && ObjectHierarchy.Count == startingAtHierarchyIndex)
		{
			OnSetUnfoldPressed(isUnfold: false);
		}
	}

	public void OnButtonUnfoldPressed()
	{
		OnSetUnfoldPressed(!IsUnfolded);
		if (IsUnfolded && (ComponentVisual.UIInspector.ForceOnlyOneUnfoldedItemAtATime || (ComponentVisual.UIInspector.IsUsingSplitView && (this is UIFieldStruct || (this is UIFieldArray && !ComponentVisual.UIInspector.UnfoldArrayInTheSamePanelInSplitView)))))
		{
			ComponentVisual.ForceFoldAllFieldsButOne(this, ObjectHierarchy.Count);
		}
	}

	public virtual void OnSetUnfoldPressed(bool isUnfold)
	{
		IsUnfolded = isUnfold;
		RefreshFoldButtonImage();
		ComponentVisual.IsLayoutDirty = true;
	}

	public void RefreshFoldButtonImage()
	{
		if (!(UIFieldGameObject.ImageButtonUnfold == null))
		{
			UIFieldGameObject.ImageButtonUnfold.enabled = CanUnfold;
			if (CanUnfold)
			{
				UIFieldGameObject.ImageButtonUnfold.sprite = (IsUnfolded ? UIFieldGameObject.SpriteUnfolded : UIFieldGameObject.SpriteFolded);
			}
			bool flag = ComponentVisual.UIInspector.IsUsingSplitView && IsUnfolded && (this is UIFieldStruct || (this is UIFieldArray && !ComponentVisual.UIInspector.UnfoldArrayInTheSamePanelInSplitView));
			UIFieldGameObject.ImageHighlighted.SetActive(flag);
			if (ComponentVisual.UIInspector.IsUsingSplitView && flag)
			{
				ComponentVisual.UIInspector.SplitViewPanelNames[HierarchyDepthForSplitView + 1] = UIFieldGameObject.LabelFieldName.Key;
			}
		}
	}

	public void RefreshInDrag(bool inDrag)
	{
		UIFieldGameObject.ContentRectTransform.gameObject.SetActive(!inDrag);
		UIFieldGameObject.ImageInDrag.SetActive(inDrag);
	}

	public void OnButtonDeletePressed()
	{
		UI.Get<UIPrompt>().ShowYesNo("UIPrompt_Delete", "UIPrompt_DeleteElementWarning", OnDeleteConfirmCallback, defaultIsYes: true, null, 0uL, 0uL);
	}

	private void OnDeleteConfirmCallback()
	{
		ParentArray.RefreshUnfoldedItemsBeforeRemoveAtIndex(ArrayIndex);
		List<ObjectHierarchyItem> list = new List<ObjectHierarchyItem>(ObjectHierarchy);
		list.RemoveAt(list.Count - 1);
		ComponentVisual.RemoveArrayElementAtIndex(ArrayIndex, list);
	}

	public virtual void OnEndEdit()
	{
	}

	public void RefreshFieldVisibilityBasedOnOtherFieldValue()
	{
		bool flag = true;
		if (AlwaysHidden)
		{
			flag = false;
		}
		if (CanHideBasedOnFieldGameObjectIsActive)
		{
			flag &= HideBasedOnThisField.UIFieldGameObject.GameObjectActive;
		}
		if (CanHideBasedOnBoolField && HideBasedOnThisBoolField.UIFieldGameObject.Toggle1 != null)
		{
			flag &= (!CanHideBasedOnBoolFieldIfTrue || HideBasedOnThisBoolField.UIFieldGameObject.GameObjectActive) && HideBasedOnThisBoolField.UIFieldGameObject.Toggle1.isOn == CanHideBasedOnBoolFieldIfTrue;
		}
		if (CanHideBasedOnUndefiniedUlongField)
		{
			ulong num = 0uL;
			bool flag2 = false;
			if (HideBasedOnThisUndefinedUlongField is UIFieldULongSettingItemReference)
			{
				num = (HideBasedOnThisUndefinedUlongField as UIFieldULongSettingItemReference).CurrentGUIDValue;
				flag2 = true;
			}
			else if (HideBasedOnThisUndefinedUlongField is UIFieldAssetReference)
			{
				num = (HideBasedOnThisUndefinedUlongField as UIFieldAssetReference).CurrentGUIDValue;
				flag2 = true;
			}
			if (flag2)
			{
				flag &= HideBasedOnThisUndefinedUlongField.UIFieldGameObject.GameObjectActive && num == 0 == CanHideBasedOnUndefiniedUlongFieldIfZero;
			}
		}
		UIFieldEnum targetEnumField;
		if (CanHideBasedOnEnumField && HideBasedOnThisEnumField is UIFieldEnum)
		{
			targetEnumField = (UIFieldEnum)HideBasedOnThisEnumField;
			flag &= HideBasedOnThisEnumField.UIFieldGameObject.GameObjectActive && ContainsEnumValue();
		}
		if (CanHideBasedOnRootClass)
		{
			flag &= IsInRootClass();
		}
		if (CanHideBasedOnSkinTagBoolField)
		{
			ulong currentGUIDValue = (HideBasedOnThisSkinTagField as UIFieldULongSettingItemReference).CurrentGUIDValue;
			if (currentGUIDValue == 0L)
			{
				flag = false;
			}
			else
			{
				SkinPropertyTag skinPropertyTagByGUID = Settings.Get<Skins>().GetSkinPropertyTagByGUID(currentGUIDValue);
				bool flag3 = (bool)skinPropertyTagByGUID.GetType().GetField(HideBasedOnSkinTagBoolField).GetValue(skinPropertyTagByGUID);
				flag = flag && flag3;
			}
		}
		if (HideBasedOnEditingMainMod)
		{
			flag = ModManager.Instance.IsMainModBeingEdited;
		}
		if (UIFieldGameObject.GameObjectActive != flag)
		{
			IsCurrentlyHiddenByOtherField = !flag;
			ComponentVisual.IsLayoutDirty = true;
		}
		bool ContainsEnumValue()
		{
			int[] canHideBasedOnEnumFieldValues = CanHideBasedOnEnumFieldValues;
			foreach (int num2 in canHideBasedOnEnumFieldValues)
			{
				if (CanHideBasedOnEnumFieldIsBitFlag)
				{
					if ((targetEnumField.CurrentEnumValue & num2) == num2)
					{
						return !CanHideBasedOnEnumFieldValuesNot;
					}
				}
				else if (targetEnumField.CurrentEnumValue == num2)
				{
					return !CanHideBasedOnEnumFieldValuesNot;
				}
			}
			return CanHideBasedOnEnumFieldValuesNot;
		}
		bool IsInRootClass()
		{
			Type[] hideBasedOnRootClasses = HideBasedOnRootClasses;
			foreach (Type type in hideBasedOnRootClasses)
			{
				if (ComponentVisual.ObjectType == type)
				{
					return true;
				}
			}
			return false;
		}
	}
}
