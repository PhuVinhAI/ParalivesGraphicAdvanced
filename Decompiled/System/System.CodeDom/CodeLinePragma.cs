using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a specific location within a specific file.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeLinePragma
{
	/// <summary>Gets or sets the name of the associated file.</summary>
	/// <returns>The file name of the associated file.</returns>
	public string FileName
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

	/// <summary>Gets or sets the line number of the associated reference.</summary>
	/// <returns>The line number.</returns>
	public int LineNumber
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLinePragma" /> class.</summary>
	public CodeLinePragma()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLinePragma" /> class.</summary>
	/// <param name="fileName">The file name of the associated file.</param>
	/// <param name="lineNumber">The line number to store a reference to.</param>
	public CodeLinePragma(string fileName, int lineNumber)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
