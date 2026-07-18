using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a labeled statement or a stand-alone label.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeLabeledStatement : CodeStatement
{
	/// <summary>Gets or sets the name of the label.</summary>
	/// <returns>The name of the label.</returns>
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

	/// <summary>Gets or sets the optional associated statement.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeStatement" /> that indicates the statement associated with the label.</returns>
	public CodeStatement Statement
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLabeledStatement" /> class.</summary>
	public CodeLabeledStatement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLabeledStatement" /> class using the specified label name.</summary>
	/// <param name="label">The name of the label.</param>
	public CodeLabeledStatement(string label)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLabeledStatement" /> class using the specified label name and statement.</summary>
	/// <param name="label">The name of the label.</param>
	/// <param name="statement">The <see cref="T:System.CodeDom.CodeStatement" /> to associate with the label.</param>
	public CodeLabeledStatement(string label, CodeStatement statement)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
