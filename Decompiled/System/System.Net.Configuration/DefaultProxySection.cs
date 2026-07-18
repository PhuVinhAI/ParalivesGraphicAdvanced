using System.Configuration;
using Unity;

namespace System.Net.Configuration;

/// <summary>Represents the configuration section for Web proxy server usage. This class cannot be inherited.</summary>
public sealed class DefaultProxySection : ConfigurationSection
{
	/// <summary>Gets the collection of resources that are not obtained using the Web proxy server.</summary>
	/// <returns>A <see cref="T:System.Net.Configuration.BypassElementCollection" /> that contains the addresses of resources that bypass the Web proxy server.</returns>
	public BypassElementCollection BypassList
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets whether a Web proxy is used.</summary>
	/// <returns>
	///   <see langword="true" /> if a Web proxy will be used; otherwise, <see langword="false" />.</returns>
	public bool Enabled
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

	/// <summary>Gets the type information for a custom Web proxy implementation.</summary>
	/// <returns>The type information for a custom Web proxy implementation.</returns>
	public ModuleElement Module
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

	/// <summary>Gets the URI that identifies the Web proxy server to use.</summary>
	/// <returns>The URI that identifies the Web proxy server.</returns>
	public ProxyElement Proxy
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets whether default credentials are to be used to access a Web proxy server.</summary>
	/// <returns>
	///   <see langword="true" /> if default credentials are to be used; otherwise, <see langword="false" />.</returns>
	public bool UseDefaultCredentials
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.DefaultProxySection" /> class.</summary>
	public DefaultProxySection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void PostDeserialize()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void Reset(ConfigurationElement parentElement)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
