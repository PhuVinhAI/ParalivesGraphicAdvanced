using System;
using System.Collections.Generic;

namespace TriLibCore.Utils;

public static class SortUtils
{
	public static void BubbleSort<T>(IList<T> list, Comparison<T> comparison)
	{
		int num = list.Count;
		bool flag;
		do
		{
			flag = false;
			num--;
			for (int i = 0; i < num; i++)
			{
				if (comparison(list[i], list[i + 1]) > 0)
				{
					T value = list[i + 1];
					list[i + 1] = list[i];
					list[i] = value;
					flag = true;
				}
			}
		}
		while (flag);
	}
}
