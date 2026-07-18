using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TriLibCore.General;

public class ConcurrentDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly object _padlock = new object();

	private readonly Dictionary<TKey, TValue> _dictionary = new Dictionary<TKey, TValue>();

	public TValue this[TKey key]
	{
		get
		{
			lock (_padlock)
			{
				return _dictionary[key];
			}
		}
		set
		{
			lock (_padlock)
			{
				_dictionary[key] = value;
			}
		}
	}

	public Dictionary<TKey, TValue>.ValueCollection Values
	{
		get
		{
			lock (_padlock)
			{
				return _dictionary.Values;
			}
		}
	}

	public Dictionary<TKey, TValue>.KeyCollection Keys
	{
		get
		{
			lock (_padlock)
			{
				return _dictionary.Keys;
			}
		}
	}

	public int Count
	{
		get
		{
			lock (_padlock)
			{
				return _dictionary.Count;
			}
		}
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		lock (_padlock)
		{
			return _dictionary.TryGetValue(key, out value);
		}
	}

	public bool TryAdd(TKey key, TValue value)
	{
		lock (_padlock)
		{
			if (!_dictionary.ContainsKey(key))
			{
				_dictionary.Add(key, value);
				return true;
			}
			return false;
		}
	}

	public bool TryRemove(TKey key)
	{
		lock (_padlock)
		{
			return _dictionary.Remove(key);
		}
	}

	public void Add(TKey key, TValue val)
	{
		lock (_padlock)
		{
			_dictionary.Add(key, val);
		}
	}

	public bool ContainsKey(TKey id)
	{
		lock (_padlock)
		{
			return _dictionary.ContainsKey(id);
		}
	}

	public List<KeyValuePair<TKey, TValue>> OrderBy(Func<KeyValuePair<TKey, TValue>, TKey> func)
	{
		lock (_padlock)
		{
			return _dictionary.OrderBy(func).ToList();
		}
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		lock (_padlock)
		{
			return _dictionary.GetEnumerator();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		lock (_padlock)
		{
			return _dictionary.GetEnumerator();
		}
	}
}
