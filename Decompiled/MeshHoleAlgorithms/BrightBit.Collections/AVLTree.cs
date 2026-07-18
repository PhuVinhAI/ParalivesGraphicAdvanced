using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace BrightBit.Collections;

public class AVLTree<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	public delegate void VisitHandler(AVLNode<T> n);

	private class AVLNodeEnumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private AVLTree<T> container;

		private AVLNode<T> currentPosition;

		private bool isReset = true;

		object IEnumerator.Current => Current;

		public T Current
		{
			get
			{
				try
				{
					return currentPosition.Value;
				}
				catch (IndexOutOfRangeException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		public AVLNodeEnumerator(AVLTree<T> container)
		{
			this.container = container;
			Reset();
		}

		public bool MoveNext()
		{
			if (!isReset && currentPosition == null)
			{
				return false;
			}
			if (isReset)
			{
				currentPosition = ((container.root != null) ? container.root.GetFarLeft() : null);
			}
			else
			{
				currentPosition = currentPosition.GetSuccessor();
			}
			isReset = false;
			return currentPosition != null;
		}

		void IDisposable.Dispose()
		{
		}

		public void Reset()
		{
			isReset = true;
		}
	}

	private AVLNode<T> root;

	protected IComparer<T> Comparer { get; set; }

	public bool IsReadOnly => false;

	public int Count
	{
		get
		{
			int result = 0;
			Traverse(delegate
			{
				int num = result + 1;
				result = num;
			});
			return result;
		}
	}

	public AVLTree()
		: this((IComparer<T>)Comparer<T>.Default)
	{
	}

	public AVLTree(IComparer<T> comparer)
		: this(Enumerable.Empty<T>(), comparer)
	{
	}

	public AVLTree(IEnumerable<T> collection)
		: this(collection, (IComparer<T>)Comparer<T>.Default)
	{
	}

	public AVLTree(IEnumerable<T> collection, IComparer<T> comparer)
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
		if (collection == null)
		{
			return;
		}
		foreach (T item in collection)
		{
			Add(item);
		}
	}

	public void Add(T value)
	{
		Insert(value);
	}

	public AVLNode<T> Insert(T value)
	{
		AVLNode<T> result = null;
		root = Add(root, value, out result);
		return result;
	}

	public bool Remove(T value)
	{
		bool wasFound = false;
		root = Remove(root, value, ref wasFound);
		return wasFound;
	}

	public bool RemoveAt(AVLNode<T> node)
	{
		if (node == null)
		{
			return false;
		}
		if (node.Left == null || node.Right == null)
		{
			AVLNode<T> parent = node.Parent;
			bool flag = parent != null && parent.Left == node;
			AVLNode<T> aVLNode = ((node.Left != null) ? node.Left : node.Right);
			if (parent != null && flag)
			{
				parent.Left = aVLNode;
			}
			else if (parent != null)
			{
				parent.Right = aVLNode;
			}
			if (aVLNode != null)
			{
				aVLNode.Parent = parent;
			}
			if (aVLNode == null)
			{
				aVLNode = parent;
			}
			if (aVLNode == null)
			{
				root = null;
			}
			while (aVLNode != null)
			{
				BalanceBasedOnBalance(aVLNode);
				if (aVLNode.Parent == null)
				{
					root = aVLNode;
				}
				aVLNode = aVLNode.Parent;
			}
			return true;
		}
		AVLNode<T> farLeft = node.Right.GetFarLeft();
		Swap(node, farLeft);
		return RemoveAt(node);
	}

	private void Swap(AVLNode<T> a, AVLNode<T> b)
	{
		if (a != null && b != null)
		{
			bool flag = a.Parent != null && a.Parent.Left == a;
			bool flag2 = b.Parent != null && b.Parent.Left == b;
			AVLNode<T> left = a.Left;
			AVLNode<T> right = a.Right;
			AVLNode<T> parent = a.Parent;
			int height = a.Height;
			a.Left = b.Left;
			a.Right = b.Right;
			a.Parent = b.Parent;
			a.Height = b.Height;
			b.Left = left;
			b.Right = right;
			b.Parent = parent;
			b.Height = height;
			if (b.Left == b)
			{
				b.Left = a;
			}
			else if (b.Right == b)
			{
				b.Right = a;
			}
			else if (b.Parent == b)
			{
				b.Parent = a;
			}
			if (a.Left == a)
			{
				a.Left = b;
			}
			else if (a.Right == a)
			{
				a.Right = b;
			}
			else if (a.Parent == a)
			{
				a.Parent = b;
			}
			if (a.Left != null)
			{
				a.Left.Parent = a;
			}
			if (a.Right != null)
			{
				a.Right.Parent = a;
			}
			if (b.Left != null)
			{
				b.Left.Parent = b;
			}
			if (b.Right != null)
			{
				b.Right.Parent = b;
			}
			if (a.Parent != null && flag2)
			{
				a.Parent.Left = a;
			}
			else if (a.Parent != null)
			{
				a.Parent.Right = a;
			}
			if (b.Parent != null && flag)
			{
				b.Parent.Left = b;
			}
			else if (b.Parent != null)
			{
				b.Parent.Right = b;
			}
		}
	}

	public T GetMin()
	{
		AVLNode<T> minNode = GetMinNode();
		if (minNode == null)
		{
			return default(T);
		}
		return minNode.Value;
	}

	public AVLNode<T> GetMinNode()
	{
		if (root == null)
		{
			return null;
		}
		return root.GetFarLeft();
	}

	public bool GetMax(out T value)
	{
		if (root != null)
		{
			value = root.GetFarRight().Value;
			return true;
		}
		value = default(T);
		return false;
	}

	public void Traverse(VisitHandler visitor)
	{
		if (root != null && visitor != null)
		{
			InOrder(root, visitor);
		}
	}

	public override string ToString()
	{
		string text = "";
		List<List<AVLNode<T>>> list = new List<List<AVLNode<T>>>();
		list.Add(new List<AVLNode<T>> { root });
		while (list.Count > 0)
		{
			List<AVLNode<T>> list2 = list[list.Count - 1];
			if (list2.Count == 0)
			{
				list.RemoveAt(list.Count - 1);
				continue;
			}
			AVLNode<T> aVLNode = list2[0];
			list2.RemoveAt(0);
			string text2 = "";
			for (int i = 0; i < list.Count - 1; i++)
			{
				text2 += ((list[i].Count > 0) ? "|  " : "   ");
			}
			string text3 = " ";
			if (aVLNode.Parent != null)
			{
				text3 = ((aVLNode.Parent.Left == aVLNode) ? "L" : "R");
			}
			text = text + text2 + "+-" + text3 + " " + aVLNode.Value?.ToString() + "\n";
			List<AVLNode<T>> list3 = new List<AVLNode<T>>();
			if (aVLNode.Left != null)
			{
				list3.Add(aVLNode.Left);
			}
			if (aVLNode.Right != null)
			{
				list3.Add(aVLNode.Right);
			}
			if (list3.Count > 0)
			{
				list.Add(list3);
			}
		}
		return text;
	}

	private void InOrder(AVLNode<T> node, VisitHandler visitor)
	{
		if (node.Left != null)
		{
			InOrder(node.Left, visitor);
		}
		visitor(node);
		if (node.Right != null)
		{
			InOrder(node.Right, visitor);
		}
	}

	private void PreOrder(AVLNode<T> node, VisitHandler visitor)
	{
		visitor(node);
		if (node.Left != null)
		{
			PreOrder(node.Left, visitor);
		}
		if (node.Right != null)
		{
			PreOrder(node.Right, visitor);
		}
	}

	private void PostOrder(AVLNode<T> node, VisitHandler visitor)
	{
		if (node.Left != null)
		{
			PreOrder(node.Left, visitor);
		}
		if (node.Right != null)
		{
			PreOrder(node.Right, visitor);
		}
		visitor(node);
	}

	public bool Contains(T arg)
	{
		return Find(arg) != null;
	}

	public void Clear()
	{
		root = null;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		IEnumerator<T> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			array[arrayIndex++] = enumerator.Current;
		}
	}

	private static int DetermineHeight(AVLNode<T> node)
	{
		return node?.Height ?? 0;
	}

	private static int CalculateBalance(AVLNode<T> node)
	{
		if (node == null)
		{
			return 0;
		}
		return DetermineHeight(node.Left) - DetermineHeight(node.Right);
	}

	private AVLNode<T> BalanceBasedOnBalance(AVLNode<T> node)
	{
		if (node == null)
		{
			return null;
		}
		node.Height = Math.Max(DetermineHeight(node.Left), DetermineHeight(node.Right)) + 1;
		int num = CalculateBalance(node);
		if (num > 1 && CalculateBalance(node.Left) >= 0)
		{
			return RotateRight(node);
		}
		if (num < -1 && CalculateBalance(node.Right) <= 0)
		{
			return RotateLeft(node);
		}
		if (num > 1 && CalculateBalance(node.Left) < 0)
		{
			node.Left = RotateLeft(node.Left);
			return RotateRight(node);
		}
		if (num < -1 && CalculateBalance(node.Right) > 0)
		{
			node.Right = RotateRight(node.Right);
			return RotateLeft(node);
		}
		return node;
	}

	private AVLNode<T> BalanceBasedOnValue(AVLNode<T> node, T value)
	{
		node.Height = Math.Max(DetermineHeight(node.Left), DetermineHeight(node.Right)) + 1;
		int num = CalculateBalance(node);
		if (num > 1 && Comparer.Compare(value, node.Left.Value) <= 0)
		{
			return RotateRight(node);
		}
		if (num < -1 && Comparer.Compare(value, node.Right.Value) >= 0)
		{
			return RotateLeft(node);
		}
		if (num > 1 && Comparer.Compare(value, node.Left.Value) > 0)
		{
			node.Left = RotateLeft(node.Left);
			return RotateRight(node);
		}
		if (num < -1 && Comparer.Compare(value, node.Right.Value) < 0)
		{
			node.Right = RotateRight(node.Right);
			return RotateLeft(node);
		}
		return node;
	}

	private void UpdateHeight(AVLNode<T> node, AVLNode<T> parent)
	{
		if (node != parent)
		{
			node.Height = Math.Max(DetermineHeight(node.Left), DetermineHeight(node.Right)) + 1;
			UpdateHeight(node.Parent, parent);
		}
	}

	private AVLNode<T> Add(AVLNode<T> node, T value, out AVLNode<T> result)
	{
		if (node == null)
		{
			result = new AVLNode<T>(value);
			return result;
		}
		if (Comparer.Compare(value, node.Value) < 0)
		{
			node.Left = Add(node.Left, value, out result);
			node.Left.Parent = node;
		}
		else
		{
			node.Right = Add(node.Right, value, out result);
			node.Right.Parent = node;
		}
		return BalanceBasedOnValue(node, value);
	}

	private AVLNode<T> Remove(AVLNode<T> node, T value, ref bool wasFound)
	{
		if (node == null)
		{
			return null;
		}
		if (Comparer.Compare(value, node.Value) < 0)
		{
			node.Left = Remove(node.Left, value, ref wasFound);
		}
		else if (Comparer.Compare(value, node.Value) > 0)
		{
			node.Right = Remove(node.Right, value, ref wasFound);
		}
		else if (node.Left == null || node.Right == null)
		{
			AVLNode<T> parent = node.Parent;
			node = ((node.Left != null) ? node.Left : node.Right);
			if (node != null)
			{
				node.Parent = parent;
			}
			wasFound = true;
		}
		else
		{
			AVLNode<T> farLeft = node.Right.GetFarLeft();
			node.Value = farLeft.Value;
			node.Right = Remove(node.Right, farLeft.Value, ref wasFound);
		}
		return BalanceBasedOnBalance(node);
	}

	private AVLNode<T> Find(T value)
	{
		AVLNode<T> aVLNode = root;
		while (aVLNode != null)
		{
			if (Comparer.Compare(value, aVLNode.Value) < 0)
			{
				aVLNode = aVLNode.Left;
				continue;
			}
			if (Comparer.Compare(value, aVLNode.Value) > 0)
			{
				aVLNode = aVLNode.Right;
				continue;
			}
			return aVLNode;
		}
		return null;
	}

	private static AVLNode<T> RotateLeft(AVLNode<T> node)
	{
		AVLNode<T> right = node.Right;
		AVLNode<T> aVLNode = (node.Right = right.Left);
		AVLNode<T> parent = node.Parent;
		if (aVLNode != null)
		{
			aVLNode.Parent = node;
		}
		right.Left = node;
		node.Parent = right;
		if (parent != null)
		{
			if (parent.Left == node)
			{
				parent.Left = right;
			}
			else
			{
				parent.Right = right;
			}
		}
		right.Parent = parent;
		node.Height = Math.Max(DetermineHeight(node.Left), DetermineHeight(node.Right)) + 1;
		right.Height = Math.Max(DetermineHeight(right.Left), DetermineHeight(right.Right)) + 1;
		return right;
	}

	private static AVLNode<T> RotateRight(AVLNode<T> node)
	{
		AVLNode<T> left = node.Left;
		AVLNode<T> right = left.Right;
		AVLNode<T> parent = node.Parent;
		node.Left = right;
		node.Parent = left;
		left.Parent = parent;
		left.Right = node;
		if (right != null)
		{
			right.Parent = node;
		}
		if (parent != null)
		{
			if (parent.Left == node)
			{
				parent.Left = left;
			}
			else
			{
				parent.Right = left;
			}
		}
		node.Height = Math.Max(DetermineHeight(node.Left), DetermineHeight(node.Right)) + 1;
		left.Height = Math.Max(DetermineHeight(left.Left), DetermineHeight(left.Right)) + 1;
		return left;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return new AVLNodeEnumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
