using Unity;

namespace System.Configuration;

/// <summary>Represents a single, named connection string in the connection strings configuration file section.</summary>
public sealed class ConnectionStringSettings : ConfigurationElement
{
	/// <summary>Gets or sets the connection string.</summary>
	/// <returns>The string value assigned to the <see cref="P:System.Configuration.ConnectionStringSettings.ConnectionString" /> property.</returns>
	public string ConnectionString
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

	/// <summary>Gets or sets the <see cref="T:System.Configuration.ConnectionStringSettings" /> name.</summary>
	/// <returns>The string value assigned to the <see cref="P:System.Configuration.ConnectionStringSettings.Name" /> property.</returns>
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

	protected internal override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the provider name property.</summary>
	/// <returns>The <see cref="P:System.Configuration.ConnectionStringSettings.ProviderName" /> property.</returns>
	public string ProviderName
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

	/// <summary>Initializes a new instance of a <see cref="T:System.Configuration.ConnectionStringSettings" /> class.</summary>
	public ConnectionStringSettings()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of a <see cref="T:System.Configuration.ConnectionStringSettings" /> class.</summary>
	/// <param name="name">The name of the connection string.</param>
	/// <param name="connectionString">The connection string.</param>
	public ConnectionStringSettings(string name, string connectionString)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of a <see cref="T:System.Configuration.ConnectionStringSettings" /> object.</summary>
	/// <param name="name">The name of the connection string.</param>
	/// <param name="connectionString">The connection string.</param>
	/// <param name="providerName">The name of the provider to use with the connection string.</param>
	public ConnectionStringSettings(string name, string connectionString, string providerName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
