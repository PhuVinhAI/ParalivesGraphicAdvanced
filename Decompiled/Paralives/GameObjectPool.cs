using System;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectPool<T> where T : Component
{
	private readonly Stack<T> _pool = new Stack<T>();

	private readonly Func<int, T> _instantiator;

	private readonly Action<T> _onAddToPool;

	private int _count;

	public int ObjectInPoolCount => _pool.Count;

	public GameObjectPool(Func<int, T> instantiator, Action<T> onAddToPool, int initialSize = 10)
	{
		_instantiator = instantiator;
		_onAddToPool = onAddToPool;
		for (int i = 0; i < initialSize; i++)
		{
			CreateObjectAndAddToPool();
		}
	}

	private void CreateObjectAndAddToPool()
	{
		if (_instantiator == null)
		{
			_pool.Push(null);
		}
		else
		{
			_pool.Push(_instantiator(_count++));
		}
	}

	public (T Value, bool FromPool) PopWithInfo()
	{
		if (_pool.Count == 0)
		{
			CreateObjectAndAddToPool();
		}
		return (Value: _pool.Pop(), FromPool: _pool.Count > 0);
	}

	public T Pop()
	{
		if (_pool.Count == 0)
		{
			CreateObjectAndAddToPool();
		}
		return _pool.Pop();
	}

	public void AddToPool(T objectToAdd)
	{
		_onAddToPool(objectToAdd);
		_pool.Push(objectToAdd);
	}

	public void FillTo(int targetCount)
	{
		while (_pool.Count < targetCount)
		{
			CreateObjectAndAddToPool();
		}
	}

	public void DestroyAndClear()
	{
		foreach (T item in _pool)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		_pool.Clear();
	}
}
