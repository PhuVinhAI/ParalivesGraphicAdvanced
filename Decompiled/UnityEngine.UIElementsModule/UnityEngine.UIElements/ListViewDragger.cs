using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements;

internal class ListViewDragger : DragEventsProcessor
{
	internal struct DragPosition : IEquatable<DragPosition>
	{
		public int insertAtIndex;

		public ListView.RecycledItem recycledItem;

		public DragAndDropPosition dragAndDropPosition;

		public bool Equals(DragPosition other)
		{
			return insertAtIndex == other.insertAtIndex && object.Equals(recycledItem, other.recycledItem) && dragAndDropPosition == other.dragAndDropPosition;
		}

		public override bool Equals(object obj)
		{
			return obj is DragPosition && Equals((DragPosition)obj);
		}

		public override int GetHashCode()
		{
			int num = insertAtIndex;
			num = (num * 397) ^ ((recycledItem != null) ? recycledItem.GetHashCode() : 0);
			return (num * 397) ^ (int)dragAndDropPosition;
		}
	}

	private DragPosition m_LastDragPosition;

	private readonly VisualElement m_DragHoverBar;

	private readonly List<VisualElement> m_PickedElements = new List<VisualElement>();

	public const int k_EmptyIndex = -1;

	private const int k_AutoScrollAreaSize = 5;

	private const int k_BetweenElementsAreaSize = 5;

	private const int k_PanSpeed = 20;

	private const int k_DragHoverBarHeight = 2;

	private ListView targetListView => m_Target as ListView;

	private ScrollView targetScrollView => targetListView.m_ScrollView;

	public IListViewDragAndDropController dragAndDropController { get; set; }

	public ListViewDragger(ListView listView)
		: base(listView)
	{
		m_DragHoverBar = new VisualElement();
		m_DragHoverBar.AddToClassList(ListView.dragHoverBarUssClassName);
		m_DragHoverBar.style.width = targetListView.localBound.width;
		m_DragHoverBar.style.visibility = Visibility.Hidden;
		m_DragHoverBar.pickingMode = PickingMode.Ignore;
		targetListView.RegisterCallback<GeometryChangedEvent>(delegate
		{
			m_DragHoverBar.style.width = targetListView.localBound.width;
		});
		targetListView.m_ScrollView.contentViewport.Add(m_DragHoverBar);
	}

	protected override bool CanStartDrag(Vector3 pointerPosition)
	{
		if (dragAndDropController == null)
		{
			return false;
		}
		if (!targetListView.selectedItems.Any())
		{
			return false;
		}
		if (!targetScrollView.contentContainer.worldBound.Contains(pointerPosition))
		{
			return false;
		}
		return dragAndDropController.CanStartDrag(targetListView.selectedItems);
	}

	protected override StartDragArgs StartDrag(Vector3 pointerPosition)
	{
		return dragAndDropController.SetupDragAndDrop(targetListView.selectedItems);
	}

	protected override DragVisualMode UpdateDrag(Vector3 pointerPosition)
	{
		DragPosition dragPosition = default(DragPosition);
		DragVisualMode visualMode = GetVisualMode(pointerPosition, ref dragPosition);
		if (visualMode == DragVisualMode.Rejected)
		{
			ClearDragAndDropUI();
		}
		else
		{
			ApplyDragAndDropUI(dragPosition);
		}
		return visualMode;
	}

	private DragVisualMode GetVisualMode(Vector3 pointerPosition, ref DragPosition dragPosition)
	{
		if (dragAndDropController == null)
		{
			return DragVisualMode.Rejected;
		}
		HandleDragAndScroll(pointerPosition);
		if (!TryGetDragPosition(pointerPosition, ref dragPosition))
		{
			return DragVisualMode.Rejected;
		}
		ListDragAndDropArgs listDragAndDropArgs = MakeDragAndDropArgs(dragPosition);
		return dragAndDropController.HandleDragAndDrop(listDragAndDropArgs);
	}

	protected override void OnDrop(Vector3 pointerPosition)
	{
		DragPosition dragPosition = default(DragPosition);
		if (TryGetDragPosition(pointerPosition, ref dragPosition))
		{
			ListDragAndDropArgs listDragAndDropArgs = MakeDragAndDropArgs(dragPosition);
			if (dragAndDropController.HandleDragAndDrop(listDragAndDropArgs) != DragVisualMode.Rejected)
			{
				dragAndDropController.OnDrop(listDragAndDropArgs);
			}
		}
	}

	protected void HandleDragAndScroll(Vector2 pointerPosition)
	{
		bool flag = pointerPosition.y < targetScrollView.worldBound.yMin + 5f;
		bool flag2 = pointerPosition.y > targetScrollView.worldBound.yMax - 5f;
		if (flag || flag2)
		{
			targetScrollView.scrollOffset += (flag ? Vector2.down : Vector2.up) * 20f;
		}
	}

	protected void ApplyDragAndDropUI(DragPosition dragPosition)
	{
		if (m_LastDragPosition.Equals(dragPosition))
		{
			return;
		}
		ClearDragAndDropUI();
		m_LastDragPosition = dragPosition;
		switch (dragPosition.dragAndDropPosition)
		{
		case DragAndDropPosition.OverItem:
			dragPosition.recycledItem.element.AddToClassList(ListView.itemDragHoverUssClassName);
			break;
		case DragAndDropPosition.BetweenItems:
			if (dragPosition.insertAtIndex == 0)
			{
				PlaceHoverBarAt(0f);
			}
			else
			{
				PlaceHoverBarAtElement(targetListView.GetRecycledItemFromIndex(dragPosition.insertAtIndex - 1).element);
			}
			break;
		case DragAndDropPosition.OutsideItems:
		{
			ListView.RecycledItem recycledItemFromIndex = targetListView.GetRecycledItemFromIndex(targetListView.itemsSource.Count - 1);
			if (recycledItemFromIndex != null)
			{
				PlaceHoverBarAtElement(recycledItemFromIndex.element);
			}
			else
			{
				PlaceHoverBarAt(0f);
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("dragAndDropPosition", dragPosition.dragAndDropPosition, "Unsupported dragAndDropPosition value");
		}
	}

	protected bool TryGetDragPosition(Vector2 pointerPosition, ref DragPosition dragPosition)
	{
		ListView.RecycledItem recycledItem = GetRecycledItem(pointerPosition);
		if (recycledItem != null)
		{
			if (recycledItem.element.worldBound.yMax - pointerPosition.y < 5f)
			{
				dragPosition.insertAtIndex = recycledItem.index + 1;
				dragPosition.dragAndDropPosition = DragAndDropPosition.BetweenItems;
				return true;
			}
			if (pointerPosition.y - recycledItem.element.worldBound.yMin > 5f)
			{
				Vector2 scrollOffset = targetScrollView.scrollOffset;
				targetScrollView.ScrollTo(recycledItem.element);
				if (scrollOffset != targetScrollView.scrollOffset)
				{
					return TryGetDragPosition(pointerPosition, ref dragPosition);
				}
				dragPosition.recycledItem = recycledItem;
				dragPosition.insertAtIndex = -1;
				dragPosition.dragAndDropPosition = DragAndDropPosition.OverItem;
				return true;
			}
			dragPosition.insertAtIndex = recycledItem.index;
			dragPosition.dragAndDropPosition = DragAndDropPosition.BetweenItems;
			return true;
		}
		if (!targetListView.worldBound.Contains(pointerPosition))
		{
			return false;
		}
		dragPosition.dragAndDropPosition = DragAndDropPosition.OutsideItems;
		if (pointerPosition.y >= targetScrollView.contentContainer.worldBound.yMax)
		{
			dragPosition.insertAtIndex = targetListView.itemsSource.Count;
		}
		else
		{
			dragPosition.insertAtIndex = 0;
		}
		return true;
	}

	private ListDragAndDropArgs MakeDragAndDropArgs(DragPosition dragPosition)
	{
		object target = null;
		ListView.RecycledItem recycledItem = dragPosition.recycledItem;
		if (recycledItem != null)
		{
			target = targetListView.itemsSource[recycledItem.index];
		}
		return new ListDragAndDropArgs
		{
			target = target,
			insertAtIndex = dragPosition.insertAtIndex,
			dragAndDropPosition = dragPosition.dragAndDropPosition
		};
	}

	private void PlaceHoverBarAtElement(VisualElement element)
	{
		VisualElement contentViewport = targetScrollView.contentViewport;
		PlaceHoverBarAt(Mathf.Min(contentViewport.WorldToLocal(element.worldBound).yMax, contentViewport.localBound.yMax - 2f));
	}

	private void PlaceHoverBarAt(float top)
	{
		m_DragHoverBar.style.top = top;
		m_DragHoverBar.style.visibility = Visibility.Visible;
	}

	protected override void ClearDragAndDropUI()
	{
		m_LastDragPosition = default(DragPosition);
		foreach (ListView.RecycledItem item in targetListView.Pool)
		{
			item.element.RemoveFromClassList(ListView.itemDragHoverUssClassName);
		}
		m_DragHoverBar.style.visibility = Visibility.Hidden;
	}

	private ListView.RecycledItem GetRecycledItem(Vector3 pointerPosition)
	{
		foreach (ListView.RecycledItem item in targetListView.Pool)
		{
			if (item.element.worldBound.Contains(pointerPosition))
			{
				return item;
			}
		}
		return null;
	}
}
