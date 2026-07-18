using System;
using System.Collections.Generic;

namespace TriLibCore.Extensions;

public static class IListExtensions
{
	public static void TryToDispose<T>(this IList<T> list)
	{
		if (list is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}
}
