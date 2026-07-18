using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a parameter declaration for a method, property, or constructor.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeParameterDeclarationExpression : CodeExpression
{
	/// <summary>Gets or sets the custom attributes for the parameter declaration.</summary>
	/// <returns>An object that indicates the custom attributes.</returns>
	public CodeAttributeDeclarationCollection CustomAttributes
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

	/// <summary>Gets or sets the direction of the field.</summary>
	/// <returns>An object that indicates the direction of the field.</returns>
	public FieldDirection Direction
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(FieldDirection);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the name of the parameter.</summary>
	/// <returns>The name of the parameter.</returns>
	public string Name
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

	/// <summary>Gets or sets the type of the parameter.</summary>
	/// <returns>The type of the parameter.</returns>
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class.</summary>
	public CodeParameterDeclarationExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class using the specified parameter type and name.</summary>
	/// <param name="type">An object that indicates the type of the parameter to declare.</param>
	/// <param name="name">The name of the parameter to declare.</param>
	public CodeParameterDeclarationExpression(CodeTypeReference type, string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class using the specified parameter type and name.</summary>
	/// <param name="type">The type of the parameter to declare.</param>
	/// <param name="name">The name of the parameter to declare.</param>
	public CodeParameterDeclarationExpression(string type, string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class using the specified parameter type and name.</summary>
	/// <param name="type">The type of the parameter to declare.</param>
	/// <param name="name">The name of the parameter to declare.</param>
	public CodeParameterDeclarationExpression(Type type, string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
