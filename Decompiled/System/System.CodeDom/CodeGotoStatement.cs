using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a <see langword="goto" /> statement.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeGotoStatement : CodeStatement
{
	/// <summary>Gets or sets the name of the label at which to continue program execution.</summary>
	/// <returns>A string that indicates the name of the label at which to continue program execution.</returns>
	/// <exception cref="T:System.ArgumentNullException">The label cannot be set because <paramref name="value" /> is <see langword="null" /> or an empty string.</exception>
	public string Label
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeGotoStatement" /> class.</summary>
	public CodeGotoStatement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeGotoStatement" /> class using the specified label name.</summary>
	/// <param name="label">The name of the label at which to continue program execution.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="Label" /> is <see langword="null" />.</exception>
	public CodeGotoStatement(string label)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
