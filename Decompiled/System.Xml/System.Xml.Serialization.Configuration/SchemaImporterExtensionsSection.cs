using System.Configuration;
using Unity;

namespace System.Xml.Serialization.Configuration;

/// <summary>Handles the configuration for the <see cref="T:System.Xml.Serialization.XmlSchemaImporter" /> class. This class cannot be inherited.</summary>
public sealed class SchemaImporterExtensionsSection : ConfigurationSection
{
	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the object that represents the collection of extensions.</summary>
	/// <returns>A <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElementCollection" /> that contains the objects that represent configuration elements.</returns>
	public SchemaImporterExtensionElementCollection SchemaImporterExtensions
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionsSection" /> class.</summary>
	public SchemaImporterExtensionsSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void InitializeDefault()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
