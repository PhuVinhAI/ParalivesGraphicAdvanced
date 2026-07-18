using System;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectPoolDictionary<T> where T : Component
{
	public Dictionary<ulong, GameObjectPool<T>> Pools = new Dictionary<ulong, GameObjectPool<T>>();

	private readonly Func<ulong, int, T> _instantiator;

	private readonly Action<T> _onAddToPool;

	private readonly int _initialSizePerPool;

	public GameObjectPoolDictionary(Func<ulong, int, T> instantiator, Action<T> onAddToPool = null, int initialSizePerPool = 0)
	{
		_instantiator = instantiator;
		_onAddToPool = onAddToPool;
		_initialSizePerPool = initialSizePerPool;
	}

	public (T Value, bool FromPool) PopWithInfo(ulong key)
	{
		if (!Pools.ContainsKey(key))
		{
			Pools[key] = new GameObjectPool<T>((int i) => _instantiator(key, i), _onAddToPool, _initialSizePerPool);
		}
		return Pools[key].PopWithInfo();
	}

	public T Pop(ulong key)
	{
		if (!Pools.ContainsKey(key))
		{
			Pools[key] = new GameObjectPool<T>((int i) => _instantiator(key, i), _onAddToPool, _initialSizePerPool);
		}
		return Pools[key].Pop();
	}

	public void AddToPool(ulong key, T objectToAdd)
	{
		if (Pools.ContainsKey(key))
		{
			Pools[key].AddToPool(objectToAdd);
		}
	}

	public int GetPoolCount(ulong key)
	{
		if (!Pools.ContainsKey(key))
		{
			return 0;
		}
		return Pools[key].ObjectInPoolCount;
	}

	public int GetTotalObjectInPoolCount()
	{
		int num = 0;
		foreach (GameObjectPool<T> value in Pools.Values)
		{
			num += value.ObjectInPoolCount;
		}
		return num;
	}

	public void FillTo(ulong key, int targetCount)
	{
		if (!Pools.ContainsKey(key))
		{
			Pools[key] = new GameObjectPool<T>((int i) => _instantiator(key, i), _onAddToPool, _initialSizePerPool);
		}
		Pools[key].FillTo(targetCount);
	}

	public IEnumerable<ulong> GetAllKeys()
	{
		return Pools.Keys;
	}

	public void DestroyAndClearAllPools()
	{
		foreach (GameObjectPool<T> value in Pools.Values)
		{
			value.DestroyAndClear();
		}
	}
}
