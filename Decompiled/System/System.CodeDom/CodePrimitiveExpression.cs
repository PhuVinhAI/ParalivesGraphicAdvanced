using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a primitive data type value.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodePrimitiveExpression : CodeExpression
{
	/// <summary>Gets or sets the primitive data type to represent.</summary>
	/// <returns>The primitive data type instance to represent the value of.</returns>
	public object Value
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePrimitiveExpression" /> class.</summary>
	public CodePrimitiveExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePrimitiveExpression" /> class using the specified object.</summary>
	/// <param name="value">The object to represent.</param>
	public CodePrimitiveExpression(object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
