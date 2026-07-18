using System.Configuration;
using Unity;

namespace System.Net.Configuration;

/// <summary>Represents the configuration section for connection management. This class cannot be inherited.</summary>
public sealed class ConnectionManagementSection : ConfigurationSection
{
	/// <summary>Gets the collection of connection management objects in the section.</summary>
	/// <returns>A <see cref="T:System.Net.Configuration.ConnectionManagementElementCollection" /> that contains the connection management information for the local computer.</returns>
	public ConnectionManagementElementCollection ConnectionManagement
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ConnectionManagementSection" /> class.</summary>
	public ConnectionManagementSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
