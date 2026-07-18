using System.Collections.Generic;
using System.Linq;

public static class LinkedListExtensions
{
	public static void AppendRange<T>(this LinkedList<T> source, IEnumerable<T> items)
	{
		foreach (T item in items)
		{
			source.AddLast(item);
		}
	}

	public static void PrependRange<T>(this LinkedList<T> source, IEnumerable<T> items)
	{
		foreach (T item in items.Reverse())
		{
			source.AddFirst(item);
		}
	}

	public static void ReverseOrder<T>(this LinkedList<T> source)
	{
		LinkedListNode<T> linkedListNode = source.First;
		LinkedListNode<T> linkedListNode2 = linkedListNode.Next;
		while (linkedListNode2 != null)
		{
			LinkedListNode<T> next = linkedListNode2.Next;
			source.AddBefore(linkedListNode, linkedListNode2.Value);
			source.Remove(linkedListNode2);
			linkedListNode = linkedListNode.Previous;
			linkedListNode2 = next;
		}
	}
}
