using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a statement using a literal code fragment.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeSnippetStatement : CodeStatement
{
	/// <summary>Gets or sets the literal code fragment statement.</summary>
	/// <returns>The literal code fragment statement.</returns>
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetStatement" /> class.</summary>
	public CodeSnippetStatement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetStatement" /> class using the specified code fragment.</summary>
	/// <param name="value">The literal code fragment of the statement to represent.</param>
	public CodeSnippetStatement(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
