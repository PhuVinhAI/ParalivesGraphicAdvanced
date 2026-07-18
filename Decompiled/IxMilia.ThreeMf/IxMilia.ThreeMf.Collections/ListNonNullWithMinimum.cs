using System;

namespace IxMilia.ThreeMf.Collections;

internal class ListNonNullWithMinimum<T> : ListWithPredicates<T>
{
	public ListNonNullWithMinimum(int minimum)
		: base((Func<T, bool>)((T item) => item != null), minimum, false, Array.Empty<T>())
	{
	}
}
