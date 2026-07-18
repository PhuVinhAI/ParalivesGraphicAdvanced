using Unity;

namespace System.Configuration;

/// <summary>Provides data for the <see cref="E:System.Configuration.ApplicationSettingsBase.SettingsLoaded" /> event.</summary>
public class SettingsLoadedEventArgs : EventArgs
{
	/// <summary>Gets the settings provider used to store configuration settings.</summary>
	/// <returns>A settings provider.</returns>
	public SettingsProvider Provider
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingsLoadedEventArgs" /> class.</summary>
	/// <param name="provider">A <see cref="T:System.Configuration.SettingsProvider" /> object from which settings are loaded.</param>
	public SettingsLoadedEventArgs(SettingsProvider provider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
