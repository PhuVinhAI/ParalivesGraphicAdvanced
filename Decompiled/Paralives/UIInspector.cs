using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIInspector : MonoBehaviour
{
	public delegate void OnAddButtonClicked();

	public delegate void OnSkinButtonClicked();

	[Header("References")]
	public UIInspectorEntityItemName EntityItemName;

	public UIInspectorComponentVisual ComponentVisualPrefab;

	public RectTransform VerticalLayoutRectTransform;

	public RectTransform ButtonAddRect;

	public RectTransform ButtonSkinRect;

	public UIInspectorSplitViewPanels UIInspectorSplitViewPanels;

	public ScrollRect ScrollRect;

	[Header("Settings")]
	public bool CanRemoveComponents;

	public bool ShowEntityItemName;

	public bool ShowObjectTypeHeader = true;

	private int _playerIndex = -2;

	private bool _cachedIsUsingSplitViewValue;

	private bool _hasCachedIsUsingSplitViewValue;

	public Dictionary<Type, UIInspectorComponentVisual> _componentVisuals = new Dictionary<Type, UIInspectorComponentVisual>();

	public List<string> UnfoldSearchStack = new List<string>();

	public bool FromSettingSearch;

	public bool SetRightPositionForSearch;

	public GameObject SelectedObject { get; set; }

	public GameObject LastSelectedObject { get; set; }

	public static string IsUsingSplitViewPlayerPrefsKey => "IsUsingSplitView";

	public bool ForceOnlyOneUnfoldedItemAtATime { get; set; }

	public bool UnfoldArrayInTheSamePanelInSplitView { get; set; } = true;

	public int HighestSplitViewPanelIndexUsed { get; set; }

	public Dictionary<int, string> SplitViewPanelNames { get; set; } = new Dictionary<int, string>();

	public Action ActionUserChangedAField { get; set; }

	public Option<ulong> OverrideModInWhichToEditSettings { get; set; } = Option<ulong>.None;

	public int PlayerOwnerIndex
	{
		get
		{
			if (_playerIndex == -2 && GetComponentInParent<UIWindow>() != null)
			{
				_playerIndex = GetComponentInParent<UIWindow>().PlayerOwnerIndex;
			}
			return _playerIndex;
		}
	}

	public bool IsUsingSplitView
	{
		get
		{
			if (!_hasCachedIsUsingSplitViewValue)
			{
				_hasCachedIsUsingSplitViewValue = true;
				_cachedIsUsingSplitViewValue = UIInspectorSplitViewPanels != null && PlayerPrefs.GetInt(IsUsingSplitViewPlayerPrefsKey, 0) == 1;
			}
			return _cachedIsUsingSplitViewValue;
		}
		set
		{
			if (value != _cachedIsUsingSplitViewValue)
			{
				_cachedIsUsingSplitViewValue = value;
				PlayerPrefs.SetInt(IsUsingSplitViewPlayerPrefsKey, value ? 1 : 0);
			}
		}
	}

	public event OnAddButtonClicked OnAddButtonClickedEvent;

	public event OnSkinButtonClicked OnSkinButtonClickedEvent;

	private void Start()
	{
		EntityItemName.gameObject.SetActive(ShowEntityItemName);
		ComponentVisualPrefab.gameObject.SetActive(value: false);
	}

	public void ResetInspector()
	{
		if (ScrollRect.gameObject.activeInHierarchy)
		{
			ScrollRect.verticalNormalizedPosition = 1f;
		}
		foreach (KeyValuePair<Type, UIInspectorComponentVisual> componentVisual in _componentVisuals)
		{
			componentVisual.Value.DestroyComponentVisual();
			UnityEngine.Object.Destroy(componentVisual.Value.gameObject);
		}
		_componentVisuals.Clear();
		UnfoldSearchStack.Clear();
		FromSettingSearch = false;
		SetRightPositionForSearch = false;
	}

	public void SetLayoutDirty()
	{
		foreach (KeyValuePair<Type, UIInspectorComponentVisual> componentVisual in _componentVisuals)
		{
			componentVisual.Value.IsLayoutDirty = true;
		}
	}

	public void DeleteComponentVisualFromObject(Type type)
	{
		if (_componentVisuals.ContainsKey(type))
		{
			UnityEngine.Object.Destroy(_componentVisuals[type].gameObject);
			_componentVisuals.Remove(type);
		}
	}

	public UIInspectorComponentVisual CreateOrUpdateComponentVisualFromObject(object obj)
	{
		Type type = obj.GetType();
		UIInspectorComponentVisual uIInspectorComponentVisual = null;
		if (_componentVisuals.ContainsKey(type))
		{
			uIInspectorComponentVisual = _componentVisuals[type];
		}
		else
		{
			uIInspectorComponentVisual = UnityEngine.Object.Instantiate(ComponentVisualPrefab, ComponentVisualPrefab.transform.parent);
			if (UnfoldSearchStack.Count > 0)
			{
				uIInspectorComponentVisual.UnfoldSearchStack = UnfoldSearchStack;
			}
			uIInspectorComponentVisual.InitForClassObject(obj, type);
			uIInspectorComponentVisual.gameObject.SetActive(value: true);
			_componentVisuals.Add(type, uIInspectorComponentVisual);
		}
		uIInspectorComponentVisual.RefreshFieldValues(obj);
		return uIInspectorComponentVisual;
	}

	public void ClearAllComponentVisual()
	{
		foreach (KeyValuePair<Type, UIInspectorComponentVisual> componentVisual in _componentVisuals)
		{
			UnityEngine.Object.Destroy(componentVisual.Value.gameObject);
		}
		_componentVisuals.Clear();
	}

	public void ClearAddButton()
	{
		this.OnAddButtonClickedEvent = null;
	}

	public bool IsAddButtonEmpty()
	{
		return this.OnAddButtonClickedEvent == null;
	}

	public void AddButtonClick()
	{
		this.OnAddButtonClickedEvent?.Invoke();
	}

	public bool IsSkinButtonEmpty()
	{
		return this.OnSkinButtonClickedEvent == null;
	}

	public void SkinButtonClick()
	{
		this.OnSkinButtonClickedEvent?.Invoke();
	}

	public Component AddComponent(Type componentType)
	{
		return SelectedObject.AddComponent(componentType);
	}

	private (string, int) GetSearchStackVariableAndIndex(List<string> unfoldSearchStack)
	{
		string text = unfoldSearchStack[0];
		string item = text;
		int item2 = -1;
		if (text.Contains(":"))
		{
			string[] array = text.Split(':');
			item = array[0];
			item2 = ((!array[1].Contains("|")) ? int.Parse(array[1]) : int.Parse(array[1].Split('|')[0]));
		}
		return (item, item2);
	}

	private void PassSearchStackDown(UIField fieldItem, List<string> unfoldSearchStack)
	{
		RectTransform rectTransform = null;
		if (fieldItem is UIFieldArray)
		{
			if (!SetRightPositionForSearch)
			{
				(fieldItem as UIFieldArray).OnSetUnfoldPressed(isUnfold: true);
			}
			(fieldItem as UIFieldArray).UnfoldSearchStack = unfoldSearchStack;
		}
		else if (fieldItem is UIFieldStruct)
		{
			if (!SetRightPositionForSearch)
			{
				(fieldItem as UIFieldStruct).OnSetUnfoldPressed(isUnfold: true);
			}
			(fieldItem as UIFieldStruct).UnfoldSearchStack = unfoldSearchStack;
		}
		else if (fieldItem is UIFieldULongSettingItemReference)
		{
			rectTransform = fieldItem.UIFieldGameObject.RectTransform;
			(fieldItem as UIFieldULongSettingItemReference).UIFieldGameObject.ImageHighlighted.SetActive(value: true);
		}
		else if (fieldItem is UIFieldULong)
		{
			rectTransform = fieldItem.UIFieldGameObject.RectTransform;
			(fieldItem as UIFieldULong).UIFieldGameObject.ImageHighlighted.SetActive(value: true);
		}
		else if (fieldItem is UIFieldInput)
		{
			rectTransform = fieldItem.UIFieldGameObject.RectTransform;
			(fieldItem as UIFieldInput).UIFieldGameObject.ImageHighlighted.SetActive(value: true);
		}
		if (rectTransform != null && !SetRightPositionForSearch)
		{
			SetRightPositionForSearch = true;
			StartCoroutine(SetPosition(rectTransform));
		}
	}

	private IEnumerator SetPosition(RectTransform finalItem)
	{
		yield return new WaitForSecondsRealtime(0.5f);
		Canvas.ForceUpdateCanvases();
		VerticalLayoutRectTransform.anchoredPosition = (Vector2)ScrollRect.transform.InverseTransformPoint(VerticalLayoutRectTransform.position) - (Vector2)ScrollRect.transform.InverseTransformPoint(finalItem.position) - new Vector2(0f, (float)Screen.height * 0.5f);
		UnfoldSearchStack.Clear();
		yield return new WaitForSecondsRealtime(0.1f);
		UI.Get<UIFloatingText>().HideAllItems();
	}

	public void ProcessUnfoldSearchStack(List<string> unfoldSearchStack, UIField newItem, string fieldName)
	{
		if (unfoldSearchStack.Count == 0)
		{
			return;
		}
		var (text, num) = GetSearchStackVariableAndIndex(unfoldSearchStack);
		if (!(fieldName != text))
		{
			if (num == -1)
			{
				unfoldSearchStack = unfoldSearchStack.GetRange(1, unfoldSearchStack.Count - 1);
			}
			PassSearchStackDown(newItem, unfoldSearchStack);
		}
	}

	public void ProcessUnfoldSearchStackArray(List<string> unfoldSearchStack, List<UIField> arrayItems)
	{
		if (unfoldSearchStack.Count != 0)
		{
			int item = GetSearchStackVariableAndIndex(unfoldSearchStack).Item2;
			if (item != -1 && item < arrayItems.Count)
			{
				UIField fieldItem = arrayItems[item];
				PassSearchStackDown(fieldItem, unfoldSearchStack.GetRange(1, unfoldSearchStack.Count - 1));
			}
		}
	}
}
