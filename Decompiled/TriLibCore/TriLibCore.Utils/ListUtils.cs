using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Utils;

public static class ListUtils
{
	public static int FixIndexNonGeneric<T>(int index, IList<T> list)
	{
		return Mathf.Clamp(index, 0, list.Count - 1);
	}

	public static T FixIndex<T>(int index, IList<T> list)
	{
		if (list != null && list.Count != 0)
		{
			return list[Mathf.Clamp(index, 0, list.Count - 1)];
		}
		return default(T);
	}
}
