using System.Configuration;
using System.Xml;
using Unity;

namespace System.Runtime.Serialization.Configuration;

/// <summary>Handles the XML elements used to configure XML serialization by the <see cref="T:System.Runtime.Serialization.DataContractSerializer" />.</summary>
public sealed class ParameterElement : ConfigurationElement
{
	/// <summary>Gets or sets the position of the generic known type.</summary>
	/// <returns>The position of the parameter in the containing generic declared type.</returns>
	public int Index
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

	/// <summary>Gets the collection of parameters.</summary>
	/// <returns>A <see cref="T:System.Runtime.Serialization.Configuration.ParameterElementCollection" /> that contains all parameters.</returns>
	public ParameterElementCollection Parameters
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the type name of the parameter of the generic known type.</summary>
	/// <returns>The type name of the parameter.</returns>
	public string Type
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.Configuration.ParameterElement" /> class.</summary>
	public ParameterElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.Configuration.ParameterElement" /> class with the specified index.</summary>
	/// <param name="index">Specifies a position in the collection of parameters.</param>
	public ParameterElement(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.Configuration.ParameterElement" /> class with the specified type name.</summary>
	/// <param name="typeName">The name of the parameter's type.</param>
	public ParameterElement(string typeName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void PostDeserialize()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void PreSerialize(XmlWriter writer)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
