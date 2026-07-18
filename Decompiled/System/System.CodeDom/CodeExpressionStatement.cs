using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a statement that consists of a single expression.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeExpressionStatement : CodeStatement
{
	/// <summary>Gets or sets the expression for the statement.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression for the statement.</returns>
	public CodeExpression Expression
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionStatement" /> class.</summary>
	public CodeExpressionStatement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionStatement" /> class by using the specified expression.</summary>
	/// <param name="expression">A <see cref="T:System.CodeDom.CodeExpression" /> for the statement.</param>
	public CodeExpressionStatement(CodeExpression expression)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
