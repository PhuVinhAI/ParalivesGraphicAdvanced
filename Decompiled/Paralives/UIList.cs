using System.Collections.Generic;
using UnityEngine;

public class UIList : MonoBehaviour
{
	[Header("UIList")]
	public bool InSelectionMode;

	public bool CanMultiSelect;

	public UIListItemBase ItemModel;

	public UIListItemBase[] ExtraItemModels;

	public Transform ItemContainerParent;

	private List<UIListItemBase> _pooledItems = new List<UIListItemBase>();

	public List<UIListItemBase> CurrentItems { get; private set; } = new List<UIListItemBase>();

	public UIListItemBase ShiftSelectionStartItem { get; set; }

	private void Awake()
	{
		ItemModel.gameObject.SetActive(value: false);
		UIListItemBase[] extraItemModels = ExtraItemModels;
		for (int i = 0; i < extraItemModels.Length; i++)
		{
			extraItemModels[i].gameObject.SetActive(value: false);
		}
	}

	public T CreateItem<T>() where T : class
	{
		UIListItemBase uIListItemBase = CreateItemWithoutInsert<T>();
		CurrentItems.Add(uIListItemBase);
		return uIListItemBase as T;
	}

	public T CreateItemAtIndex<T>(int index) where T : class
	{
		UIListItemBase uIListItemBase = CreateItemWithoutInsert<T>();
		CurrentItems.Insert(index, uIListItemBase);
		return uIListItemBase as T;
	}

	private UIListItemBase CreateItemWithoutInsert<T>() where T : class
	{
		UIListItemBase uIListItemBase = PullPooledItemOfType<T>();
		if (uIListItemBase == null)
		{
			UIListItemBase itemModel = GetItemModel<T>();
			uIListItemBase = Object.Instantiate(itemModel, (ItemContainerParent == null) ? itemModel.transform.parent : ItemContainerParent);
		}
		uIListItemBase.ParentUIList = this;
		uIListItemBase.gameObject.SetActive(value: true);
		uIListItemBase.transform.SetAsLastSibling();
		return uIListItemBase;
	}

	private UIListItemBase GetItemModel<T>() where T : class
	{
		if (ItemModel is T)
		{
			return ItemModel;
		}
		UIListItemBase[] extraItemModels = ExtraItemModels;
		foreach (UIListItemBase uIListItemBase in extraItemModels)
		{
			if (uIListItemBase is T)
			{
				return uIListItemBase;
			}
		}
		return null;
	}

	public UIListItemBase PullPooledItemOfType<T>() where T : class
	{
		for (int num = _pooledItems.Count - 1; num >= 0; num--)
		{
			UIListItemBase uIListItemBase = _pooledItems[num];
			if (uIListItemBase is T)
			{
				_pooledItems.RemoveAt(num);
				return uIListItemBase;
			}
		}
		return null;
	}

	public T GetOrReplaceItemAtIndex<T>(int index) where T : class
	{
		if (index < CurrentItems.Count)
		{
			if (CurrentItems[index] is T result)
			{
				return result;
			}
			DeactivateAndPoolItemAtIndex(index);
			return CreateItemAtIndex<T>(index);
		}
		return CreateItem<T>();
	}

	public T GetItemAtIndex<T>(int index) where T : class
	{
		if (index < CurrentItems.Count)
		{
			return CurrentItems[index] as T;
		}
		return CreateItem<T>();
	}

	public void DeactivateAndPoolAllItems()
	{
		DeactivateAndPoolAllItemsAtIndexAndAfter(0);
	}

	public void DeactivateAndPoolAllItemsAtIndexAndAfter(int index)
	{
		int num;
		for (num = index; num < CurrentItems.Count; num++)
		{
			DeactivateAndPoolItemAtIndex(num);
			num--;
		}
	}

	public void DeactivateAndPoolItemAtIndex(int index)
	{
		if (index >= 0)
		{
			UIListItemBase uIListItemBase = CurrentItems[index];
			uIListItemBase.gameObject.SetActive(value: false);
			if (uIListItemBase.ParaToggleGroup != null)
			{
				uIListItemBase.ParaToggleGroup.Clear();
			}
			uIListItemBase.OnDeactivateForPool();
			_pooledItems.Add(uIListItemBase);
			CurrentItems.RemoveAt(index);
		}
	}

	public void DeactivateAndPoolItem(UIListItemBase itemToDeactivate)
	{
		int index = -1;
		for (int i = 0; i < CurrentItems.Count; i++)
		{
			if (CurrentItems[i] == itemToDeactivate)
			{
				index = i;
			}
		}
		DeactivateAndPoolItemAtIndex(index);
	}

	public void DestroyAllItems()
	{
		DeactivateAndPoolAllItems();
		foreach (UIListItemBase pooledItem in _pooledItems)
		{
			Object.Destroy(pooledItem);
		}
		_pooledItems.Clear();
	}

	public void PerformShiftSelection(UIListItemBase clickedItem)
	{
		int a = ((!(ShiftSelectionStartItem == null)) ? CurrentItems.IndexOf(ShiftSelectionStartItem) : 0);
		int b = CurrentItems.IndexOf(clickedItem);
		int num = Mathf.Min(a, b);
		int num2 = Mathf.Max(a, b);
		for (int i = 0; i < CurrentItems.Count; i++)
		{
			CurrentItems[i].IsOn = i >= num && i <= num2;
		}
	}

	public void DeselectAllItems()
	{
		foreach (UIListItemBase currentItem in CurrentItems)
		{
			currentItem.IsOn = false;
		}
	}

	public bool HasSelectedItem()
	{
		foreach (UIListItemBase currentItem in CurrentItems)
		{
			if (currentItem.IsOn)
			{
				return true;
			}
		}
		return false;
	}
}
