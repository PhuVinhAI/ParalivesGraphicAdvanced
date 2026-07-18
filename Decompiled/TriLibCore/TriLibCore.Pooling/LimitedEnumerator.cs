using System;
using System.Collections;
using System.Collections.Generic;

namespace TriLibCore.Pooling;

public class LimitedEnumerator<T> : ICollection<T>, IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator
{
	private int _index;

	private readonly IEnumerator<T> _values;

	public int Count { get; }

	public bool IsReadOnly => false;

	public T Current => _values.Current;

	object IEnumerator.Current => Current;

	public LimitedEnumerator(IEnumerable<T> values, int count)
	{
		_values = values.GetEnumerator();
		Count = count;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return this;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(T item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(T item)
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
		_values.Dispose();
	}

	public bool MoveNext()
	{
		if (_index++ < Count)
		{
			return _values.MoveNext();
		}
		return false;
	}

	public void Reset()
	{
		throw new NotImplementedException();
	}
}
