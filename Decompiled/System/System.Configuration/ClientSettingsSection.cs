using Unity;

namespace System.Configuration;

/// <summary>Represents a group of user-scoped application settings in a configuration file.</summary>
public sealed class ClientSettingsSection : ConfigurationSection
{
	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the collection of client settings for the section.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingElementCollection" /> containing all the client settings found in the current configuration section.</returns>
	public SettingElementCollection Settings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ClientSettingsSection" /> class.</summary>
	public ClientSettingsSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
