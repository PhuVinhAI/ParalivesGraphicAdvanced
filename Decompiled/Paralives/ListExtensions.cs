using System.Collections.Generic;
using UnityEngine;

public static class ListExtensions
{
	public static void AddUnique<T>(this List<T> list, T item)
	{
		if (!list.Contains(item))
		{
			list.Add(item);
		}
	}

	public static void AddRangeUnique<T>(this List<T> list, List<T> items)
	{
		foreach (T item in items)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
	}

	public static void AddRangeUnique<T>(this List<T> list, T[] items)
	{
		foreach (T item in items)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
	}

	public static void Shuffle<T>(this IList<T> list)
	{
		int num = list.Count;
		while (num > 1)
		{
			num--;
			int index = Random.Range(0, num + 1);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}

	public static void Shuffle<T>(this IList<T> list, int startIndex)
	{
		for (int i = startIndex; i < list.Count - 1; i++)
		{
			int index = Random.Range(i, list.Count);
			T value = list[index];
			list[index] = list[i];
			list[i] = value;
		}
	}
}
