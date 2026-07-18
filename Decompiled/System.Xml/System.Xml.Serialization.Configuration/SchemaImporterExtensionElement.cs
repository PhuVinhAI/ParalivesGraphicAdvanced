using System.Configuration;
using Unity;

namespace System.Xml.Serialization.Configuration;

/// <summary>Handles the configuration for the <see cref="T:System.Xml.Serialization.XmlSchemaImporter" /> class. This class cannot be inherited.</summary>
public sealed class SchemaImporterExtensionElement : ConfigurationElement
{
	/// <summary>Gets or sets the name of the extension.</summary>
	/// <returns>The name of the extension.</returns>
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

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the type of the extension.</summary>
	/// <returns>A type of the extension.</returns>
	public Type Type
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class.</summary>
	public SchemaImporterExtensionElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class and specifies the name and type of the extension.</summary>
	/// <param name="name">The name of the new extension. The name must be unique.</param>
	/// <param name="type">The type of the new extension, specified as a string.</param>
	public SchemaImporterExtensionElement(string name, string type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class using the specified name and type.</summary>
	/// <param name="name">The name of the new extension. The name must be unique.</param>
	/// <param name="type">The <see cref="T:System.Type" /> of the new extension.</param>
	public SchemaImporterExtensionElement(string name, Type type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
