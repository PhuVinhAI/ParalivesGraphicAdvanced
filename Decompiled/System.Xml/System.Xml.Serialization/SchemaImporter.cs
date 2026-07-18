using System.Security.Permissions;
using System.Xml.Serialization.Advanced;
using Unity;

namespace System.Xml.Serialization;

/// <summary>Describes a schema importer.</summary>
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class SchemaImporter
{
	/// <summary>Gets a collection of schema importer extensions.</summary>
	/// <returns>A <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElementCollection" /> containing a collection of schema importer extensions.</returns>
	public SchemaImporterExtensionCollection Extensions
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal SchemaImporter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
