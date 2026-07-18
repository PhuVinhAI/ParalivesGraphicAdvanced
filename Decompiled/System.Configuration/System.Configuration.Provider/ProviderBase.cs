using System.Collections.Specialized;
using Unity;

namespace System.Configuration.Provider;

/// <summary>Provides a base implementation for the extensible provider model.</summary>
public abstract class ProviderBase
{
	/// <summary>Gets a brief, friendly description suitable for display in administrative tools or other user interfaces (UIs).</summary>
	/// <returns>A brief, friendly description suitable for display in administrative tools or other UIs.</returns>
	public virtual string Description
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the friendly name used to refer to the provider during configuration.</summary>
	/// <returns>The friendly name used to refer to the provider during configuration.</returns>
	public virtual string Name
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Provider.ProviderBase" /> class.</summary>
	protected ProviderBase()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes the configuration builder.</summary>
	/// <param name="name">The friendly name of the provider.</param>
	/// <param name="config">A collection of the name/value pairs representing the provider-specific attributes specified in the configuration for this provider.</param>
	/// <exception cref="T:System.ArgumentNullException">The name of the provider is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">The name of the provider has a length of zero.</exception>
	/// <exception cref="T:System.InvalidOperationException">An attempt is made to call <see cref="M:System.Configuration.Provider.ProviderBase.Initialize(System.String,System.Collections.Specialized.NameValueCollection)" /> on a provider after the provider has already been initialized.</exception>
	public virtual void Initialize(string name, NameValueCollection config)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
