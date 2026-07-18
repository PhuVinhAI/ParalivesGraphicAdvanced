using System.Configuration.Provider;
using Unity;

namespace System.Configuration;

/// <summary>Maintains a collection of <see cref="T:System.Configuration.ConfigurationBuilder" /> objects by name.</summary>
public class ConfigurationBuilderCollection : ProviderCollection
{
	/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationBuilder" /> object from the <see cref="T:System.Configuration.ConfigurationBuilderCollection" /> that is configured with the provided name.</summary>
	/// <param name="name">A configuration builder name.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationBuilder" /> object that is configured with the provided <paramref name="name" />.</returns>
	public new ConfigurationBuilder this[string name]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationBuilderCollection" /> class.</summary>
	public ConfigurationBuilderCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a <see cref="T:System.Configuration.ConfigurationBuilder" /> object to the <see cref="T:System.Configuration.ConfigurationBuilderCollection" /> object.</summary>
	/// <param name="builder">The <see cref="T:System.Configuration.ConfigurationBuilder" /> object to add to the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="builder" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">The configuration provider in <paramref name="builder" /> must implement the class <see cref="T:System.Configuration.ConfigurationBuilder" />.</exception>
	public override void Add(ProviderBase builder)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
