using System.Configuration;
using System.Xml;
using Unity;

namespace System.Data.Common;

/// <summary>This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
public class DbProviderFactoriesConfigurationHandler : IConfigurationSectionHandler
{
	/// <summary>This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	public DbProviderFactoriesConfigurationHandler()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	/// <param name="parent">This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</param>
	/// <param name="configContext">This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</param>
	/// <param name="section">This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</param>
	/// <returns>This type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</returns>
	public virtual object Create(object parent, object configContext, XmlNode section)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
