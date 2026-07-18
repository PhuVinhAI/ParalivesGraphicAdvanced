using Unity;

namespace System.Configuration;

/// <summary>Represents a simplified configuration element used for updating elements in the configuration. This class cannot be inherited.</summary>
public sealed class SettingElement : ConfigurationElement
{
	/// <summary>Gets or sets the name of the <see cref="T:System.Configuration.SettingElement" /> object.</summary>
	/// <returns>The name of the <see cref="T:System.Configuration.SettingElement" /> object.</returns>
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

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the serialization mechanism used to persist the values of the <see cref="T:System.Configuration.SettingElement" /> object.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsSerializeAs" /> object.</returns>
	public SettingsSerializeAs SerializeAs
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(SettingsSerializeAs);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the value of a <see cref="T:System.Configuration.SettingElement" /> object by using a <see cref="T:System.Configuration.SettingValueElement" /> object.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingValueElement" /> object containing the value of the <see cref="T:System.Configuration.SettingElement" /> object.</returns>
	public SettingValueElement Value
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingElement" /> class.</summary>
	public SettingElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingElement" /> class based on supplied parameters.</summary>
	/// <param name="name">The name of the <see cref="T:System.Configuration.SettingElement" /> object.</param>
	/// <param name="serializeAs">A <see cref="T:System.Configuration.SettingsSerializeAs" /> object. This object is an enumeration used as the serialization scheme to store configuration settings.</param>
	public SettingElement(string name, SettingsSerializeAs serializeAs)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
