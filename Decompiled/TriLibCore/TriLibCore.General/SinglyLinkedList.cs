using System;
using System.Collections;
using System.Collections.Generic;

namespace TriLibCore.General;

public class SinglyLinkedList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable where T : struct
{
	internal class SinglyLinkedListNode
	{
		public T Value;

		public SinglyLinkedListNode Next;

		public SinglyLinkedListNode(T value)
		{
			Value = value;
		}
	}

	internal struct SinglyLinkedListEnumerator(SinglyLinkedList<T> singlyLinkedList) : IEnumerator<T>, IDisposable, IEnumerator
	{
		private SinglyLinkedList<T> _singlyLinkedList = singlyLinkedList;

		private SinglyLinkedListNode _currentNode = _singlyLinkedList?._first;

		public T Current => _currentNode?.Value ?? default(T);

		object IEnumerator.Current => Current;

		public void Dispose()
		{
			_singlyLinkedList = null;
		}

		public bool MoveNext()
		{
			_currentNode = _currentNode?.Next;
			return _currentNode != null;
		}

		public void Reset()
		{
			_currentNode = _singlyLinkedList?._first;
		}
	}

	private SinglyLinkedListNode _first;

	private SinglyLinkedListNode _last;

	private SinglyLinkedListNode[] _items;

	private bool _dirtyItems = true;

	public int Count { get; set; }

	public bool IsReadOnly { get; set; }

	public T this[int index]
	{
		get
		{
			if (_dirtyItems)
			{
				SetupFastAccess();
			}
			return _items[index]?.Value ?? default(T);
		}
		set
		{
			if (_dirtyItems)
			{
				SetupFastAccess();
			}
			_items[index].Value = value;
		}
	}

	public IEnumerator<T> GetEnumerator()
	{
		if (_items == null)
		{
			throw new Exception("Fast access is not ready");
		}
		return (IEnumerator<T>)_items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (_items == null)
		{
			throw new Exception("Fast access is not ready");
		}
		return _items.GetEnumerator();
	}

	public void Add(T item)
	{
		SinglyLinkedListNode singlyLinkedListNode = new SinglyLinkedListNode(item);
		if (_first == null)
		{
			_first = singlyLinkedListNode;
			_last = singlyLinkedListNode;
		}
		else
		{
			_last.Next = singlyLinkedListNode;
			_last = singlyLinkedListNode;
		}
		Count++;
		_dirtyItems = true;
	}

	public void Clear()
	{
		for (SinglyLinkedListNode singlyLinkedListNode = _first; singlyLinkedListNode != null; singlyLinkedListNode = singlyLinkedListNode.Next)
		{
			singlyLinkedListNode.Next = null;
		}
		_first = null;
		_last = null;
		_dirtyItems = true;
	}

	public bool Contains(T item)
	{
		return IndexOf(item) > -1;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		if (_dirtyItems)
		{
			SetupFastAccess();
		}
		for (int i = 0; i < _items.Length; i++)
		{
			array[i] = _items[i].Value;
		}
	}

	public bool Remove(T item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(T item)
	{
		if (_dirtyItems)
		{
			SetupFastAccess();
		}
		for (int i = 0; i < _items.Length; i++)
		{
			if (object.Equals(_items[i].Value, item))
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, T item)
	{
		SinglyLinkedListNode singlyLinkedListNode = _first;
		for (int i = 0; i < index; i++)
		{
			if (singlyLinkedListNode == null)
			{
				break;
			}
			singlyLinkedListNode = singlyLinkedListNode.Next;
		}
		if (singlyLinkedListNode == null)
		{
			Add(item);
		}
		else
		{
			singlyLinkedListNode.Next = new SinglyLinkedListNode(item);
			Count++;
		}
		_dirtyItems = true;
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void SetupFastAccess()
	{
		if (_items == null)
		{
			_items = new SinglyLinkedListNode[Count];
			SinglyLinkedListNode singlyLinkedListNode = _first;
			int num = 0;
			while (singlyLinkedListNode != null)
			{
				_items[num++] = singlyLinkedListNode;
				singlyLinkedListNode = singlyLinkedListNode.Next;
			}
		}
	}
}
