using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a reference to a local variable.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeVariableReferenceExpression : CodeExpression
{
	/// <summary>Gets or sets the name of the local variable to reference.</summary>
	/// <returns>The name of the local variable to reference.</returns>
	public string VariableName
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableReferenceExpression" /> class.</summary>
	public CodeVariableReferenceExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableReferenceExpression" /> class using the specified local variable name.</summary>
	/// <param name="variableName">The name of the local variable to reference.</param>
	public CodeVariableReferenceExpression(string variableName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
