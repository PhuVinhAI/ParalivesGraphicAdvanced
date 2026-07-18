using System.Collections.Generic;

namespace BrightBit.Collections;

public sealed class MinHeap<T> : Heap<T>
{
	public MinHeap()
		: this((IComparer<T>)Comparer<T>.Default)
	{
	}

	public MinHeap(IComparer<T> comparer)
		: base(comparer)
	{
	}

	public MinHeap(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public MinHeap(IEnumerable<T> collection, IComparer<T> comparer)
		: base(collection, comparer)
	{
	}

	protected override bool Dominates(T x, T y)
	{
		return base.Comparer.Compare(x, y) < 0;
	}
}
