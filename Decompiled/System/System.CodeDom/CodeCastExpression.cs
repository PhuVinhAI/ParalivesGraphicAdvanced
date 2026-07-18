using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents an expression cast to a data type or interface.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeCastExpression : CodeExpression
{
	/// <summary>Gets or sets the expression to cast.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the code to cast.</returns>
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

	/// <summary>Gets or sets the destination type of the cast.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the destination type to cast to.</returns>
	public CodeTypeReference TargetType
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class.</summary>
	public CodeCastExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class using the specified destination type and expression.</summary>
	/// <param name="targetType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the destination type of the cast.</param>
	/// <param name="expression">The <see cref="T:System.CodeDom.CodeExpression" /> to cast.</param>
	public CodeCastExpression(CodeTypeReference targetType, CodeExpression expression)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class using the specified destination type and expression.</summary>
	/// <param name="targetType">The name of the destination type of the cast.</param>
	/// <param name="expression">The <see cref="T:System.CodeDom.CodeExpression" /> to cast.</param>
	public CodeCastExpression(string targetType, CodeExpression expression)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class using the specified destination type and expression.</summary>
	/// <param name="targetType">The destination data type of the cast.</param>
	/// <param name="expression">The <see cref="T:System.CodeDom.CodeExpression" /> to cast.</param>
	public CodeCastExpression(Type targetType, CodeExpression expression)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
