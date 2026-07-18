using System.Collections.Generic;
using UnityEngine;

public class UIPrefabEditorHierarchy : MonoBehaviour
{
	[Header("References")]
	public UIPrefabEditorHierarchyItem HierarchyItemPrefab;

	private Dictionary<GameObject, UIPrefabEditorHierarchyItem> _items = new Dictionary<GameObject, UIPrefabEditorHierarchyItem>();

	private List<GameObject> _hierarchyItemsToDelete = new List<GameObject>();

	private bool _shouldRecalculate;

	private void Awake()
	{
		HierarchyItemPrefab.gameObject.SetActive(value: false);
	}

	public UIPrefabEditorHierarchyItem GetHierarchyItem(GameObject itemObject)
	{
		return _items[itemObject];
	}

	private void LateUpdate()
	{
		if (_shouldRecalculate)
		{
			_shouldRecalculate = false;
			RecalculateHierarchyOrder();
		}
	}

	public void RecalculateNextFrame()
	{
		_shouldRecalculate = true;
	}

	public void CreateHierarchyItem(GameObject gameObject, bool isRoot)
	{
		if (!_items.ContainsKey(gameObject))
		{
			UIPrefabEditorHierarchyItem uIPrefabEditorHierarchyItem = Object.Instantiate(HierarchyItemPrefab, HierarchyItemPrefab.transform.parent);
			uIPrefabEditorHierarchyItem.gameObject.SetActive(value: true);
			uIPrefabEditorHierarchyItem.ItemObject = gameObject;
			_items.Add(gameObject, uIPrefabEditorHierarchyItem);
			uIPrefabEditorHierarchyItem.Buttons.IsVisible = false;
			uIPrefabEditorHierarchyItem.IsRoot = isRoot;
			if (gameObject.GetComponent<ItemObjectRoot>() != null)
			{
				ItemManager.Instance.ItemInEdition = gameObject;
			}
		}
	}

	public static bool IsChildOf(GameObject gameObject, GameObject parentObject)
	{
		if (gameObject.transform.parent == null)
		{
			return false;
		}
		Transform parent = gameObject.transform.parent;
		if (parent == parentObject.transform)
		{
			return true;
		}
		return IsChildOf(parent.gameObject, parentObject);
	}

	public void ParentHierarchyItem(UIPrefabEditorHierarchyItem childItem)
	{
		UIPrefabEditorHierarchyItem uIPrefabEditorHierarchyItem = null;
		foreach (KeyValuePair<GameObject, UIPrefabEditorHierarchyItem> item in _items)
		{
			if (item.Value.IsHovered && item.Value != childItem)
			{
				uIPrefabEditorHierarchyItem = item.Value;
			}
		}
		if (!(uIPrefabEditorHierarchyItem == null))
		{
			if (IsChildOf(uIPrefabEditorHierarchyItem.ItemObject, childItem.ItemObject))
			{
				Debug.Log("Block parenting! Cannot parent to child object.");
				return;
			}
			childItem.ItemObject.transform.SetParent(uIPrefabEditorHierarchyItem.ItemObject.transform);
			childItem.ItemObject.transform.SetSiblingIndex(0);
			RecalculateHierarchyOrder();
		}
	}

	public void DeleteAllHierarchyItemsThatDoNotExist()
	{
		foreach (KeyValuePair<GameObject, UIPrefabEditorHierarchyItem> item in _items)
		{
			if (item.Key == null)
			{
				_hierarchyItemsToDelete.Add(item.Key);
			}
		}
		foreach (GameObject item2 in _hierarchyItemsToDelete)
		{
			Object.Destroy(_items[item2].gameObject);
			_items.Remove(item2);
		}
		_hierarchyItemsToDelete.Clear();
	}

	private void RecalculateHierarchyOrder()
	{
		List<UIPrefabEditorHierarchyItem> list = new List<UIPrefabEditorHierarchyItem>();
		foreach (KeyValuePair<GameObject, UIPrefabEditorHierarchyItem> item in _items)
		{
			GameObject key = item.Key;
			if (!(key != null) || !(key.transform != null) || !(key.transform.parent != null))
			{
				list.Add(item.Value);
				RecalculateHierarchyOrderRecursive(list, item.Value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			UIPrefabEditorHierarchyItem uIPrefabEditorHierarchyItem = list[i];
			if (uIPrefabEditorHierarchyItem.ItemObject != null)
			{
				uIPrefabEditorHierarchyItem.ItemObject.transform.SetAsLastSibling();
				uIPrefabEditorHierarchyItem.transform.SetAsLastSibling();
			}
		}
	}

	private void RecalculateHierarchyOrderRecursive(List<UIPrefabEditorHierarchyItem> items, UIPrefabEditorHierarchyItem parentItem, int depth = 0)
	{
		depth++;
		List<UIPrefabEditorHierarchyItem> list = new List<UIPrefabEditorHierarchyItem>();
		foreach (KeyValuePair<GameObject, UIPrefabEditorHierarchyItem> item in _items)
		{
			GameObject key = item.Key;
			if (key != null && key.transform != null && key.transform.parent != null && parentItem != null && parentItem.ItemObject != null && key.transform.parent == parentItem.ItemObject.transform)
			{
				list.Add(item.Value);
			}
		}
		list.Sort((UIPrefabEditorHierarchyItem a, UIPrefabEditorHierarchyItem b) => b.ItemObject.transform.GetSiblingIndex().CompareTo(a.ItemObject.transform.GetSiblingIndex()));
		foreach (UIPrefabEditorHierarchyItem item2 in list)
		{
			int num = items.IndexOf(parentItem);
			items.Insert(num + 1, item2);
			RecalculateHierarchyOrderRecursive(items, item2, depth);
		}
	}
}
