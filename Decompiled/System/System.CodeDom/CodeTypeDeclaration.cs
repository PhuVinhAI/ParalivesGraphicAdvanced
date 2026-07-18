using System.Reflection;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a type declaration for a class, structure, interface, or enumeration.</summary>
public class CodeTypeDeclaration
{
	/// <summary>Gets the base types of the type.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> object that indicates the base types of the type.</returns>
	public CodeTypeReferenceCollection BaseTypes
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a value indicating whether the type is a class or reference type.</summary>
	/// <returns>
	///   <see langword="true" /> if the type is a class or reference type; otherwise, <see langword="false" />.</returns>
	public bool IsClass
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value indicating whether the type is an enumeration.</summary>
	/// <returns>
	///   <see langword="true" /> if the type is an enumeration; otherwise, <see langword="false" />.</returns>
	public bool IsEnum
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value indicating whether the type is an interface.</summary>
	/// <returns>
	///   <see langword="true" /> if the type is an interface; otherwise, <see langword="false" />.</returns>
	public bool IsInterface
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value indicating whether the type declaration is complete or partial.</summary>
	/// <returns>
	///   <see langword="true" /> if the class or structure declaration is a partial representation of the implementation; <see langword="false" /> if the declaration is a complete implementation of the class or structure. The default is <see langword="false" />.</returns>
	public bool IsPartial
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value indicating whether the type is a value type (struct).</summary>
	/// <returns>
	///   <see langword="true" /> if the type is a value type; otherwise, <see langword="false" />.</returns>
	public bool IsStruct
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the collection of class members for the represented type.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeTypeMemberCollection" /> object that indicates the class members.</returns>
	public CodeTypeMemberCollection Members
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the attributes of the type.</summary>
	/// <returns>A <see cref="T:System.Reflection.TypeAttributes" /> object that indicates the attributes of the type.</returns>
	public TypeAttributes TypeAttributes
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(TypeAttributes);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the type parameters for the type declaration.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeTypeParameterCollection" /> that contains the type parameters for the type declaration.</returns>
	public CodeTypeParameterCollection TypeParameters
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Occurs when the <see cref="P:System.CodeDom.CodeTypeDeclaration.BaseTypes" /> collection is accessed for the first time.</summary>
	public event EventHandler PopulateBaseTypes
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Occurs when the <see cref="P:System.CodeDom.CodeTypeDeclaration.Members" /> collection is accessed for the first time.</summary>
	public event EventHandler PopulateMembers
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDeclaration" /> class.</summary>
	public CodeTypeDeclaration()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDeclaration" /> class with the specified name.</summary>
	/// <param name="name">The name for the new type.</param>
	public CodeTypeDeclaration(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
