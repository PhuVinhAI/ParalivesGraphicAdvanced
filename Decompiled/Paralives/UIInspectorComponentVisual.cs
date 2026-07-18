using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Setting;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class UIInspectorComponentVisual : MonoBehaviour
{
	[Header("References")]
	public UIInspector UIInspector;

	public GameObject ComponentHeader;

	public TextMeshProUGUI LabelObjectName;

	public GameObject ButtonDelete;

	public GameObject ButtonHelpLink;

	public Transform Content;

	public RectTransform VerticalLayoutRectTransform;

	[Header("Field Items")]
	public UIFieldGameObject FieldDefault;

	public UIFieldGameObject FieldLabel;

	public UIFieldGameObject FieldAnimationCurve;

	public UIFieldGameObject FieldHeader;

	public UIFieldGameObject FieldInput1;

	public UIFieldGameObject FieldInput2;

	public UIFieldGameObject FieldInput3;

	public UIFieldGameObject FieldInput4;

	public UIFieldGameObject FieldInputMinutes;

	public UIFieldGameObject FieldSlider;

	public UIFieldGameObject FieldToggle1;

	public UIFieldGameObject FieldToggle2;

	public UIFieldGameObject FieldToggle3;

	public UIFieldGameObject FieldToggle4;

	public UIFieldGameObject FieldButton;

	public UIFieldGameObject FieldButtonPlayStop;

	public UIFieldGameObject FieldAudioContainerSettingReference;

	public UIFieldGameObject FieldAssetReference;

	public UIFieldGameObject FieldPrefabAssetReference;

	public UIFieldGameObject FieldArray;

	public UIFieldGameObject FieldTranslatedText;

	public UIFieldGameObject FieldKeyBinding;

	public UIFieldGameObject FieldGUIDReference;

	public UIFieldGameObject FieldInputGUID;

	public UIFieldGameObject FieldLabelBrainLogicLine;

	public GameObject FieldImposterForArrayItemDrag;

	private Dictionary<string, UIField> _fieldItems = new Dictionary<string, UIField>();

	private int _layoutDirtyFrameCount = 2;

	private int _lastFrameWithErrorMessage;

	private string _helpPageLink;

	public object ClassObject { get; private set; }

	public Type ObjectType { get; private set; }

	public bool IsSettingAssetClass { get; private set; }

	public bool LimitedFieldVisibility { get; set; }

	public bool IsLayoutDirty
	{
		get
		{
			return _layoutDirtyFrameCount > 0;
		}
		set
		{
			if (value)
			{
				_layoutDirtyFrameCount = 2;
			}
			else
			{
				_layoutDirtyFrameCount--;
			}
		}
	}

	public bool UserJustChangedAField { get; private set; }

	public List<ObjectHierarchyItem> ObjectHierarchyOfArrayBeingDragged { get; set; } = new List<ObjectHierarchyItem>();

	public int ArrayIndexOfFieldBeingDragged { get; set; } = -1;

	public bool IsDraggingAField => ArrayIndexOfFieldBeingDragged != -1;

	public List<string> UnfoldSearchStack { get; set; } = new List<string>();

	public void SetUserJustChangedAField()
	{
		UserJustChangedAField = true;
		if (ItemManager.Instance.ItemInEdition != null)
		{
			ItemManager.Instance.ItemInEditionDirtyFrames = 2;
		}
	}

	public void InitForClassObject(object obj, Type type)
	{
		ClassObject = obj;
		IsSettingAssetClass = Settings.Exists(type);
		Initialize(obj, type);
		if (ClassObject is SettingBase settingBase)
		{
			settingBase.Start();
		}
	}

	private void Initialize(Type type)
	{
		ObjectType = type;
		ComponentHeader.SetActive(value: true);
		LabelObjectName.text = GetComponentNameWithoutNamespace(type);
		ButtonDelete.SetActive(IsRemoveableComponent());
	}

	private void Initialize(object obj, Type type)
	{
		ObjectType = obj.GetType();
		LimitedFieldVisibility = type.IsDefined(typeof(LimitedInspectorVisibilityAttribute), inherit: true);
		bool flag = true;
		ButtonHelpLink.SetActive(value: false);
		if (type.IsDefined(typeof(InspectorComponentHeaderAttribute), inherit: true))
		{
			InspectorComponentHeaderAttribute inspectorComponentHeaderAttribute = (InspectorComponentHeaderAttribute)Attribute.GetCustomAttribute(type, typeof(InspectorComponentHeaderAttribute));
			flag = inspectorComponentHeaderAttribute.ShowHeader;
			ButtonHelpLink.SetActive(value: true);
			_helpPageLink = inspectorComponentHeaderAttribute.HelpPageLink;
		}
		ComponentHeader.SetActive(UIInspector.ShowObjectTypeHeader && flag);
		LabelObjectName.text = GetComponentNameWithoutNamespace(type);
		ButtonDelete.SetActive(IsRemoveableComponent());
		TranslatedLabelAttribute[] array = (TranslatedLabelAttribute[])Attribute.GetCustomAttributes(type, typeof(TranslatedLabelAttribute));
		bool globalObjectHasTranslatedLabel = array.Length != 0;
		FieldInfo[] fields = ObjectType.GetFields();
		List<UIField> list = new List<UIField>();
		Dictionary<string, UIField> dictionary = new Dictionary<string, UIField>();
		bool flag2 = false;
		foreach (FieldInfo fieldInfo in fields)
		{
			if (LimitedFieldVisibility && !Attribute.IsDefined(fieldInfo, typeof(VisibleInInspectorAttribute)))
			{
				continue;
			}
			UIField uIField = null;
			if (Attribute.IsDefined(fieldInfo, typeof(HeaderAttribute)))
			{
				uIField = InstantiateFieldPrefab(typeof(HeaderAttribute), fieldInfo, 0);
				uIField.ObjectHierarchy.Add(new ObjectHierarchyItem(fieldInfo.Name, fieldInfo.FieldType, -1, 0uL));
				uIField.Init(this);
				uIField.CanHideBasedOnFieldGameObjectIsActive = true;
				dictionary.Add(fieldInfo.Name, uIField);
				string text = ((HeaderAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(HeaderAttribute))).header;
				if (array.Length != 0)
				{
					text = "UIControlPanelHeader_" + text;
				}
				uIField.UIFieldGameObject.LabelFieldName.Key = text;
			}
			UIField uIField2 = InstantiateFieldPrefab(fieldInfo.FieldType, fieldInfo, 0, globalObjectHasTranslatedLabel);
			uIField2.ObjectHierarchy.Add(new ObjectHierarchyItem(fieldInfo.Name, fieldInfo.FieldType, -1, 0uL));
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
			VisibilityBasedOnBoolFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fieldItems);
			VisibilityBasedOnSkinTagBoolFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fieldItems);
			VisibilityBasedOnEnumFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fieldItems);
			VisibilityBasedOnUndefinedUlongFieldAttribute.SetFieldProperties(uIField2, fieldInfo, _fieldItems);
			AlwaysHiddenAttribute.SetFieldProperties(uIField2, fieldInfo);
			MainModOnlyAttribute.SetFieldProperties(uIField2, fieldInfo);
			if (uIField2 is UIFieldULong && Attribute.IsDefined(fieldInfo, typeof(AutoGUIDAttribute)))
			{
				((UIFieldULong)uIField2).AutoGenerateGUID = true;
			}
			InspectorOrderAttribute[] array2 = (InspectorOrderAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(InspectorOrderAttribute));
			if (array2.Length != 0)
			{
				uIField2.InspectorFieldOrder = array2[0].Order;
				flag2 = true;
			}
			uIField2.Init(this);
			if (uIField != null)
			{
				uIField.HideBasedOnThisField = uIField2;
			}
			list.Add(uIField2);
			_fieldItems.Add(fieldInfo.Name, uIField2);
			UIInspector.ProcessUnfoldSearchStack(UnfoldSearchStack, uIField2, fieldInfo.Name);
		}
		if (flag2)
		{
			list.Sort((UIField x, UIField y) => x.InspectorFieldOrder.CompareTo(y.InspectorFieldOrder));
		}
		_fieldItems.Clear();
		foreach (UIField item in list)
		{
			if (dictionary.ContainsKey(item.FieldName))
			{
				_fieldItems.Add(item.FieldName + "Header", dictionary[item.FieldName]);
			}
			_fieldItems.Add(item.FieldName, item);
		}
	}

	public static string GetComponentNameWithoutNamespace(Type type)
	{
		string text = type.ToString();
		if (text.Contains("."))
		{
			return text.Substring(text.LastIndexOf(".") + 1);
		}
		return text;
	}

	public void RefreshFieldValues(object obj)
	{
		int siblingIndex = 1;
		foreach (KeyValuePair<string, UIField> fieldItem in _fieldItems)
		{
			string key = fieldItem.Key;
			FieldInfo field = obj.GetType().GetField(key);
			UIField value = fieldItem.Value;
			if (field != null)
			{
				value.SetValue(field.GetValue(obj));
			}
			value.RefreshFieldVisibilityBasedOnOtherFieldValue();
			if (IsLayoutDirty)
			{
				value.RefreshTransformSiblingOrderAndVisibility(ref siblingIndex, visibleInHierarchy: true);
			}
		}
		if (UserJustChangedAField && UIInspector.ActionUserChangedAField != null)
		{
			UIInspector.ActionUserChangedAField();
		}
		if (ClassObject is SettingBase settingBase)
		{
			settingBase.Update();
			if (UserJustChangedAField)
			{
				settingBase.UpdateWhenDirty();
			}
		}
		UserJustChangedAField = false;
	}

	private void LateUpdate()
	{
		if (IsLayoutDirty)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(VerticalLayoutRectTransform);
			LayoutRebuilder.ForceRebuildLayoutImmediate(UIInspector.VerticalLayoutRectTransform);
			RebuildSelectableNavigation();
			IsLayoutDirty = false;
		}
	}

	private void RebuildSelectableNavigation()
	{
		Selectable selectable = null;
		Selectable[] componentsInChildren = Content.GetComponentsInChildren<Selectable>(includeInactive: false);
		foreach (Selectable selectable2 in componentsInChildren)
		{
			if (selectable != null)
			{
				selectable.navigation = new Navigation
				{
					selectOnUp = selectable.navigation.selectOnUp,
					selectOnDown = selectable2,
					mode = Navigation.Mode.Explicit
				};
				selectable2.navigation = new Navigation
				{
					selectOnUp = selectable,
					mode = Navigation.Mode.Explicit
				};
			}
			selectable = selectable2;
		}
	}

	private void OnDestroy()
	{
		DestroyComponentVisual();
	}

	public void DestroyComponentVisual()
	{
		foreach (KeyValuePair<string, UIField> fieldItem in _fieldItems)
		{
			fieldItem.Value.DestroyField();
		}
		_fieldItems.Clear();
	}

	private void ShowError(string message, string consoleError)
	{
		if (Time.frameCount - _lastFrameWithErrorMessage >= 360)
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, message);
			Debug.LogError(consoleError);
			_lastFrameWithErrorMessage = Time.frameCount;
		}
	}

	public void SetFieldValue(object objFieldValue, List<ObjectHierarchyItem> objectHierarchy, bool saveSettingAsset)
	{
		object sourceObject = ClassObject;
		Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg($"<b>---> SetFieldValue {objFieldValue} on ObjectType:{ObjectType} ClassObject:{sourceObject} on modGuid:{UIInspector.OverrideModInWhichToEditSettings}</b>", "SetFieldValue", 321, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\PrefabEditor\\UIInspectorComponentVisual.cs");
		ulong num = ModManager.Instance.ModBeingEdited;
		if (UIInspector.OverrideModInWhichToEditSettings.IsSome(out var value))
		{
			num = value;
		}
		if (IsSettingAssetClass && saveSettingAsset)
		{
			if (num == 0L)
			{
				ShowError(TranslationManager.Get("UIMods_SelectAModToEdit"), $"Cannot set field value on {ObjectType} because no mod is being edited.");
				return;
			}
			if (num != ModManager.MainModGUID && num != ModManager.Instance.MyOptionsMod.GUID && !ObjectHierarchyService.AllGuidedArray(sourceObject, objectHierarchy))
			{
				UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, $"Unsupported change on none-ClassGUIDAttribute class {ObjectType}.");
				Debug.LogError($"Unsuported set size on none-ClassGUIDAttribute class, {ObjectType}");
				return;
			}
		}
		ObjectHierarchyService.SetFieldValueInObjectHierarchy(ref sourceObject, objFieldValue, objectHierarchy, 0, out var _);
		if (IsSettingAssetClass && saveSettingAsset)
		{
			SettingModificationUtils.SetField(AssetManager.Instance.GetOrCreateSettingOfTypeInMod(ObjectType, num), objFieldValue, objectHierarchy, SetType.Set);
		}
		SetUserJustChangedAField();
	}

	public void SetFieldArraySize(int newArraySize, List<ObjectHierarchyItem> objectHierarchy, bool saveSettingAsset = true)
	{
		object sourceObject = ClassObject;
		ulong num = ModManager.Instance.ModBeingEdited;
		if (UIInspector.OverrideModInWhichToEditSettings.IsSome(out var value))
		{
			num = value;
		}
		if (num == 0L && IsSettingAssetClass)
		{
			ShowError(TranslationManager.Get("UIMods_SelectAModToEdit"), $"Cannot set array size on {ObjectType} because no mod is being edited.");
			return;
		}
		if (newArraySize < 0)
		{
			newArraySize = 0;
		}
		Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg($"<b>---> SetFieldArraySize {newArraySize} on {sourceObject}</b>", "SetFieldArraySize", 376, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\PrefabEditor\\UIInspectorComponentVisual.cs");
		List<ArrayIndexAndGUID> addedElements = new List<ArrayIndexAndGUID>();
		ObjectHierarchyService.SetFieldArraySizeInObjectHierarchy(ref sourceObject, newArraySize, objectHierarchy, 0, ref addedElements);
		if (!saveSettingAsset)
		{
			return;
		}
		AssetSetting orCreateSettingOfTypeInMod = AssetManager.Instance.GetOrCreateSettingOfTypeInMod(ObjectType, num);
		if (ModManager.Instance.IsMainModBeingEdited)
		{
			SettingModificationUtils.SetField(orCreateSettingOfTypeInMod, newArraySize, objectHierarchy, SetType.SetArraySize);
		}
		ObjectHierarchyService.NavigateToLeaf(ref sourceObject, objectHierarchy, 0);
		foreach (ArrayIndexAndGUID item in addedElements)
		{
			if (ModManager.Instance.IsMainModBeingEdited)
			{
				Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg($"<b>---> SetArrayAtIndex {item.ArrayIndex} on ObjectType:{ObjectType} ClassObject:{sourceObject} GUID:{item.GUID}</b>", "SetFieldArraySize", 395, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\PrefabEditor\\UIInspectorComponentVisual.cs");
			}
			else
			{
				Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg($"<b>---> SetArrayAtGUID on ObjectType:{ObjectType} ClassObject:{sourceObject} GUID:{item.GUID}</b>", "SetFieldArraySize", 400, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\PrefabEditor\\UIInspectorComponentVisual.cs");
				SettingModificationUtils.SetField(orCreateSettingOfTypeInMod, item.GUID, objectHierarchy, SetType.AddArrayAtGUID);
			}
			Logger<UIInspectorComponentVisual> logger = Logger<UIInspectorComponentVisual>.GetLogger();
			if (logger != null)
			{
				object[] obj = new object[4] { item.GUID, ObjectType, sourceObject, null };
				ulong gUID = item.GUID;
				obj[3] = gUID.ToString();
				logger.LogMsg(string.Format("<b>---> SetFieldValue {0} on ObjectType:{1} ClassObject:{2} GUID:{3}</b>", obj), "SetFieldArraySize", 405, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\PrefabEditor\\UIInspectorComponentVisual.cs");
			}
			List<ObjectHierarchyItem> list = new List<ObjectHierarchyItem>();
			list.AddRange(objectHierarchy);
			list.Add(new ObjectHierarchyItem(objectHierarchy[objectHierarchy.Count - 1].FieldName, ObjectType, item.ArrayIndex, item.GUID));
			ObjectHierarchyService.NavigateToLeaf(ref sourceObject, list, list.Count - 1);
			ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(sourceObject.GetType(), typeof(ClassGUIDAttribute));
			if (classGUIDAttribute != null)
			{
				list.Add(new ObjectHierarchyItem(classGUIDAttribute.GUIDFieldName, typeof(ulong), -1, 0uL));
				SettingModificationUtils.SetField(orCreateSettingOfTypeInMod, item.GUID, list, SetType.Set);
				if (classGUIDAttribute.CustomModGUID != null && classGUIDAttribute.CustomModGUID.Length > 0 && !ModManager.Instance.IsMainModBeingEdited && ModManager.Instance.ModBeingEdited > 1)
				{
					list.RemoveAt(list.Count - 1);
					list.Add(new ObjectHierarchyItem(classGUIDAttribute.CustomModGUID, typeof(ulong), -1, 0uL));
					SettingModificationUtils.SetField(orCreateSettingOfTypeInMod, ModManager.Instance.ModBeingEdited, list, SetType.Set);
				}
			}
			else if (!ModManager.Instance.IsMainModBeingEdited)
			{
				UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, $"Unsupported change on none-ClassGUIDAttribute class {ObjectType}.");
				Debug.LogError($"Unsuported set size on none-ClassGUIDAttribute class, {sourceObject.GetType()}");
			}
		}
		SetUserJustChangedAField();
		IsLayoutDirty = true;
	}

	public void RemoveArrayElementAtIndex(int arrayIndexToRemove, List<ObjectHierarchyItem> objectHierarchy, bool saveSettingAsset = true)
	{
		ulong num = ModManager.Instance.ModBeingEdited;
		if (UIInspector.OverrideModInWhichToEditSettings.IsSome(out var value))
		{
			num = value;
		}
		if (num == 0L)
		{
			ShowError(TranslationManager.Get("UIMods_SelectAModToEdit"), $"Cannot remove array element at index {arrayIndexToRemove} on {ObjectType} because no mod is being edited.");
			return;
		}
		object sourceObject = ClassObject;
		ObjectHierarchyAndSettingModificationUtils.RemoveArrayElementAtIndex(ref sourceObject, ObjectType, num, arrayIndexToRemove, objectHierarchy, IsSettingAssetClass && saveSettingAsset);
		SetUserJustChangedAField();
		IsLayoutDirty = true;
	}

	public void ReorderArrayElement(int previousArrayIndex, int newArrayIndex, List<ObjectHierarchyItem> objectHierarchy, bool saveSettingAsset = true)
	{
		ulong num = ModManager.Instance.ModBeingEdited;
		if (UIInspector.OverrideModInWhichToEditSettings.IsSome(out var value))
		{
			num = value;
		}
		if (num == 0L)
		{
			ShowError(TranslationManager.Get("UIMods_SelectAModToEdit"), $"Cannot reorder array element from index {previousArrayIndex} to {newArrayIndex} on {ObjectType} because no mod is being edited.");
		}
		else if (newArrayIndex >= 0)
		{
			object sourceObject = ClassObject;
			ObjectHierarchyService.ReorderArrayElement(ref sourceObject, previousArrayIndex, newArrayIndex, objectHierarchy, 0);
			SetUserJustChangedAField();
			if (IsSettingAssetClass && saveSettingAsset)
			{
				AssetSetting orCreateSettingOfTypeInMod = AssetManager.Instance.GetOrCreateSettingOfTypeInMod(ObjectType, num);
				SettingModificationUtils.PreviousArrayElementIndex = previousArrayIndex;
				SettingModificationUtils.SetField(orCreateSettingOfTypeInMod, newArrayIndex, objectHierarchy, SetType.ReorderArrayElement);
			}
			IsLayoutDirty = true;
		}
	}

	public void RemoveComponent()
	{
		UI.Get<UIPrefabEditor>(UIInspector.PlayerOwnerIndex).SetSaveFlag();
		UnityEngine.Object.Destroy(UI.Get<UIPrefabEditor>(UIInspector.PlayerOwnerIndex).Inspector.SelectedObject.GetComponent(ObjectType));
	}

	public void OpenHelpLink()
	{
		if (_helpPageLink != null && _helpPageLink.Length > 1)
		{
			Application.OpenURL(_helpPageLink);
		}
	}

	public bool IsRemoveableComponent()
	{
		if (UIInspector.CanRemoveComponents && ObjectType != typeof(ItemObject) && ObjectType != typeof(ItemObjectRoot))
		{
			return ObjectType != typeof(ItemCubeTransform);
		}
		return false;
	}

	public void ForceFoldAllFieldsButOne(UIField fieldToKeepUnfolded, int startingAtHierarchyIndex)
	{
		foreach (KeyValuePair<string, UIField> fieldItem in _fieldItems)
		{
			fieldItem.Value.ForceFoldAllFieldsButOne(fieldToKeepUnfolded, startingAtHierarchyIndex);
		}
	}

	public T GetAdHocSettingAPISetter<T>(List<ObjectHierarchyItem> ObjectHierarchy) where T : SetterAdHoc, new()
	{
		if (IsSettingAssetClass)
		{
			SetterBase setterBase = new SetterBase
			{
				ObjectHierarchy = new List<ObjectHierarchyItem>(),
				Object = ClassObject,
				Type = ObjectType
			};
			setterBase.ObjectHierarchy.AddRange(ObjectHierarchy);
			return new T
			{
				Setter = setterBase
			};
		}
		return null;
	}

	public UIField InstantiateFieldPrefab(Type fieldType, FieldInfo fieldInfo, int hierarchyDepthForSplitView, bool globalObjectHasTranslatedLabel = false, SettingItemReferenceAttribute overrideSettingReferenceAttribute = null)
	{
		Transform parent = (UIInspector.IsUsingSplitView ? UIInspector.UIInspectorSplitViewPanels.GetSplitViewPanelContent(hierarchyDepthForSplitView) : Content);
		if (fieldType == typeof(HeaderAttribute))
		{
			return InstantiateField<UIFieldHeader>(FieldHeader);
		}
		if (fieldType.IsArray)
		{
			UIFieldArray uIFieldArray = InstantiateField<UIFieldArray>(FieldArray);
			uIFieldArray.IsGenericList = false;
			uIFieldArray.ArrayFieldInfo = fieldInfo;
			ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(fieldType.GetElementType(), typeof(ClassGUIDAttribute));
			uIFieldArray.IsGUIDClassList = classGUIDAttribute != null;
			return uIFieldArray;
		}
		if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>))
		{
			UIFieldArray uIFieldArray2 = InstantiateField<UIFieldArray>(FieldArray);
			uIFieldArray2.IsGenericList = true;
			uIFieldArray2.ArrayFieldInfo = fieldInfo;
			if (fieldType.GetElementType() == null)
			{
				return uIFieldArray2;
			}
			Attribute customAttribute = Attribute.GetCustomAttribute(fieldType.GetElementType(), typeof(ClassGUIDAttribute));
			if (customAttribute != null && customAttribute is ClassGUIDAttribute)
			{
				uIFieldArray2.IsGUIDClassList = true;
			}
			return uIFieldArray2;
		}
		if (fieldType == typeof(byte))
		{
			return InstantiateField<UIFieldInput>(FieldInput1);
		}
		if (fieldType == typeof(int))
		{
			return InstantiateField<UIFieldInput>(FieldInput1);
		}
		if (fieldType == typeof(int2))
		{
			if (fieldInfo.IsDefined(typeof(ScreenResolutionInspectorAttribute), inherit: true))
			{
				return InstantiateField<UIFieldInt2ScreenResolution>(FieldButton);
			}
			return InstantiateField<UIFieldInput>(FieldInput2);
		}
		if (fieldType == typeof(int3))
		{
			return InstantiateField<UIFieldInput>(FieldInput3);
		}
		if (fieldType == typeof(int4))
		{
			return InstantiateField<UIFieldInput>(FieldInput4);
		}
		if (fieldType == typeof(float))
		{
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(SliderAttribute)))
			{
				UIFieldSlider uIFieldSlider = InstantiateField<UIFieldSlider>(FieldSlider);
				SliderAttribute[] array = (SliderAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(SliderAttribute));
				if (array.Length != 0)
				{
					uIFieldSlider.MinValue = array[0].Min;
					uIFieldSlider.MaxValue = array[0].Max;
				}
				return uIFieldSlider;
			}
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(MinutesAttribute)))
			{
				UIFieldMinutes uIFieldMinutes = InstantiateField<UIFieldMinutes>(FieldInputMinutes);
				MinutesAttribute[] array2 = (MinutesAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(MinutesAttribute));
				if (array2.Length != 0)
				{
					uIFieldMinutes.ShowDays = array2[0].ShowDays;
				}
				return uIFieldMinutes;
			}
			return InstantiateField<UIFieldInput>(FieldInput1);
		}
		if (fieldType == typeof(float2))
		{
			return InstantiateField<UIFieldInput>(FieldInput2);
		}
		if (fieldType == typeof(float3))
		{
			return InstantiateField<UIFieldInput>(FieldInput3);
		}
		if (fieldType == typeof(float4))
		{
			return InstantiateField<UIFieldInput>(FieldInput4);
		}
		if (fieldType == typeof(Vector2))
		{
			return InstantiateField<UIFieldInput>(FieldInput2);
		}
		if (fieldType == typeof(Vector3))
		{
			return InstantiateField<UIFieldInput>(FieldInput3);
		}
		if (fieldType == typeof(Vector4))
		{
			return InstantiateField<UIFieldInput>(FieldInput4);
		}
		if (fieldType == typeof(Quaternion))
		{
			return InstantiateField<UIFieldInput>(FieldInput4);
		}
		if (fieldType == typeof(Color))
		{
			return InstantiateField<UIFieldColor>(FieldButton);
		}
		if (fieldType == typeof(bool))
		{
			return InstantiateField<UIFieldToggle>(FieldToggle1);
		}
		if (fieldType == typeof(bool2))
		{
			return InstantiateField<UIFieldToggle>(FieldToggle2);
		}
		if (fieldType == typeof(bool3))
		{
			return InstantiateField<UIFieldToggle>(FieldToggle3);
		}
		if (fieldType == typeof(bool4))
		{
			return InstantiateField<UIFieldToggle>(FieldToggle4);
		}
		if (fieldType == typeof(string))
		{
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(InputKeybindingAttribute)))
			{
				UIFieldKeyBinding uIFieldKeyBinding = InstantiateField<UIFieldKeyBinding>(FieldKeyBinding);
				InputKeybindingAttribute[] array3 = (InputKeybindingAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(InputKeybindingAttribute));
				if (array3.Length != 0)
				{
					InputKeybindingAttribute inputKeybindingAttribute = array3[0];
					string actionName = inputKeybindingAttribute.ActionName;
					uIFieldKeyBinding.ActionName = ((actionName.Length > 0) ? inputKeybindingAttribute.ActionName : fieldInfo.Name);
					uIFieldKeyBinding.IsGamepad = inputKeybindingAttribute.IsGamepadBinding;
					uIFieldKeyBinding.BindingIndex = inputKeybindingAttribute.BindingIndex;
				}
				return uIFieldKeyBinding;
			}
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(TranslatedTextAttribute)))
			{
				UIFieldTranslatedText uIFieldTranslatedText = InstantiateField<UIFieldTranslatedText>(FieldTranslatedText);
				uIFieldTranslatedText.IsGUIDBased = false;
				uIFieldTranslatedText.IsStringKeyBased = true;
				TranslatedTextAttribute[] array4 = (TranslatedTextAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(TranslatedTextAttribute));
				if (array4.Length != 0)
				{
					uIFieldTranslatedText.TranslationKeyPrefix = array4[0].Prefix;
				}
				return uIFieldTranslatedText;
			}
			return InstantiateField<UIFieldInput>(FieldInput1);
		}
		if (fieldType == typeof(quaternion))
		{
			return InstantiateField<UIFieldInput>(FieldInput4);
		}
		if (fieldType == typeof(Action))
		{
			return InstantiateField<UIFieldAction>(FieldButton);
		}
		if (fieldType.IsEnum)
		{
			UIFieldEnum uIFieldEnum = InstantiateField<UIFieldEnum>(FieldButton);
			TranslatedTextAttribute[] array5 = (TranslatedTextAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(TranslatedTextAttribute));
			if (array5.Length != 0)
			{
				uIFieldEnum.TranslationKeyPrefix = array5[0].Prefix;
			}
			uIFieldEnum.EnumType = fieldType;
			uIFieldEnum.IsBitFlag = fieldType.IsDefined(typeof(FlagsAttribute), inherit: true);
			return uIFieldEnum;
		}
		if (fieldType == typeof(ulong))
		{
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(AssetInspectorAttribute)))
			{
				AssetType assetType = AssetType.Texture;
				AssetInspectorAttribute[] array6 = (AssetInspectorAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(AssetInspectorAttribute));
				if (array6.Length != 0)
				{
					assetType = array6[0].AssetType;
				}
				UIFieldAssetReference obj = ((assetType == AssetType.Prefab) ? InstantiateField<UIFieldAssetReference>(FieldPrefabAssetReference) : InstantiateField<UIFieldAssetReference>(FieldAssetReference));
				obj.AssetType = assetType;
				obj.ShouldShowEditButton = array6[0].ShowEditButton;
				return obj;
			}
			if (fieldInfo != null && (Attribute.IsDefined(fieldInfo, typeof(SettingItemReferenceAttribute)) || overrideSettingReferenceAttribute != null))
			{
				SettingItemReferenceAttribute settingItemReferenceAttribute = ((overrideSettingReferenceAttribute != null) ? overrideSettingReferenceAttribute : ((SettingItemReferenceAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(SettingItemReferenceAttribute)))[0]);
				UIFieldULongSettingItemReference uIFieldULongSettingItemReference = InstantiateField<UIFieldULongSettingItemReference>((settingItemReferenceAttribute.SettingType == typeof(Audio) && settingItemReferenceAttribute.SettingArrayFieldName == "AudioContainers") ? FieldAudioContainerSettingReference : FieldGUIDReference);
				uIFieldULongSettingItemReference.SettingType = settingItemReferenceAttribute.SettingType;
				uIFieldULongSettingItemReference.SettingArrayFieldName = settingItemReferenceAttribute.SettingArrayFieldName;
				uIFieldULongSettingItemReference.ShowNoneOption = settingItemReferenceAttribute.ShowNoneOption;
				uIFieldULongSettingItemReference.ShowTranslatedText = globalObjectHasTranslatedLabel;
				return uIFieldULongSettingItemReference;
			}
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(TranslatedTextAttribute)))
			{
				UIFieldTranslatedText uIFieldTranslatedText2 = InstantiateField<UIFieldTranslatedText>(FieldTranslatedText);
				uIFieldTranslatedText2.IsGUIDBased = true;
				uIFieldTranslatedText2.IsStringKeyBased = false;
				TranslatedTextAttribute[] array7 = (TranslatedTextAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(TranslatedTextAttribute));
				if (array7.Length != 0)
				{
					uIFieldTranslatedText2.TranslationKeyPrefix = array7[0].Prefix;
				}
				return uIFieldTranslatedText2;
			}
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(ItemObjectInspectorAttribute)))
			{
				UIFieldItemObjectReference uIFieldItemObjectReference = InstantiateField<UIFieldItemObjectReference>(FieldButton);
				ItemObjectInspectorAttribute[] array8 = (ItemObjectInspectorAttribute[])Attribute.GetCustomAttributes(fieldInfo, typeof(ItemObjectInspectorAttribute));
				if (array8.Length != 0)
				{
					uIFieldItemObjectReference.ChildOnly = array8[0].ChildOnly;
					uIFieldItemObjectReference.SpecificType = array8[0].SpecificType;
				}
				return uIFieldItemObjectReference;
			}
			if (fieldInfo != null && Attribute.IsDefined(fieldInfo, typeof(AudioPlayStopAttribute)))
			{
				return InstantiateField<UIFieldButtonPlayStop>(FieldButtonPlayStop);
			}
			return InstantiateField<UIFieldULong>(FieldInputGUID);
		}
		if (!fieldType.IsPrimitive && !fieldType.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>)))
		{
			if (fieldType == typeof(ParaAnimationCurve))
			{
				return InstantiateField<UIFieldStructAnimationCurve>(FieldAnimationCurve);
			}
			if (fieldType == typeof(BrainLogicLine))
			{
				return InstantiateField<UIFieldStructBrainLogicLine>(FieldLabelBrainLogicLine);
			}
			UIFieldStruct uIFieldStruct = InstantiateField<UIFieldStruct>(FieldLabel);
			uIFieldStruct.OverrideSettingReferenceAttribute = overrideSettingReferenceAttribute;
			return uIFieldStruct;
		}
		return InstantiateField<UIFieldHeader>(FieldLabel);
		UIField InitAttributes(UIField instanciedField)
		{
			Attribute[] customAttributes = Attribute.GetCustomAttributes(fieldInfo);
			foreach (Attribute attribute in customAttributes)
			{
				if (attribute is InspectorColorAttribute)
				{
					if (ColorUtility.TryParseHtmlString((attribute as InspectorColorAttribute).HEXColor, out var color))
					{
						instanciedField.SetInspectorColor(color);
					}
				}
				else if (attribute is RoundAttribute)
				{
					instanciedField.RoundDecimal = (attribute as RoundAttribute).RoundDecimal;
				}
			}
			return instanciedField;
		}
		T InstantiateField<T>(UIFieldGameObject prefab) where T : UIField, new()
		{
			T val = new T();
			UIFieldGameObject uIFieldGameObject = UnityEngine.Object.Instantiate(prefab, parent);
			uIFieldGameObject.UIField = val;
			uIFieldGameObject.gameObject.SetActive(value: true);
			val.UIFieldGameObject = uIFieldGameObject;
			InitAttributes(val);
			return val;
		}
	}

	public static void LogHierarchy(List<ObjectHierarchyItem> objectHierarchy)
	{
		string text = "Hierarchy: \n";
		foreach (ObjectHierarchyItem item in objectHierarchy)
		{
			text += $" - FieldName:{item.FieldName}, FieldType:{item.FieldType}, ArrayIndex:{item.ArrayIndex}, GUID:{item.GUID} \n";
		}
		Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg(text, "LogHierarchy", 816, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\PrefabEditor\\UIInspectorComponentVisual.cs");
	}

	public static void LogManifestItemHierarchy(ManifestItem manifestItem)
	{
		string text = "ManifestItem Hierarchy: \n";
		StringBuilder stringBuilder = new StringBuilder();
		AppendManifestItemHierarchyLogToBuilder(manifestItem, manifestItem.Indendation, stringBuilder);
		Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg(text + "\n" + stringBuilder.ToString(), "LogManifestItemHierarchy", 824, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\PrefabEditor\\UIInspectorComponentVisual.cs");
	}

	public static string ManifestItemHierarchyToString(ManifestItem manifestItem)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendManifestItemHierarchyLogToBuilder(manifestItem, manifestItem.Indendation, stringBuilder);
		return stringBuilder.ToString();
	}

	private static void AppendManifestItemHierarchyLogToBuilder(ManifestItem manifestItem, int indentLevel, StringBuilder logBuilder)
	{
		logBuilder.AppendLine(manifestItem.ToString(indentLevel));
		foreach (ManifestItem child in manifestItem.Children)
		{
			AppendManifestItemHierarchyLogToBuilder(child, indentLevel + 1, logBuilder);
		}
	}
}
