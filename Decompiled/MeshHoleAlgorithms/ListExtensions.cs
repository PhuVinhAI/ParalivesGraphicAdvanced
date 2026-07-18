using System.Collections.Generic;
using System.Linq;

public static class ListExtensions
{
	public static void Swap<T>(this IList<T> list, int a, int b)
	{
		T value = list[a];
		list[a] = list[b];
		list[b] = value;
	}

	public static void StableSort<T>(this List<T> list)
	{
		IList<T> collection = list.OrderBy((T x) => x).ToList();
		list.Clear();
		list.AddRange(collection);
	}
}
