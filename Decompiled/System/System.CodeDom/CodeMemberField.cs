using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a declaration for a field of a type.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeMemberField : CodeTypeMember
{
	/// <summary>Gets or sets the initialization expression for the field.</summary>
	/// <returns>The initialization expression for the field.</returns>
	public CodeExpression InitExpression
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

	/// <summary>Gets or sets the type of the field.</summary>
	/// <returns>The type of the field.</returns>
	public CodeTypeReference Type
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class.</summary>
	public CodeMemberField()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class using the specified field type and field name.</summary>
	/// <param name="type">An object that indicates the type of the field.</param>
	/// <param name="name">The name of the field.</param>
	public CodeMemberField(CodeTypeReference type, string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class using the specified field type and field name.</summary>
	/// <param name="type">The type of the field.</param>
	/// <param name="name">The name of the field.</param>
	public CodeMemberField(string type, string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class using the specified field type and field name.</summary>
	/// <param name="type">The type of the field.</param>
	/// <param name="name">The name of the field.</param>
	public CodeMemberField(Type type, string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
