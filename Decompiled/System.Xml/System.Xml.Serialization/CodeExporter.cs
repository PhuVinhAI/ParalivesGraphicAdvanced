using System.CodeDom;
using System.Security.Permissions;
using Unity;

namespace System.Xml.Serialization;

/// <summary>Represents a class that can generate proxy code from an XML representation of a data structure.</summary>
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class CodeExporter
{
	/// <summary>Gets a collection of code attribute metadata that is included when the code is exported.</summary>
	/// <returns>A collection of <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> objects that represent metadata that is included when the code is exported.</returns>
	public CodeAttributeDeclarationCollection IncludeMetadata
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal CodeExporter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
