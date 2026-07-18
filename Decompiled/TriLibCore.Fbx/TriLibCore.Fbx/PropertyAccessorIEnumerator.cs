using System;
using System.Collections;
using System.Collections.Generic;

namespace TriLibCore.Fbx;

public struct PropertyAccessorIEnumerator<T>(IList<T> list) : IEnumerator<T>, IDisposable, IEnumerator where T : struct
{
	private readonly IList<T> _list = list;

	private int _listIndex = -1;

	public T Current => _list[_listIndex];

	object IEnumerator.Current => Current;

	public void Dispose()
	{
	}

	public bool MoveNext()
	{
		return ++_listIndex < _list.Count;
	}

	public void Reset()
	{
		_listIndex = -1;
	}
}
