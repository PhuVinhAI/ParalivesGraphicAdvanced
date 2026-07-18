using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a literal expression.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeSnippetExpression : CodeExpression
{
	/// <summary>Gets or sets the literal string of code.</summary>
	/// <returns>The literal string.</returns>
	public string Value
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetExpression" /> class.</summary>
	public CodeSnippetExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetExpression" /> class using the specified literal expression.</summary>
	/// <param name="value">The literal expression to represent.</param>
	public CodeSnippetExpression(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
