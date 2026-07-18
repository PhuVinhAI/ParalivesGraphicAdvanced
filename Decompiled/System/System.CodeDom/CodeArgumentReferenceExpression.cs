using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a reference to the value of an argument passed to a method.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeArgumentReferenceExpression : CodeExpression
{
	/// <summary>Gets or sets the name of the parameter this expression references.</summary>
	/// <returns>The name of the parameter to reference.</returns>
	public string ParameterName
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArgumentReferenceExpression" /> class.</summary>
	public CodeArgumentReferenceExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArgumentReferenceExpression" /> class using the specified parameter name.</summary>
	/// <param name="parameterName">The name of the parameter to reference.</param>
	public CodeArgumentReferenceExpression(string parameterName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
