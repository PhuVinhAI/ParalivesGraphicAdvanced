using Unity;

namespace System.Configuration;

/// <summary>Provides the configuration setting for International Domain Name (IDN) processing in the <see cref="T:System.Uri" /> class.</summary>
public sealed class IdnElement : ConfigurationElement
{
	/// <summary>Gets or sets the value of the <see cref="T:System.Configuration.IdnElement" /> configuration setting.</summary>
	/// <returns>A <see cref="T:System.UriIdnScope" /> that contains the current configuration setting for IDN processing.</returns>
	public UriIdnScope Enabled
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(UriIdnScope);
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IdnElement" /> class.</summary>
	public IdnElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
