using System.Configuration;
using Unity;

namespace System.Net.Configuration;

/// <summary>Represents the configuration section for sockets, IPv6, response headers, and service points. This class cannot be inherited.</summary>
public sealed class SettingsSection : ConfigurationSection
{
	/// <summary>Gets the configuration element that controls the settings used by an <see cref="T:System.Net.HttpListener" /> object.</summary>
	/// <returns>An <see cref="T:System.Net.Configuration.HttpListenerElement" /> object.  
	///  The configuration element that controls the settings used by an <see cref="T:System.Net.HttpListener" /> object.</returns>
	public HttpListenerElement HttpListener
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration element that controls the settings used by an <see cref="T:System.Net.HttpWebRequest" /> object.</summary>
	/// <returns>The configuration element that controls the maximum response header length and other settings used by an <see cref="T:System.Net.HttpWebRequest" /> object.</returns>
	public HttpWebRequestElement HttpWebRequest
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration element that enables Internet Protocol version 6 (IPv6).</summary>
	/// <returns>The configuration element that controls the setting used by IPv6.</returns>
	public Ipv6Element Ipv6
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration element that controls whether network performance counters are enabled.</summary>
	/// <returns>The configuration element that controls usage of network performance counters.</returns>
	public PerformanceCountersElement PerformanceCounters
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

	/// <summary>Gets the configuration element that controls settings for connections to remote host computers.</summary>
	/// <returns>The configuration element that controls settings for connections to remote host computers.</returns>
	public ServicePointManagerElement ServicePointManager
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration element that controls settings for sockets.</summary>
	/// <returns>The configuration element that controls settings for sockets.</returns>
	public SocketElement Socket
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration element that controls the execution timeout and download timeout of Web proxy scripts.</summary>
	/// <returns>The configuration element that controls settings for the execution timeout and download timeout used by the Web proxy scripts.</returns>
	public WebProxyScriptElement WebProxyScript
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration element that controls the settings used by an <see cref="T:System.Net.WebUtility" /> object.</summary>
	/// <returns>The configuration element that controls the settings used by a <see cref="T:System.Net.WebUtility" /> object.</returns>
	public WebUtilityElement WebUtility
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ConnectionManagementSection" /> class.</summary>
	public SettingsSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
