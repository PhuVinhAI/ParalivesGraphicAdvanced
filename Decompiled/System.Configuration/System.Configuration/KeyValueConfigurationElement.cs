using Unity;

namespace System.Configuration;

/// <summary>Represents a configuration element that contains a key/value pair.</summary>
public class KeyValueConfigurationElement : ConfigurationElement
{
	/// <summary>Gets the key of the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object.</summary>
	/// <returns>The key of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</returns>
	public string Key
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the collection of properties.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> of properties for the element.</returns>
	protected internal override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the value of the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object.</summary>
	/// <returns>The value of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</returns>
	public string Value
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> class based on the supplied parameters.</summary>
	/// <param name="key">The key of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</param>
	/// <param name="value">The value of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</param>
	public KeyValueConfigurationElement(string key, string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object to its initial state.</summary>
	protected internal override void Init()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
