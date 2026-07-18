using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a namespace import directive that indicates a namespace to use.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeNamespaceImport : CodeObject
{
	/// <summary>Gets or sets the line and file the statement occurs on.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates the context of the statement.</returns>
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

	/// <summary>Gets or sets the namespace to import.</summary>
	/// <returns>The name of the namespace to import.</returns>
	public string Namespace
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeNamespaceImport" /> class.</summary>
	public CodeNamespaceImport()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeNamespaceImport" /> class using the specified namespace to import.</summary>
	/// <param name="nameSpace">The name of the namespace to import.</param>
	public CodeNamespaceImport(string nameSpace)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
