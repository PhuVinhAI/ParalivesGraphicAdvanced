using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements;

public class ListView : BindableElement, ISerializationCallbackReceiver
{
	public new class UxmlFactory : UxmlFactory<ListView, UxmlTraits>
	{
	}

	public new class UxmlTraits : BindableElement.UxmlTraits
	{
		private readonly UxmlIntAttributeDescription m_ItemHeight = new UxmlIntAttributeDescription
		{
			name = "item-height",
			obsoleteNames = new string[1] { "itemHeight" },
			defaultValue = s_DefaultItemHeight
		};

		private readonly UxmlBoolAttributeDescription m_ShowBorder = new UxmlBoolAttributeDescription
		{
			name = "show-border",
			defaultValue = false
		};

		private readonly UxmlEnumAttributeDescription<SelectionType> m_SelectionType = new UxmlEnumAttributeDescription<SelectionType>
		{
			name = "selection-type",
			defaultValue = SelectionType.Single
		};

		private readonly UxmlEnumAttributeDescription<AlternatingRowBackground> m_ShowAlternatingRowBackgrounds = new UxmlEnumAttributeDescription<AlternatingRowBackground>
		{
			name = "show-alternating-row-backgrounds",
			defaultValue = AlternatingRowBackground.None
		};

		private readonly UxmlBoolAttributeDescription m_Reorderable = new UxmlBoolAttributeDescription
		{
			name = "reorderable",
			defaultValue = false
		};

		private readonly UxmlBoolAttributeDescription m_ShowBoundCollectionSize = new UxmlBoolAttributeDescription
		{
			name = "show-bound-collection-size",
			defaultValue = true
		};

		private readonly UxmlBoolAttributeDescription m_HorizontalScrollingEnabled = new UxmlBoolAttributeDescription
		{
			name = "horizontal-scrolling",
			defaultValue = false
		};

		public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				yield break;
			}
		}

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
		{
			base.Init(ve, bag, cc);
			int value = 0;
			ListView listView = (ListView)ve;
			listView.reorderable = m_Reorderable.GetValueFromBag(bag, cc);
			if (m_ItemHeight.TryGetValueFromBag(bag, cc, ref value))
			{
				listView.itemHeight = value;
			}
			listView.showBorder = m_ShowBorder.GetValueFromBag(bag, cc);
			listView.selectionType = m_SelectionType.GetValueFromBag(bag, cc);
			listView.showAlternatingRowBackgrounds = m_ShowAlternatingRowBackgrounds.GetValueFromBag(bag, cc);
			listView.showBoundCollectionSize = m_ShowBoundCollectionSize.GetValueFromBag(bag, cc);
			listView.horizontalScrollingEnabled = m_HorizontalScrollingEnabled.GetValueFromBag(bag, cc);
		}
	}

	internal class RecycledItem
	{
		public const int kUndefinedIndex = -1;

		public int index;

		public int id;

		public VisualElement element { get; private set; }

		public RecycledItem(VisualElement element)
		{
			this.element = element;
			index = (id = -1);
			element.AddToClassList(itemUssClassName);
		}

		public void DetachElement()
		{
			element.RemoveFromClassList(itemUssClassName);
			element = null;
		}

		public void SetSelected(bool selected)
		{
			if (element != null)
			{
				if (selected)
				{
					element.AddToClassList(itemSelectedVariantUssClassName);
					element.pseudoStates |= PseudoStates.Checked;
				}
				else
				{
					element.RemoveFromClassList(itemSelectedVariantUssClassName);
					element.pseudoStates &= ~PseudoStates.Checked;
				}
			}
		}
	}

	private IList m_ItemsSource;

	private Func<VisualElement> m_MakeItem;

	private Action<VisualElement, int> m_BindItem;

	private Func<int, int> m_GetItemId;

	internal int m_ItemHeight = s_DefaultItemHeight;

	internal bool m_ItemHeightIsInline;

	[SerializeField]
	private float m_ScrollOffset;

	[SerializeField]
	private readonly List<int> m_SelectedIds = new List<int>();

	private readonly List<int> m_SelectedIndices = new List<int>();

	private readonly List<object> m_SelectedItems = new List<object>();

	private int m_LastFocusedElementIndex = -1;

	private List<int> m_LastFocusedElementTreeChildIndexes = new List<int>();

	private int m_RangeSelectionOrigin = -1;

	private ListViewDragger m_Dragger;

	private SelectionType m_SelectionType;

	[SerializeField]
	private AlternatingRowBackground m_ShowAlternatingRowBackgrounds = AlternatingRowBackground.None;

	private bool m_HorizontalScrollingEnabled;

	internal static readonly int s_DefaultItemHeight = 30;

	internal static CustomStyleProperty<int> s_ItemHeightProperty = new CustomStyleProperty<int>("--unity-item-height");

	private int m_FirstVisibleIndex;

	private float m_LastHeight;

	private List<RecycledItem> m_Pool = new List<RecycledItem>();

	internal readonly ScrollView m_ScrollView;

	private readonly VisualElement m_EmptyRows;

	private int m_LastItemIndex;

	private List<RecycledItem> m_ScrollInsertionList = new List<RecycledItem>();

	private const int k_ExtraVisibleItems = 2;

	private int m_VisibleItemCount;

	public static readonly string ussClassName = "unity-list-view";

	public static readonly string borderUssClassName = ussClassName + "--with-border";

	public static readonly string itemUssClassName = ussClassName + "__item";

	public static readonly string dragHoverBarUssClassName = ussClassName + "__drag-hover-bar";

	public static readonly string itemDragHoverUssClassName = itemUssClassName + "--drag-hover";

	public static readonly string itemSelectedVariantUssClassName = itemUssClassName + "--selected";

	public static readonly string itemAlternativeBackgroundUssClassName = itemUssClassName + "--alternative-background";

	internal static readonly string s_BackgroundFillUssClassName = ussClassName + "__background";

	private long m_TouchDownTime = 0L;

	private Vector3 m_TouchDownPosition;

	public IList itemsSource
	{
		get
		{
			return m_ItemsSource;
		}
		set
		{
			m_ItemsSource = value;
			Refresh();
		}
	}

	public Func<VisualElement> makeItem
	{
		get
		{
			return m_MakeItem;
		}
		set
		{
			if (m_MakeItem != value)
			{
				m_MakeItem = value;
				Refresh();
			}
		}
	}

	public Action<VisualElement, int> unbindItem { get; set; }

	public Action<VisualElement, int> bindItem
	{
		get
		{
			return m_BindItem;
		}
		set
		{
			m_BindItem = value;
			Refresh();
		}
	}

	internal Func<int, int> getItemId
	{
		get
		{
			return m_GetItemId;
		}
		set
		{
			m_GetItemId = value;
			Refresh();
		}
	}

	public float resolvedItemHeight
	{
		get
		{
			float num = base.scaledPixelsPerPoint;
			return Mathf.Round((float)itemHeight * num) / num;
		}
	}

	internal List<RecycledItem> Pool => m_Pool;

	public int itemHeight
	{
		get
		{
			return m_ItemHeight;
		}
		set
		{
			m_ItemHeightIsInline = true;
			if (m_ItemHeight != value)
			{
				m_ItemHeight = value;
				Refresh();
			}
		}
	}

	public bool showBorder
	{
		get
		{
			return ClassListContains(borderUssClassName);
		}
		set
		{
			EnableInClassList(borderUssClassName, value);
		}
	}

	public bool reorderable
	{
		get
		{
			return (m_Dragger?.dragAndDropController)?.enableReordering ?? false;
		}
		set
		{
			if (m_Dragger?.dragAndDropController == null)
			{
				if (value)
				{
					SetDragAndDropController(new ListViewReorderableDragAndDropController(this));
				}
				return;
			}
			IListViewDragAndDropController dragAndDropController = m_Dragger.dragAndDropController;
			if (dragAndDropController != null)
			{
				dragAndDropController.enableReordering = value;
			}
		}
	}

	internal List<int> currentSelectionIds => m_SelectedIds;

	public int selectedIndex
	{
		get
		{
			return (m_SelectedIndices.Count == 0) ? (-1) : m_SelectedIndices.First();
		}
		set
		{
			SetSelection(value);
		}
	}

	public IEnumerable<int> selectedIndices => m_SelectedIndices;

	public object selectedItem => (m_SelectedItems.Count == 0) ? null : m_SelectedItems.First();

	public IEnumerable<object> selectedItems => m_SelectedItems;

	public override VisualElement contentContainer => null;

	public SelectionType selectionType
	{
		get
		{
			return m_SelectionType;
		}
		set
		{
			m_SelectionType = value;
			if (m_SelectionType == SelectionType.None)
			{
				ClearSelection();
			}
		}
	}

	public AlternatingRowBackground showAlternatingRowBackgrounds
	{
		get
		{
			return m_ShowAlternatingRowBackgrounds;
		}
		set
		{
			if (m_ShowAlternatingRowBackgrounds != value)
			{
				m_ShowAlternatingRowBackgrounds = value;
				Refresh();
			}
		}
	}

	public bool showBoundCollectionSize { get; set; } = true;

	public bool horizontalScrollingEnabled
	{
		get
		{
			return m_HorizontalScrollingEnabled;
		}
		set
		{
			if (m_HorizontalScrollingEnabled != value)
			{
				m_HorizontalScrollingEnabled = value;
				m_ScrollView.SetScrollViewMode(value ? ScrollViewMode.VerticalAndHorizontal : ScrollViewMode.Vertical);
			}
		}
	}

	[Obsolete("onItemChosen is obsolete, use onItemsChosen instead")]
	public event Action<object> onItemChosen;

	public event Action<IEnumerable<object>> onItemsChosen;

	[Obsolete("onSelectionChanged is obsolete, use onSelectionChange instead")]
	public event Action<List<object>> onSelectionChanged;

	public event Action<IEnumerable<object>> onSelectionChange;

	public ListView()
	{
		AddToClassList(ussClassName);
		selectionType = SelectionType.Single;
		m_ScrollOffset = 0f;
		m_ScrollView = new ScrollView();
		m_ScrollView.viewDataKey = "list-view__scroll-view";
		m_ScrollView.StretchToParentSize();
		m_ScrollView.verticalScroller.valueChanged += OnScroll;
		RegisterCallback<GeometryChangedEvent>(OnSizeChanged);
		RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
		m_ScrollView.contentContainer.RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		m_ScrollView.contentContainer.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
		base.hierarchy.Add(m_ScrollView);
		m_ScrollView.contentContainer.focusable = true;
		m_ScrollView.contentContainer.usageHints &= ~UsageHints.GroupTransform;
		m_EmptyRows = new VisualElement();
		m_EmptyRows.AddToClassList(s_BackgroundFillUssClassName);
		base.focusable = true;
		base.isCompositeRoot = true;
		base.delegatesFocus = true;
	}

	public ListView(IList itemsSource, int itemHeight, Func<VisualElement> makeItem, Action<VisualElement, int> bindItem)
		: this()
	{
		m_ItemsSource = itemsSource;
		m_ItemHeight = itemHeight;
		m_ItemHeightIsInline = true;
		m_MakeItem = makeItem;
		m_BindItem = bindItem;
	}

	private void OnAttachToPanel(AttachToPanelEvent evt)
	{
		if (evt.destinationPanel != null)
		{
			m_ScrollView.contentContainer.RegisterCallback<PointerMoveEvent>(OnPointerMove);
			m_ScrollView.contentContainer.RegisterCallback<PointerDownEvent>(OnPointerDown);
			m_ScrollView.contentContainer.RegisterCallback<PointerUpEvent>(OnPointerUp);
			m_ScrollView.contentContainer.RegisterCallback<KeyDownEvent>(OnKeyDown);
		}
	}

	private void OnDetachFromPanel(DetachFromPanelEvent evt)
	{
		if (evt.originPanel != null)
		{
			m_ScrollView.contentContainer.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
			m_ScrollView.contentContainer.UnregisterCallback<PointerDownEvent>(OnPointerDown);
			m_ScrollView.contentContainer.UnregisterCallback<PointerUpEvent>(OnPointerUp);
			m_ScrollView.contentContainer.UnregisterCallback<KeyDownEvent>(OnKeyDown);
		}
	}

	private bool ProcessNavigationEvent(EventBase evt, out bool shouldScroll)
	{
		shouldScroll = false;
		if (evt == null || !HasValidDataAndBindings())
		{
			return false;
		}
		if (IsSelectAllEvent(evt))
		{
			SelectAll();
			return true;
		}
		if (base.eventInterpreter.IsCancellationEvent(evt))
		{
			ClearSelection();
			return true;
		}
		if (base.eventInterpreter.IsActivationEvent(evt))
		{
			if (selectedIndex >= 0 && selectedIndex < m_ItemsSource.Count)
			{
				this.onItemChosen?.Invoke(m_ItemsSource[selectedIndex]);
			}
			this.onItemsChosen?.Invoke(m_SelectedItems);
			shouldScroll = true;
			return true;
		}
		if (base.eventInterpreter.IsNavigationEvent(evt, out var direction))
		{
			shouldScroll = true;
			switch (direction)
			{
			case NavigationDirection.Up:
				if (selectedIndex > 0)
				{
					selectedIndex--;
					return true;
				}
				break;
			case NavigationDirection.Down:
				if (selectedIndex + 1 < itemsSource.Count)
				{
					selectedIndex++;
					return true;
				}
				break;
			case NavigationDirection.Home:
				selectedIndex = 0;
				return true;
			case NavigationDirection.End:
				selectedIndex = itemsSource.Count - 1;
				return true;
			case NavigationDirection.PageDown:
				selectedIndex = Math.Min(itemsSource.Count - 1, selectedIndex + (int)(m_LastHeight / resolvedItemHeight));
				return true;
			case NavigationDirection.PageUp:
				selectedIndex = Math.Max(0, selectedIndex - (int)(m_LastHeight / resolvedItemHeight));
				return true;
			}
		}
		return false;
	}

	private static bool IsSelectAllEvent(EventBase evt)
	{
		if (evt.eventTypeId == EventBase<KeyDownEvent>.TypeId())
		{
			KeyDownEvent keyDownEvent = (KeyDownEvent)evt;
			if (keyDownEvent.keyCode == KeyCode.A && keyDownEvent.actionKey)
			{
				return true;
			}
		}
		return false;
	}

	private void ProcessAnyEvent(EventBase evt)
	{
		if (ProcessNavigationEvent(evt, out var shouldScroll))
		{
			evt.StopPropagation();
			evt.PreventDefault();
			if (shouldScroll)
			{
				ScrollToItem(selectedIndex);
			}
		}
	}

	public void OnKeyDown(KeyDownEvent evt)
	{
		ProcessAnyEvent(evt);
	}

	protected override void ExecuteDefaultActionAtTarget(EventBase evt)
	{
		ProcessAnyEvent(evt);
		if (!evt.isPropagationStopped)
		{
			base.ExecuteDefaultActionAtTarget(evt);
		}
	}

	public void ScrollToItem(int index)
	{
		if (!HasValidDataAndBindings())
		{
			throw new InvalidOperationException("Can't scroll without valid source, bind method, or factory method.");
		}
		if (m_VisibleItemCount == 0 || index < -1)
		{
			return;
		}
		float num = resolvedItemHeight;
		if (index == -1)
		{
			int num2 = (int)(m_LastHeight / num);
			if (itemsSource.Count < num2)
			{
				m_ScrollView.scrollOffset = new Vector2(0f, 0f);
			}
			else
			{
				m_ScrollView.scrollOffset = new Vector2(0f, (float)itemsSource.Count * num);
			}
			return;
		}
		if (m_FirstVisibleIndex >= index)
		{
			m_ScrollView.scrollOffset = Vector2.up * (num * (float)index);
			return;
		}
		int num3 = (int)(m_LastHeight / num);
		if (index >= m_FirstVisibleIndex + num3)
		{
			int num4 = index - num3;
			float num5 = num - (m_LastHeight - (float)num3 * num);
			float y = num * (float)num4 + num5;
			m_ScrollView.scrollOffset = new Vector2(m_ScrollView.scrollOffset.x, y);
		}
	}

	private void OnPointerMove(PointerMoveEvent evt)
	{
		if (evt.button == 0)
		{
			if ((evt.pressedButtons & 1) == 0)
			{
				ProcessPointerUp(evt);
			}
			else
			{
				ProcessPointerDown(evt);
			}
		}
	}

	private void OnPointerDown(PointerDownEvent evt)
	{
		ProcessPointerDown(evt);
	}

	private void OnPointerUp(PointerUpEvent evt)
	{
		ProcessPointerUp(evt);
	}

	private void ProcessPointerDown(IPointerEvent evt)
	{
		if (HasValidDataAndBindings() && evt.isPrimary && evt.button == 0)
		{
			if (evt.pointerType != PointerType.mouse)
			{
				m_TouchDownTime = ((EventBase)evt).timestamp;
				m_TouchDownPosition = evt.position;
			}
			else
			{
				DoSelect(evt.localPosition, evt.clickCount, evt.actionKey, evt.shiftKey);
			}
		}
	}

	private void ProcessPointerUp(IPointerEvent evt)
	{
		if (!HasValidDataAndBindings() || !evt.isPrimary || evt.button != 0)
		{
			return;
		}
		if (evt.pointerType != PointerType.mouse)
		{
			long num = ((EventBase)evt).timestamp - m_TouchDownTime;
			Vector3 vector = evt.position - m_TouchDownPosition;
			if (num < 500 && vector.sqrMagnitude <= 100f)
			{
				DoSelect(evt.localPosition, evt.clickCount, evt.actionKey, evt.shiftKey);
			}
		}
		else
		{
			int num2 = (int)(evt.localPosition.y / (float)itemHeight);
			if (selectionType == SelectionType.Multiple && !evt.shiftKey && !evt.actionKey && m_SelectedIndices.Count > 1 && m_SelectedIndices.Contains(num2))
			{
				ProcessSingleClick(num2);
			}
		}
	}

	private void DoSelect(Vector2 localPosition, int clickCount, bool actionKey, bool shiftKey)
	{
		int num = (int)(localPosition.y / resolvedItemHeight);
		if (num > m_ItemsSource.Count - 1)
		{
			return;
		}
		int idFromIndex = GetIdFromIndex(num);
		switch (clickCount)
		{
		case 1:
			if (selectionType == SelectionType.None)
			{
				break;
			}
			if (selectionType == SelectionType.Multiple && actionKey)
			{
				m_RangeSelectionOrigin = num;
				if (m_SelectedIds.Contains(idFromIndex))
				{
					RemoveFromSelection(num);
				}
				else
				{
					AddToSelection(num);
				}
			}
			else if (selectionType == SelectionType.Multiple && shiftKey)
			{
				if (m_RangeSelectionOrigin == -1)
				{
					m_RangeSelectionOrigin = num;
					SetSelection(num);
					break;
				}
				ClearSelectionWithoutValidation();
				List<int> list = new List<int>();
				if (num < m_RangeSelectionOrigin)
				{
					for (int i = num; i <= m_RangeSelectionOrigin; i++)
					{
						list.Add(i);
					}
				}
				else
				{
					for (int j = m_RangeSelectionOrigin; j <= num; j++)
					{
						list.Add(j);
					}
				}
				AddToSelection(list);
			}
			else if (selectionType != SelectionType.Multiple || !m_SelectedIndices.Contains(num))
			{
				m_RangeSelectionOrigin = num;
				SetSelection(num);
			}
			break;
		case 2:
			if (this.onItemsChosen != null)
			{
				ProcessSingleClick(num);
			}
			this.onItemsChosen?.Invoke(m_SelectedItems);
			break;
		}
	}

	private void ProcessSingleClick(int clickedIndex)
	{
		m_RangeSelectionOrigin = clickedIndex;
		SetSelection(clickedIndex);
	}

	internal void SelectAll()
	{
		if (!HasValidDataAndBindings() || selectionType != SelectionType.Multiple)
		{
			return;
		}
		for (int i = 0; i < itemsSource.Count; i++)
		{
			int idFromIndex = GetIdFromIndex(i);
			object item = m_ItemsSource[i];
			foreach (RecycledItem item2 in m_Pool)
			{
				if (item2.id == idFromIndex)
				{
					item2.SetSelected(selected: true);
				}
			}
			if (!m_SelectedIds.Contains(idFromIndex))
			{
				m_SelectedIds.Add(idFromIndex);
				m_SelectedIndices.Add(i);
				m_SelectedItems.Add(item);
			}
		}
		NotifyOfSelectionChange();
		SaveViewData();
	}

	private int GetIdFromIndex(int index)
	{
		if (m_GetItemId == null)
		{
			return index;
		}
		return m_GetItemId(index);
	}

	public void AddToSelection(int index)
	{
		AddToSelection(new int[1] { index });
	}

	internal void AddToSelection(IList<int> indexes)
	{
		if (!HasValidDataAndBindings() || indexes == null || indexes.Count == 0)
		{
			return;
		}
		foreach (int index in indexes)
		{
			AddToSelectionWithoutValidation(index);
		}
		NotifyOfSelectionChange();
		SaveViewData();
	}

	private void AddToSelectionWithoutValidation(int index)
	{
		if (m_SelectedIndices.Contains(index))
		{
			return;
		}
		int idFromIndex = GetIdFromIndex(index);
		object item = m_ItemsSource[index];
		foreach (RecycledItem item2 in m_Pool)
		{
			if (item2.id == idFromIndex)
			{
				item2.SetSelected(selected: true);
			}
		}
		m_SelectedIds.Add(idFromIndex);
		m_SelectedIndices.Add(index);
		m_SelectedItems.Add(item);
	}

	public void RemoveFromSelection(int index)
	{
		if (HasValidDataAndBindings())
		{
			RemoveFromSelectionWithoutValidation(index);
			NotifyOfSelectionChange();
			SaveViewData();
		}
	}

	private void RemoveFromSelectionWithoutValidation(int index)
	{
		if (!m_SelectedIndices.Contains(index))
		{
			return;
		}
		int idFromIndex = GetIdFromIndex(index);
		object item = m_ItemsSource[index];
		foreach (RecycledItem item2 in m_Pool)
		{
			if (item2.id == idFromIndex)
			{
				item2.SetSelected(selected: false);
			}
		}
		m_SelectedIds.Remove(idFromIndex);
		m_SelectedIndices.Remove(index);
		m_SelectedItems.Remove(item);
	}

	public void SetSelection(int index)
	{
		if (index < 0)
		{
			ClearSelection();
			return;
		}
		SetSelection(new int[1] { index });
	}

	public void SetSelection(IEnumerable<int> indices)
	{
		SetSelectionInternal(indices, sendNotification: true);
	}

	public void SetSelectionWithoutNotify(IEnumerable<int> indices)
	{
		SetSelectionInternal(indices, sendNotification: false);
	}

	internal void SetSelectionInternal(IEnumerable<int> indices, bool sendNotification)
	{
		if (!HasValidDataAndBindings() || indices == null)
		{
			return;
		}
		ClearSelectionWithoutValidation();
		foreach (int index in indices)
		{
			AddToSelectionWithoutValidation(index);
		}
		if (sendNotification)
		{
			NotifyOfSelectionChange();
		}
		SaveViewData();
	}

	private void NotifyOfSelectionChange()
	{
		if (HasValidDataAndBindings())
		{
			this.onSelectionChange?.Invoke(m_SelectedItems);
			this.onSelectionChanged?.Invoke(m_SelectedItems);
		}
	}

	public void ClearSelection()
	{
		if (HasValidDataAndBindings() && m_SelectedIds.Count != 0)
		{
			ClearSelectionWithoutValidation();
			NotifyOfSelectionChange();
		}
	}

	private void ClearSelectionWithoutValidation()
	{
		foreach (RecycledItem item in m_Pool)
		{
			item.SetSelected(selected: false);
		}
		m_SelectedIds.Clear();
		m_SelectedIndices.Clear();
		m_SelectedItems.Clear();
	}

	public void ScrollTo(VisualElement visualElement)
	{
		m_ScrollView.ScrollTo(visualElement);
	}

	internal void SetDragAndDropController(IListViewDragAndDropController dragAndDropController)
	{
		if (m_Dragger == null)
		{
			m_Dragger = new ListViewDragger(this);
		}
		m_Dragger.dragAndDropController = dragAndDropController;
	}

	internal IListViewDragAndDropController GetDragAndDropController()
	{
		return m_Dragger?.dragAndDropController;
	}

	internal override void OnViewDataReady()
	{
		base.OnViewDataReady();
		string fullHierarchicalViewDataKey = GetFullHierarchicalViewDataKey();
		OverwriteFromViewData(this, fullHierarchicalViewDataKey);
	}

	protected override void ExecuteDefaultAction(EventBase evt)
	{
		base.ExecuteDefaultAction(evt);
		if (evt.eventTypeId == EventBase<PointerUpEvent>.TypeId())
		{
			m_Dragger?.OnPointerUp();
		}
		else if (evt.eventTypeId == EventBase<FocusEvent>.TypeId())
		{
			OnFocus(evt.leafTarget as VisualElement);
		}
	}

	private void OnScroll(float offset)
	{
		if (!HasValidDataAndBindings())
		{
			return;
		}
		m_ScrollOffset = offset;
		float num = resolvedItemHeight;
		int num2 = (int)(offset / num);
		m_ScrollView.contentContainer.style.paddingTop = (float)num2 * num;
		m_ScrollView.contentContainer.style.height = (float)itemsSource.Count * num;
		if (num2 == m_FirstVisibleIndex)
		{
			return;
		}
		m_FirstVisibleIndex = num2;
		if (m_Pool.Count <= 0)
		{
			return;
		}
		if (m_FirstVisibleIndex < m_Pool[0].index)
		{
			int num3 = m_Pool[0].index - m_FirstVisibleIndex;
			List<RecycledItem> scrollInsertionList = m_ScrollInsertionList;
			for (int i = 0; i < num3; i++)
			{
				if (m_Pool.Count <= 0)
				{
					break;
				}
				RecycledItem recycledItem = m_Pool[m_Pool.Count - 1];
				scrollInsertionList.Add(recycledItem);
				m_Pool.RemoveAt(m_Pool.Count - 1);
				recycledItem.element.SendToBack();
			}
			m_ScrollInsertionList = m_Pool;
			m_Pool = scrollInsertionList;
			m_Pool.AddRange(m_ScrollInsertionList);
			m_ScrollInsertionList.Clear();
		}
		else if (m_FirstVisibleIndex < m_Pool[m_Pool.Count - 1].index)
		{
			List<RecycledItem> scrollInsertionList2 = m_ScrollInsertionList;
			int num4 = 0;
			while (m_FirstVisibleIndex > m_Pool[num4].index)
			{
				RecycledItem recycledItem2 = m_Pool[num4];
				scrollInsertionList2.Add(recycledItem2);
				num4++;
				recycledItem2.element.BringToFront();
			}
			m_Pool.RemoveRange(0, num4);
			m_Pool.AddRange(scrollInsertionList2);
			scrollInsertionList2.Clear();
		}
		for (int j = 0; j < m_Pool.Count; j++)
		{
			int num5 = j + m_FirstVisibleIndex;
			if (num5 < itemsSource.Count)
			{
				Setup(m_Pool[j], num5);
			}
			else
			{
				m_Pool[j].element.style.display = DisplayStyle.None;
			}
		}
	}

	private bool HasValidDataAndBindings()
	{
		return itemsSource != null && makeItem != null && bindItem != null;
	}

	public void Refresh()
	{
		foreach (RecycledItem item in m_Pool)
		{
			item.DetachElement();
		}
		m_Pool.Clear();
		m_ScrollView.Clear();
		m_VisibleItemCount = 0;
		m_SelectedIndices.Clear();
		m_SelectedItems.Clear();
		if (m_SelectedIds.Count > 0)
		{
			for (int i = 0; i < m_ItemsSource.Count; i++)
			{
				if (m_SelectedIds.Contains(GetIdFromIndex(i)))
				{
					m_SelectedIndices.Add(i);
					m_SelectedItems.Add(m_ItemsSource[i]);
				}
			}
		}
		if (HasValidDataAndBindings())
		{
			m_LastHeight = m_ScrollView.layout.height;
			if (!float.IsNaN(m_LastHeight))
			{
				m_FirstVisibleIndex = (int)(m_ScrollOffset / resolvedItemHeight);
				ResizeHeight(m_LastHeight);
			}
		}
	}

	private void ResizeHeight(float height)
	{
		float num = resolvedItemHeight;
		float num2 = (float)itemsSource.Count * num;
		m_ScrollView.contentContainer.style.height = num2;
		float b = Mathf.Max(0f, num2 - m_ScrollView.contentViewport.layout.height);
		m_ScrollView.verticalScroller.highValue = Mathf.Min(Mathf.Max(m_ScrollOffset, m_ScrollView.verticalScroller.highValue), b);
		m_ScrollView.verticalScroller.value = Mathf.Min(m_ScrollOffset, m_ScrollView.verticalScroller.highValue);
		int num3 = Math.Min((int)(height / num) + 2, itemsSource.Count);
		if (m_VisibleItemCount != num3)
		{
			if (m_VisibleItemCount > num3)
			{
				int num4 = m_VisibleItemCount - num3;
				for (int i = 0; i < num4; i++)
				{
					int index = m_Pool.Count - 1;
					RecycledItem recycledItem = m_Pool[index];
					recycledItem.element.RemoveFromHierarchy();
					recycledItem.DetachElement();
					m_Pool.RemoveAt(index);
				}
			}
			else
			{
				int num5 = num3 - m_VisibleItemCount;
				for (int j = 0; j < num5; j++)
				{
					int num6 = j + m_FirstVisibleIndex + m_VisibleItemCount;
					VisualElement visualElement = makeItem();
					RecycledItem recycledItem2 = new RecycledItem(visualElement);
					m_Pool.Add(recycledItem2);
					visualElement.AddToClassList("unity-listview-item");
					visualElement.style.position = Position.Relative;
					visualElement.style.flexBasis = StyleKeyword.Initial;
					visualElement.style.marginTop = 0f;
					visualElement.style.marginBottom = 0f;
					visualElement.style.flexGrow = 0f;
					visualElement.style.flexShrink = 0f;
					visualElement.style.height = num;
					if (num6 < itemsSource.Count)
					{
						Setup(recycledItem2, num6);
					}
					else
					{
						visualElement.style.display = DisplayStyle.None;
					}
					m_ScrollView.Add(visualElement);
				}
			}
			m_VisibleItemCount = num3;
		}
		m_LastHeight = height;
		UpdateBackground();
	}

	private void Setup(RecycledItem recycledItem, int newIndex)
	{
		int index = recycledItem.index;
		int idFromIndex = GetIdFromIndex(newIndex);
		recycledItem.element.style.display = DisplayStyle.Flex;
		if (recycledItem.index != newIndex)
		{
			m_LastItemIndex = newIndex;
			if (showAlternatingRowBackgrounds != AlternatingRowBackground.None && newIndex % 2 == 1)
			{
				recycledItem.element.AddToClassList(itemAlternativeBackgroundUssClassName);
			}
			else
			{
				recycledItem.element.RemoveFromClassList(itemAlternativeBackgroundUssClassName);
			}
			if (recycledItem.index != -1)
			{
				unbindItem?.Invoke(recycledItem.element, recycledItem.index);
			}
			recycledItem.index = newIndex;
			recycledItem.id = idFromIndex;
			int num = newIndex - m_FirstVisibleIndex;
			if (num == m_ScrollView.contentContainer.childCount)
			{
				recycledItem.element.BringToFront();
			}
			else
			{
				recycledItem.element.PlaceBehind(m_ScrollView.contentContainer[num]);
			}
			bindItem(recycledItem.element, recycledItem.index);
			recycledItem.SetSelected(m_SelectedIds.Contains(idFromIndex));
			HandleFocus(recycledItem, index);
		}
	}

	private void OnFocus(VisualElement leafTarget)
	{
		if (leafTarget == m_ScrollView.contentContainer)
		{
			return;
		}
		m_LastFocusedElementTreeChildIndexes.Clear();
		if (m_ScrollView.contentContainer.FindElementInTree(leafTarget, m_LastFocusedElementTreeChildIndexes))
		{
			VisualElement visualElement = m_ScrollView.contentContainer[m_LastFocusedElementTreeChildIndexes[0]];
			foreach (RecycledItem item in m_Pool)
			{
				if (item.element == visualElement)
				{
					m_LastFocusedElementIndex = item.index;
					break;
				}
			}
			m_LastFocusedElementTreeChildIndexes.RemoveAt(0);
		}
		else
		{
			m_LastFocusedElementIndex = -1;
		}
	}

	private void HandleFocus(RecycledItem recycledItem, int previousIndex)
	{
		if (m_LastFocusedElementIndex != -1)
		{
			if (m_LastFocusedElementIndex == recycledItem.index)
			{
				recycledItem.element.ElementAtTreePath(m_LastFocusedElementTreeChildIndexes)?.Focus();
			}
			else if (m_LastFocusedElementIndex != previousIndex)
			{
				recycledItem.element.ElementAtTreePath(m_LastFocusedElementTreeChildIndexes)?.Blur();
			}
			else
			{
				m_ScrollView.contentContainer.Focus();
			}
		}
	}

	private void UpdateBackground()
	{
		float num = m_ScrollView.contentViewport.layout.size.y - m_ScrollView.contentContainer.layout.size.y;
		if (showAlternatingRowBackgrounds != AlternatingRowBackground.All || num <= 0f)
		{
			m_EmptyRows.RemoveFromHierarchy();
			return;
		}
		if (m_EmptyRows.parent == null)
		{
			m_ScrollView.contentViewport.Add(m_EmptyRows);
		}
		float num2 = resolvedItemHeight;
		int num3 = Mathf.FloorToInt(num / num2) + 1;
		if (num3 > m_EmptyRows.childCount)
		{
			int num4 = num3 - m_EmptyRows.childCount;
			for (int i = 0; i < num4; i++)
			{
				VisualElement visualElement = new VisualElement();
				visualElement.style.flexShrink = 0f;
				m_EmptyRows.Add(visualElement);
			}
		}
		int num5 = m_LastItemIndex;
		int num6 = m_EmptyRows.hierarchy.childCount;
		for (int j = 0; j < num6; j++)
		{
			VisualElement visualElement2 = m_EmptyRows.hierarchy[j];
			num5++;
			visualElement2.style.height = num2;
			visualElement2.EnableInClassList(itemAlternativeBackgroundUssClassName, num5 % 2 == 1);
		}
	}

	private void OnSizeChanged(GeometryChangedEvent evt)
	{
		if (HasValidDataAndBindings() && !Mathf.Approximately(evt.newRect.height, evt.oldRect.height))
		{
			ResizeHeight(evt.newRect.height);
		}
	}

	private void OnCustomStyleResolved(CustomStyleResolvedEvent e)
	{
		if (!m_ItemHeightIsInline && e.customStyle.TryGetValue(s_ItemHeightProperty, out var value) && m_ItemHeight != value)
		{
			m_ItemHeight = value;
			Refresh();
		}
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		Refresh();
	}
}
