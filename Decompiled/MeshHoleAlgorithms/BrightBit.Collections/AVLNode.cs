namespace BrightBit.Collections;

public class AVLNode<T>
{
	public AVLNode<T> Left { get; set; }

	public AVLNode<T> Right { get; set; }

	public AVLNode<T> Parent { get; set; }

	public T Value { get; set; }

	public int Height { get; set; }

	public AVLNode(T value)
	{
		Value = value;
		Parent = null;
		Left = null;
		Right = null;
		Height = 1;
	}

	public AVLNode<T> GetPredecessor()
	{
		if (Left != null)
		{
			return Left.GetFarRight();
		}
		AVLNode<T> aVLNode = this;
		while (aVLNode.Parent != null && aVLNode.Parent.Left == aVLNode)
		{
			aVLNode = aVLNode.Parent;
		}
		return aVLNode.Parent;
	}

	public AVLNode<T> GetSuccessor()
	{
		if (Right != null)
		{
			return Right.GetFarLeft();
		}
		AVLNode<T> aVLNode = this;
		while (aVLNode.Parent != null && aVLNode.Parent.Right == aVLNode)
		{
			aVLNode = aVLNode.Parent;
		}
		return aVLNode.Parent;
	}

	public AVLNode<T> GetFarLeft()
	{
		AVLNode<T> aVLNode = this;
		while (aVLNode.Left != null)
		{
			aVLNode = aVLNode.Left;
		}
		return aVLNode;
	}

	public AVLNode<T> GetFarRight()
	{
		AVLNode<T> aVLNode = this;
		while (aVLNode.Right != null)
		{
			aVLNode = aVLNode.Right;
		}
		return aVLNode;
	}
}
