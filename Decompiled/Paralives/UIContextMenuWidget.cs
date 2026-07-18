using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIContextMenuWidget : UIWindow
{
	public delegate void UserSelectedItems(UIContextMenuItemData[] selectedItems);

	[Header("References")]
	public UIList ItemList;

	public RectTransformPlacement Placement;

	public TMP_InputField InputFieldSearch;

	public ScrollRect ScrollRect;

	public GameObject Footer;

	public TextMeshProUGUI LabelFooter;

	private Dictionary<string, (string, float)> _currentSearchTermsAndYPositionInScrollList = new Dictionary<string, (string, float)>();

	private string _currentSearchTerm = "";

	private int _listUpdateItemCreationCurrentIndex;

	public UIContextMenuItemData[] Items { get; private set; }

	public bool ShowSearchBox { get; private set; }

	public bool ItemSelectionMode { get; private set; }

	public bool ShouldTriggerSelectionCallback { get; set; }

	public string CurrentKey { get; private set; }

	public bool HasCurrentKey => CurrentKey != string.Empty;

	public string CurrentSearchTerms
	{
		get
		{
			if (!ShowSearchBox || !(CurrentKey != string.Empty) || !_currentSearchTermsAndYPositionInScrollList.ContainsKey(CurrentKey))
			{
				return string.Empty;
			}
			return _currentSearchTermsAndYPositionInScrollList[CurrentKey].Item1;
		}
	}

	public float CurrentYPositionInScrollList
	{
		get
		{
			if (!HasCurrentKey || !_currentSearchTermsAndYPositionInScrollList.ContainsKey(CurrentKey))
			{
				return 1f;
			}
			return _currentSearchTermsAndYPositionInScrollList[CurrentKey].Item2;
		}
	}

	public event UserSelectedItems ActionUserSelectedItems;

	public void Show(RectTransform rect, params UIContextMenuItemData[] items)
	{
		Show(rect, showSearchBox: false, string.Empty, items);
	}

	public void Show(RectTransform rect, bool showSearchBox, string currentKey, params UIContextMenuItemData[] items)
	{
		Show(rect, itemSelectionMode: false, multiSelect: false, showSearchBox, currentKey, placeVerticaly: false, switchDefaultDirection: false, items);
	}

	public void ShowInSelectionMode(RectTransform rect, bool multiSelect, bool showSearchBox, string currentKey, params UIContextMenuItemData[] items)
	{
		Show(rect, itemSelectionMode: true, multiSelect, showSearchBox, currentKey, placeVerticaly: false, switchDefaultDirection: false, items);
	}

	public void Show(RectTransform rect, bool itemSelectionMode, bool multiSelect, bool showSearchBox, string currentKey, bool placeVerticaly, bool switchDefaultDirection, params UIContextMenuItemData[] items)
	{
		base.Show();
		Items = items;
		ShowSearchBox = showSearchBox;
		Placement.Place(rect, 0f, 0f, 15f, placeVerticaly, switchDefaultDirection);
		ItemSelectionMode = itemSelectionMode;
		ItemList.InSelectionMode = ItemSelectionMode;
		ItemList.CanMultiSelect = multiSelect;
		CurrentKey = currentKey;
		InputFieldSearch.SetTextWithoutNotify(CurrentSearchTerms);
		InputFieldSearch.gameObject.SetActive(ShowSearchBox);
		RefreshList();
		RefreshFooter();
		if (ShowSearchBox)
		{
			InputFieldSearch.Select();
			InputFieldSearch.ActivateInputField();
		}
		if (HasCurrentKey)
		{
			ScrollRect.normalizedPosition = new Vector2(ScrollRect.normalizedPosition.x, CurrentYPositionInScrollList);
		}
	}

	private void RefreshList()
	{
		_listUpdateItemCreationCurrentIndex = 0;
		ItemList.DeactivateAndPoolAllItems();
	}

	private void Update()
	{
		if (ShouldTriggerSelectionCallback)
		{
			TriggerSelectionCallback();
		}
		if (!base.IsVisible)
		{
			return;
		}
		string currentSearchTerms = CurrentSearchTerms;
		int num = 0;
		for (int i = _listUpdateItemCreationCurrentIndex; i < Items.Length; i++)
		{
			if (num >= 50)
			{
				break;
			}
			UIContextMenuItemData uIContextMenuItemData = Items[_listUpdateItemCreationCurrentIndex];
			_listUpdateItemCreationCurrentIndex++;
			if (uIContextMenuItemData.ItemName == null || uIContextMenuItemData.ItemName == string.Empty)
			{
				Debug.LogError("ERROR: ITEM WITH EMPTY NAME " + AssetManager.Instance.GetAsset(uIContextMenuItemData.ItemGUID)?.FilePath);
			}
			else if (!ShowSearchBox || currentSearchTerms.Length <= 1 || uIContextMenuItemData.ItemName.ToLower().Contains(currentSearchTerms) || uIContextMenuItemData.AlwaysVisibleNoMatterTheSearchFilter)
			{
				ItemList.CreateItem<UIContextMenuWidgetItem>().Init(this, uIContextMenuItemData);
				num++;
			}
		}
	}

	private void RefreshFooter()
	{
		int num = 0;
		string text = null;
		foreach (UIContextMenuWidgetItem currentItem in ItemList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				num++;
				if (currentItem.Data.ItemDescriptionToDisplayInFooterAndTooltip != null)
				{
					text = currentItem.Data.ItemDescriptionToDisplayInFooterAndTooltip;
				}
			}
		}
		bool flag = num > 1 || (num == 1 && text != null);
		Footer.SetActive(flag);
		if (flag)
		{
			if (num == 1)
			{
				LabelFooter.text = text;
			}
			else
			{
				LabelFooter.text = $"{num} selected elements";
			}
		}
	}

	public void OnSearchTextChanged()
	{
		if (ShowSearchBox && _currentSearchTerm != InputFieldSearch.text.Trim().ToLower())
		{
			_currentSearchTerm = InputFieldSearch.text.Trim().ToLower();
			_currentSearchTermsAndYPositionInScrollList[CurrentKey] = (InputFieldSearch.text.Trim().ToLower(), ScrollRect.normalizedPosition.y);
			RefreshList();
		}
	}

	public void OnClearSearchTerms()
	{
		if (ShowSearchBox && _currentSearchTerm != "")
		{
			_currentSearchTerm = "";
			InputFieldSearch.SetTextWithoutNotify(string.Empty);
			_currentSearchTermsAndYPositionInScrollList[CurrentKey] = (InputFieldSearch.text.Trim().ToLower(), ScrollRect.normalizedPosition.y);
			RefreshList();
		}
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnHidden()
	{
		if (CurrentKey != null)
		{
			_currentSearchTermsAndYPositionInScrollList[CurrentKey] = (InputFieldSearch.text.Trim().ToLower(), ScrollRect.normalizedPosition.y);
		}
		this.ActionUserSelectedItems = null;
		ItemList.DeactivateAndPoolAllItems();
	}

	private void TriggerSelectionCallback()
	{
		RefreshFooter();
		ShouldTriggerSelectionCallback = false;
		if (this.ActionUserSelectedItems == null)
		{
			return;
		}
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (UIContextMenuWidgetItem currentItem in ItemList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				list.Add(currentItem.Data);
			}
		}
		this.ActionUserSelectedItems(list.ToArray());
	}
}
