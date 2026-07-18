using System.Configuration;
using System.Xml;
using Unity;

namespace System.Data.Common;

/// <summary>This class can be used by any provider to support a provider-specific configuration section.</summary>
public class DbProviderConfigurationHandler : IConfigurationSectionHandler
{
	/// <summary>This class can be used by any provider to support a provider-specific configuration section.</summary>
	public DbProviderConfigurationHandler()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a new <see cref="T:System.Collections.Specialized.NameValueCollection" /> expression.</summary>
	/// <param name="parent">This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</param>
	/// <param name="configContext">This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</param>
	/// <param name="section">This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</param>
	/// <returns>The new expression.</returns>
	public virtual object Create(object parent, object configContext, XmlNode section)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
