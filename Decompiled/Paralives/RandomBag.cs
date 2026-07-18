using System;
using System.Collections;
using System.Collections.Generic;

public class RandomBag<T> : IEnumerable<T>, IEnumerable
{
	private readonly List<T> _items = new List<T>();

	private int currentIndex;

	public int Count => _items.Count;

	public RandomBag(IEnumerable<T> items)
	{
		_items.AddRange(items);
	}

	public RandomBag()
	{
	}

	public T GetNext()
	{
		if (currentIndex >= _items.Count)
		{
			currentIndex = 0;
			_items.Shuffle();
		}
		T result = _items[currentIndex];
		currentIndex++;
		return result;
	}

	public void Reset()
	{
		currentIndex = 0;
		_items.Shuffle();
	}

	public void AddItem(T item)
	{
		_items.Add(item);
		_items.Shuffle();
	}

	public void AddItems(IEnumerable<T> newItems)
	{
		_items.AddRange(newItems);
		_items.Shuffle();
	}

	public void Clear()
	{
		_items.Clear();
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	public static RandomBag<float> GenerateGaussianFloatBag(float mean, float standardDev, float nbValues, Random random)
	{
		List<float> list = new List<float>();
		for (int i = 0; (float)i < nbValues; i++)
		{
			list.Add(random.NextGaussian(mean, standardDev));
		}
		return new RandomBag<float>(list);
	}

	public void Shuffle()
	{
		_items.Shuffle();
	}
}
