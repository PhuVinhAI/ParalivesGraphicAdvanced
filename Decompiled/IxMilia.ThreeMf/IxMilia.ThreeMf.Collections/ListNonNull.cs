using System;

namespace IxMilia.ThreeMf.Collections;

internal class ListNonNull<T> : ListWithPredicates<T>
{
	public ListNonNull()
		: base((Func<T, bool>)((T item) => item != null), 0, Array.Empty<T>())
	{
	}
}
