using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a return value statement.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeMethodReturnStatement : CodeStatement
{
	/// <summary>Gets or sets the return value.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the value to return for the return statement, or <see langword="null" /> if the statement is part of a subroutine.</returns>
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMethodReturnStatement" /> class.</summary>
	public CodeMethodReturnStatement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMethodReturnStatement" /> class using the specified expression.</summary>
	/// <param name="expression">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the return value.</param>
	public CodeMethodReturnStatement(CodeExpression expression)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
