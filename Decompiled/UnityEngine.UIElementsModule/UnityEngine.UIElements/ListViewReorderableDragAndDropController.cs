using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements;

internal class ListViewReorderableDragAndDropController : IListViewDragAndDropController, IDragAndDropController<object, IListDragAndDropArgs>, IReorderable<object>
{
	protected readonly ListView m_ListView;

	public bool enableReordering { get; set; }

	public Action<ItemMoveArgs<object>> onItemMoved { get; set; }

	public ListViewReorderableDragAndDropController(ListView listView)
	{
		m_ListView = listView;
		enableReordering = true;
	}

	public virtual bool CanStartDrag(IEnumerable<object> items)
	{
		return enableReordering;
	}

	public virtual StartDragArgs SetupDragAndDrop(IEnumerable<object> items)
	{
		string text = string.Empty;
		foreach (object item in items)
		{
			if (string.IsNullOrEmpty(text))
			{
				int selectedIndex = m_ListView.selectedIndex;
				Label label = m_ListView.GetRecycledItemFromIndex(selectedIndex)?.element.Q<Label>();
				text = ((label != null) ? label.text : $"Item {selectedIndex}");
				continue;
			}
			text = "<Multiple>";
			break;
		}
		return new StartDragArgs(text, m_ListView);
	}

	public virtual DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args)
	{
		if (args.dragAndDropPosition == DragAndDropPosition.OverItem || !enableReordering)
		{
			return DragVisualMode.Rejected;
		}
		return (args.dragAndDropData.userData == m_ListView) ? DragVisualMode.Move : DragVisualMode.Rejected;
	}

	public virtual void OnDrop(IListDragAndDropArgs args)
	{
		int num = 0;
		int[] array = m_ListView.selectedIndices.OrderBy((int i) => i).ToArray();
		for (int num2 = array.Length - 1; num2 >= 0; num2--)
		{
			int num3 = array[num2];
			if (num3 < args.insertAtIndex)
			{
				num--;
			}
			m_ListView.itemsSource.RemoveAt(num3);
		}
		DragAndDropPosition dragAndDropPosition = args.dragAndDropPosition;
		DragAndDropPosition dragAndDropPosition2 = dragAndDropPosition;
		if ((uint)(dragAndDropPosition2 - 1) <= 1u)
		{
			InsertRange(args.insertAtIndex + num);
			m_ListView.Refresh();
			return;
		}
		throw new ArgumentException(string.Format("{0} is not supported by {1}.", args.dragAndDropPosition, "ListViewReorderableDragAndDropController"));
	}

	private void InsertRange(int index)
	{
		List<int> list = new List<int>();
		object[] array = m_ListView.selectedItems.ToArray();
		int[] array2 = m_ListView.selectedIndices.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			object obj = array[i];
			m_ListView.itemsSource.Insert(index, obj);
			onItemMoved?.Invoke(new ItemMoveArgs<object>
			{
				item = obj,
				newIndex = index,
				previousIndex = array2[i]
			});
			list.Add(index);
			index++;
		}
		m_ListView.SetSelectionWithoutNotify(list);
	}
}
