using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIControlPanel : UIWindow
{
	[Header("References")]
	public GameObject PanelInspector;

	public UIInspector UIInspector;

	public UIList ListControlPanelCategories;

	public RectTransform UIListRectTransform;

	public GameObject PanelFooter;

	public GameObject ButtonFilters;

	[Header("Search")]
	public TMP_InputField InputFieldSearch;

	public GameObject PanelSearch;

	[Header("Toggle View Button Icons")]
	public Image ImageViewMode;

	public Sprite IconDefaultView;

	public Sprite IconSplitView;

	private List<object> _currentlyInspectedObjects = new List<object>();

	private string _searchTerms;

	private bool _showSearchPanel;

	private List<ulong> _favoriteSettingItems;

	public bool HasSelectedSettings => _currentlyInspectedObjects.Count > 0;

	public SettingItem CurrentSettingOptionItem { get; private set; }

	private int _lastUpdatedModEditedFrameCount { get; set; }

	public string SearchTerms
	{
		get
		{
			if (_searchTerms == null)
			{
				_searchTerms = PlayerPrefs.GetString("SearchControlPanelCategory", "");
			}
			return _searchTerms;
		}
		set
		{
			_searchTerms = value;
			if (_searchTerms == null || _searchTerms == "")
			{
				PlayerPrefs.DeleteKey("SearchControlPanelCategory");
			}
			else
			{
				PlayerPrefs.SetString("SearchControlPanelCategory", _searchTerms);
			}
		}
	}

	private List<ulong> FavoriteSettingItems
	{
		get
		{
			if (_favoriteSettingItems == null)
			{
				_favoriteSettingItems = new List<ulong>();
				string[] array = PlayerPrefs.GetString("ControlPanelFavorites", "").Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					if (ulong.TryParse(array[i], out var result))
					{
						_favoriteSettingItems.Add(result);
					}
				}
			}
			return _favoriteSettingItems;
		}
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		if (_lastUpdatedModEditedFrameCount < ModManager.Instance.LastChangedModEditedFrameCount)
		{
			_lastUpdatedModEditedFrameCount = ModManager.Instance.LastChangedModEditedFrameCount;
			if (CurrentSettingOptionItem != null)
			{
				SetCurrentSettingItem(CurrentSettingOptionItem);
			}
		}
		bool flag = !HasSelectedSettings;
		if (flag)
		{
			int index = 0;
			if (_favoriteSettingItems != null && _favoriteSettingItems.Count > 0)
			{
				ListControlPanelCategories.GetItemAtIndex<UIControlPanelCategory>(index++).InitAsFavoriteCategory(this);
			}
			ControlPanelCategoryItem[] categories = Settings.Get<ControlPanel>().Categories;
			foreach (ControlPanelCategoryItem controlPanelCategoryItem in categories)
			{
				ListControlPanelCategories.GetItemAtIndex<UIControlPanelCategory>(index++).Init(this, controlPanelCategoryItem);
			}
			ListControlPanelCategories.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			LayoutRebuilder.ForceRebuildLayoutImmediate(UIListRectTransform);
		}
		ListControlPanelCategories.gameObject.SetActive(flag);
		PanelFooter.SetActive(HasSelectedSettings);
		ImageViewMode.sprite = (UIInspector.IsUsingSplitView ? IconSplitView : IconDefaultView);
		PanelInspector.SetActive(HasSelectedSettings && !UIInspector.IsUsingSplitView);
		UIInspector.UIInspectorSplitViewPanels.gameObject.SetActive(HasSelectedSettings && UIInspector.IsUsingSplitView);
		ControlPanel controlPanel = Settings.Get<ControlPanel>();
		UIInspector.ForceOnlyOneUnfoldedItemAtATime = controlPanel.ForceOnlyOneUnfoldedItemAtATime;
		UIInspector.UnfoldArrayInTheSamePanelInSplitView = controlPanel.UnfoldArrayInTheSamePanelInSplitView;
		UIInspector.HighestSplitViewPanelIndexUsed = 0;
		foreach (object currentlyInspectedObject in _currentlyInspectedObjects)
		{
			UIInspector.CreateOrUpdateComponentVisualFromObject(currentlyInspectedObject);
		}
		PanelSearch.SetActive(_showSearchPanel);
		if (UIInspector.IsUsingSplitView)
		{
			UIInspector.UIInspectorSplitViewPanels.UpdateVisiblePanels(UIInspector.HighestSplitViewPanelIndexUsed, (_currentlyInspectedObjects.Count > 0) ? _currentlyInspectedObjects[0] : null, UIInspector.SplitViewPanelNames);
		}
	}

	public void SetCurrentSettingItem(SettingItem settingOptionItem)
	{
		CurrentSettingOptionItem = settingOptionItem;
		UIInspector.ResetInspector();
		_currentlyInspectedObjects.Clear();
		SettingClass[] classesToInclude = settingOptionItem.ClassesToInclude;
		for (int i = 0; i < classesToInclude.Length; i++)
		{
			string text = classesToInclude[i].ClassName;
			if (!text.CustomStartsWith("Setting."))
			{
				text = "Setting." + text;
			}
			_currentlyInspectedObjects.Add(Settings.GetByClassName(text));
		}
		InspectorFilterTypes[] currentFilters = GetCurrentFilters();
		ButtonFilters.SetActive(currentFilters != null && currentFilters.Length != 0);
	}

	public void ToggleSplitView()
	{
		UIInspector.IsUsingSplitView = !UIInspector.IsUsingSplitView;
		if (CurrentSettingOptionItem != null)
		{
			SetCurrentSettingItem(CurrentSettingOptionItem);
		}
	}

	public void OpenFilterWindow()
	{
		InspectorFilterTypes[] currentFilters = GetCurrentFilters();
		if (currentFilters != null && currentFilters.Length != 0)
		{
			UI.Get<UIInspectorFilters>(base.PlayerOwnerIndex).Show(UIInspector, currentFilters);
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		_showSearchPanel = SearchTerms != "";
		InputFieldSearch.SetTextWithoutNotify(SearchTerms);
	}

	public void ShowSearchPanel()
	{
		_showSearchPanel = true;
		SearchTerms = null;
		InputFieldSearch.SetTextWithoutNotify("");
		InputFieldSearch.gameObject.SetActive(value: true);
		StartCoroutine(FocusCursorInInputField());
	}

	private IEnumerator FocusCursorInInputField()
	{
		yield return null;
		InputFieldSearch.ActivateInputField();
		InputFieldSearch.Select();
	}

	public void OnSearchTermsChanged()
	{
		SearchTerms = InputFieldSearch.text.ToLower();
	}

	public void ClearSearchTerms()
	{
		SearchTerms = null;
		_showSearchPanel = false;
	}

	public bool IsSettingItemFavorite(ulong guid)
	{
		return FavoriteSettingItems.Contains(guid);
	}

	public void ToggleSettingItemAsFavorite(ulong guid)
	{
		if (FavoriteSettingItems.Contains(guid))
		{
			FavoriteSettingItems.Remove(guid);
		}
		else
		{
			FavoriteSettingItems.Add(guid);
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < _favoriteSettingItems.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append("|");
			}
			stringBuilder.Append(_favoriteSettingItems[i].ToString());
		}
		PlayerPrefs.SetString("ControlPanelFavorites", stringBuilder.ToString());
	}

	private InspectorFilterTypes[] GetCurrentFilters()
	{
		if (_currentlyInspectedObjects == null || _currentlyInspectedObjects.Count == 0)
		{
			return null;
		}
		return ((ClassFiltersAttribute)Attribute.GetCustomAttribute(_currentlyInspectedObjects[0].GetType(), typeof(ClassFiltersAttribute)))?.FilterTypes;
	}

	public override void Back()
	{
		if (HasSelectedSettings)
		{
			_currentlyInspectedObjects.Clear();
		}
		else
		{
			UI.Get<UIModEditor>(base.PlayerOwnerIndex).Hide();
		}
		_lastUpdatedModEditedFrameCount = ModManager.Instance.LastChangedModEditedFrameCount;
	}
}
