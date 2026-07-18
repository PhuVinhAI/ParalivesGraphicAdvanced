using System;
using System.Collections;
using System.Collections.Generic;

namespace TriLibCore.General;

public class OrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	public sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable
	{
		public struct Enumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			private LinkedListNode<KeyValuePair<TKey, TValue>> current;

			private KeyCollection parent;

			public TKey Current => current.Value.Key;

			object IEnumerator.Current => Current;

			internal Enumerator(KeyCollection parent)
			{
				this.parent = parent;
				current = null;
			}

			public void Dispose()
			{
				parent = null;
				current = null;
			}

			public bool MoveNext()
			{
				if (current == null)
				{
					if (parent.parent.mLinkedList.Count > 0)
					{
						current = parent.parent.mLinkedList.First;
						return true;
					}
					return false;
				}
				if (current.Next != null)
				{
					current = current.Next;
					return true;
				}
				return false;
			}

			void IEnumerator.Reset()
			{
				current = null;
			}
		}

		private OrderedDictionary<TKey, TValue> parent;

		public int Count => parent.mLinkedList.Count;

		bool ICollection<TKey>.IsReadOnly => true;

		internal KeyCollection(OrderedDictionary<TKey, TValue> parent)
		{
			this.parent = parent;
		}

		public void CopyTo(TKey[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (array.Rank > 1)
			{
				throw new ArgumentException("array", "array must only have one dimension");
			}
			if (array.Length - arrayIndex > parent.mLinkedList.Count)
			{
				throw new ArgumentException("array", "array does not have enough space starting at arrayIndex");
			}
			int num = arrayIndex;
			foreach (KeyValuePair<TKey, TValue> mLinked in parent.mLinkedList)
			{
				array[num] = mLinked.Key;
				num++;
			}
		}

		public IEnumerator<TKey> GetEnumerator()
		{
			return new Enumerator(this);
		}

		void ICollection<TKey>.Add(TKey item)
		{
			throw new NotSupportedException();
		}

		void ICollection<TKey>.Clear()
		{
			throw new NotSupportedException();
		}

		bool ICollection<TKey>.Contains(TKey item)
		{
			foreach (KeyValuePair<TKey, TValue> mLinked in parent.mLinkedList)
			{
				if (mLinked.Key.Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		bool ICollection<TKey>.Remove(TKey item)
		{
			throw new NotSupportedException();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Enumerator(this);
		}
	}

	public sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable
	{
		public struct Enumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			private LinkedListNode<KeyValuePair<TKey, TValue>> current;

			private ValueCollection parent;

			public TValue Current => current.Value.Value;

			object IEnumerator.Current => Current;

			internal Enumerator(ValueCollection parent)
			{
				this.parent = parent;
				current = null;
			}

			public void Dispose()
			{
				parent = null;
				current = null;
			}

			public bool MoveNext()
			{
				if (current == null)
				{
					if (parent.parent.mLinkedList.Count > 0)
					{
						current = parent.parent.mLinkedList.First;
						return true;
					}
					return false;
				}
				if (current.Next != null)
				{
					current = current.Next;
					return true;
				}
				return false;
			}

			void IEnumerator.Reset()
			{
				current = null;
			}
		}

		private OrderedDictionary<TKey, TValue> parent;

		public int Count => parent.mLinkedList.Count;

		bool ICollection<TValue>.IsReadOnly => true;

		internal ValueCollection(OrderedDictionary<TKey, TValue> parent)
		{
			this.parent = parent;
		}

		public void CopyTo(TValue[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (array.Rank > 1)
			{
				throw new ArgumentException("array", "array must only have one dimension");
			}
			if (array.Length - arrayIndex > parent.mLinkedList.Count)
			{
				throw new ArgumentException("array", "array does not have enough space starting at arrayIndex");
			}
			int num = arrayIndex;
			foreach (KeyValuePair<TKey, TValue> mLinked in parent.mLinkedList)
			{
				array[num] = mLinked.Value;
				num++;
			}
		}

		public IEnumerator<TValue> GetEnumerator()
		{
			return new Enumerator(this);
		}

		void ICollection<TValue>.Add(TValue item)
		{
			throw new NotSupportedException();
		}

		void ICollection<TValue>.Clear()
		{
			throw new NotSupportedException();
		}

		bool ICollection<TValue>.Contains(TValue item)
		{
			foreach (KeyValuePair<TKey, TValue> mLinked in parent.mLinkedList)
			{
				if (mLinked.Value.Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		bool ICollection<TValue>.Remove(TValue item)
		{
			throw new NotSupportedException();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Enumerator(this);
		}
	}

	private Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> mDictionary;

	private LinkedList<KeyValuePair<TKey, TValue>> mLinkedList;

	private ValueCollection valueCollection;

	private KeyCollection keyCollection;

	public ICollection<TKey> Keys => keyCollection;

	public ICollection<TValue> Values => valueCollection;

	public TValue this[TKey key]
	{
		get
		{
			return mDictionary[key].Value.Value;
		}
		set
		{
			if (mDictionary.ContainsKey(key))
			{
				LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = mDictionary[key];
				linkedListNode.Value = new KeyValuePair<TKey, TValue>(key, value);
			}
			else
			{
				LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(new KeyValuePair<TKey, TValue>(key, value));
				mDictionary.Add(key, linkedListNode);
			}
		}
	}

	public int Count => mLinkedList.Count;

	public bool IsReadOnly
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	public OrderedDictionary()
	{
		mDictionary = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>();
		mLinkedList = new LinkedList<KeyValuePair<TKey, TValue>>();
		valueCollection = new ValueCollection(this);
		keyCollection = new KeyCollection(this);
	}

	public OrderedDictionary(int capacity)
	{
		mDictionary = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>(capacity);
		mLinkedList = new LinkedList<KeyValuePair<TKey, TValue>>();
		valueCollection = new ValueCollection(this);
		keyCollection = new KeyCollection(this);
	}

	public OrderedDictionary(IEqualityComparer<TKey> comparer)
	{
		mDictionary = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>(comparer);
		mLinkedList = new LinkedList<KeyValuePair<TKey, TValue>>();
		valueCollection = new ValueCollection(this);
		keyCollection = new KeyCollection(this);
	}

	public void Add(TKey key, TValue value)
	{
		LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(new KeyValuePair<TKey, TValue>(key, value));
		mDictionary.Add(key, linkedListNode);
		mLinkedList.AddLast(linkedListNode);
	}

	public bool ContainsKey(TKey key)
	{
		return mDictionary.ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		if (!mDictionary.TryGetValue(key, out var value))
		{
			return false;
		}
		mDictionary.Remove(key);
		mLinkedList.Remove(value);
		return true;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		if (!mDictionary.TryGetValue(key, out var value2))
		{
			value = default(TValue);
			return false;
		}
		value = value2.Value.Value;
		return true;
	}

	public void Clear()
	{
		mDictionary.Clear();
		mLinkedList.Clear();
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return mLinkedList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
	{
		LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(item);
		mDictionary.Add(item.Key, linkedListNode);
		mLinkedList.AddLast(linkedListNode);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		return mDictionary.ContainsKey(item.Key);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		mLinkedList.CopyTo(array, arrayIndex);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		return Remove(item.Key);
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return GetEnumerator();
	}
}
