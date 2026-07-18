using System.Collections.Generic;

namespace TriLibCore.General;

public class ConcurrentList<T>
{
	private readonly List<T> _list = new List<T>();

	private readonly object _sync = new object();

	public int Count
	{
		get
		{
			lock (_sync)
			{
				return _list.Count;
			}
		}
	}

	public T this[int index]
	{
		get
		{
			lock (_sync)
			{
				return _list[index];
			}
		}
		set
		{
			lock (_sync)
			{
				_list[index] = value;
			}
		}
	}

	public void Add(T value)
	{
		lock (_sync)
		{
			_list.Add(value);
		}
	}

	public bool Remove(T value)
	{
		lock (_sync)
		{
			return _list.Remove(value);
		}
	}

	public bool Contains(T item)
	{
		lock (_sync)
		{
			return _list.Contains(item);
		}
	}
}
