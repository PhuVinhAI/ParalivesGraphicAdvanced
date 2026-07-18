using System.Collections.Generic;

namespace BrightBit.Collections;

public sealed class MaxHeap<T> : Heap<T>
{
	public MaxHeap()
		: this((IComparer<T>)Comparer<T>.Default)
	{
	}

	public MaxHeap(IComparer<T> comparer)
		: base(comparer)
	{
	}

	public MaxHeap(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public MaxHeap(IEnumerable<T> collection, IComparer<T> comparer)
		: base(collection, comparer)
	{
	}

	protected override bool Dominates(T x, T y)
	{
		return base.Comparer.Compare(x, y) > 0;
	}
}
