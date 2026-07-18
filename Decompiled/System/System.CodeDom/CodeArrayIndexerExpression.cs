using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a reference to an index of an array.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeArrayIndexerExpression : CodeExpression
{
	/// <summary>Gets or sets the index or indexes of the indexer expression.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the index or indexes of the indexer expression.</returns>
	public CodeExpressionCollection Indices
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the target object of the array indexer.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that represents the array being indexed.</returns>
	public CodeExpression TargetObject
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayIndexerExpression" /> class.</summary>
	public CodeArrayIndexerExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayIndexerExpression" /> class using the specified target object and indexes.</summary>
	/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the array the indexer targets.</param>
	/// <param name="indices">The index or indexes to reference.</param>
	public CodeArrayIndexerExpression(CodeExpression targetObject, CodeExpression[] indices)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
