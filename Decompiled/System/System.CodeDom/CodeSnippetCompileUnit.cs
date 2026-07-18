using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a literal code fragment that can be compiled.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeSnippetCompileUnit : CodeCompileUnit
{
	/// <summary>Gets or sets the line and file information about where the code is located in a source code document.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates the position of the code fragment.</returns>
	public CodeLinePragma LinePragma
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

	/// <summary>Gets or sets the literal code fragment to represent.</summary>
	/// <returns>The literal code fragment.</returns>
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetCompileUnit" /> class.</summary>
	public CodeSnippetCompileUnit()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetCompileUnit" /> class.</summary>
	/// <param name="value">The literal code fragment to represent.</param>
	public CodeSnippetCompileUnit(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
