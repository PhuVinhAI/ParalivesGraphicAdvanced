using System.Configuration;
using Unity;

namespace System.Net.Configuration;

/// <summary>Represents information used to configure Web proxy scripts. This class cannot be inherited.</summary>
public sealed class WebProxyScriptElement : ConfigurationElement
{
	/// <summary>Gets or sets the Web proxy script download timeout using the format hours:minutes:seconds.</summary>
	/// <returns>A <see cref="T:System.TimeSpan" /> object that contains the timeout value. The default download timeout is one minute.</returns>
	public TimeSpan DownloadTimeout
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(TimeSpan);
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

	/// <summary>Initializes an instance of the <see cref="T:System.Net.Configuration.WebProxyScriptElement" /> class.</summary>
	public WebProxyScriptElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void PostDeserialize()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
