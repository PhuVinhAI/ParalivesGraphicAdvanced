using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace BrightBit.Collections;

public abstract class Heap<T> : IEnumerable<T>, IEnumerable
{
	private List<T> heap = new List<T>();

	public int Count => heap.Count;

	protected IComparer<T> Comparer { get; set; }

	protected Heap()
		: this((IComparer<T>)Comparer<T>.Default)
	{
	}

	protected Heap(IComparer<T> comparer)
		: this(Enumerable.Empty<T>(), comparer)
	{
	}

	protected Heap(IEnumerable<T> collection)
		: this(collection, (IComparer<T>)Comparer<T>.Default)
	{
	}

	protected Heap(IEnumerable<T> collection, IComparer<T> comparer)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		Comparer = comparer;
		foreach (T item in collection)
		{
			heap.Add(item);
		}
		heap.StableSort();
	}

	protected abstract bool Dominates(T x, T y);

	public bool IsEmpty()
	{
		return Count == 0;
	}

	public void Add(T item)
	{
		heap.Add(item);
		BubbleUp(Count - 1);
	}

	public T First()
	{
		if (IsEmpty())
		{
			throw new InvalidOperationException("The Heap instance is empty!");
		}
		return heap[0];
	}

	public T ExtractFirst()
	{
		T result = First();
		heap.Swap(0, Count - 1);
		heap.RemoveAt(Count - 1);
		BubbleDown(0);
		return result;
	}

	public void Clear()
	{
		heap.Clear();
	}

	private void BubbleUp(int i)
	{
		if (i != 0 && !Dominates(heap[Parent(i)], heap[i]))
		{
			heap.Swap(i, Parent(i));
			BubbleUp(Parent(i));
		}
	}

	private void BubbleDown(int i)
	{
		int num = Dominating(i);
		if (num != i)
		{
			heap.Swap(i, num);
			BubbleDown(num);
		}
	}

	private int Dominating(int i)
	{
		int indexOfDominating = i;
		indexOfDominating = GetDominating(LeftChild(i), indexOfDominating);
		return GetDominating(RightChild(i), indexOfDominating);
	}

	private int GetDominating(int indexToCheck, int indexOfDominating)
	{
		if (indexToCheck < Count && Dominates(heap[indexToCheck], heap[indexOfDominating]))
		{
			return indexToCheck;
		}
		return indexOfDominating;
	}

	private static int LeftChild(int i)
	{
		return RightChild(i) - 1;
	}

	private static int RightChild(int i)
	{
		return (i + 1) * 2;
	}

	private static int Parent(int i)
	{
		return (i + 1) / 2 - 1;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return heap.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
