using System.ComponentModel;
using Unity;

namespace System.Configuration;

/// <summary>Acts as a base class for deriving concrete wrapper classes to implement the application settings feature in Window Forms applications.</summary>
public abstract class ApplicationSettingsBase : SettingsBase, INotifyPropertyChanged
{
	/// <summary>Gets the application settings context associated with the settings group.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsContext" /> associated with the settings group.</returns>
	public override SettingsContext Context
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the value of the specified application settings property.</summary>
	/// <param name="propertyName">A <see cref="T:System.String" /> containing the name of the property to access.</param>
	/// <returns>If found, the value of the named settings property; otherwise, <see langword="null" />.</returns>
	/// <exception cref="T:System.Configuration.SettingsPropertyNotFoundException">There are no properties associated with the current wrapper or the specified property could not be found.</exception>
	/// <exception cref="T:System.Configuration.SettingsPropertyIsReadOnlyException">An attempt was made to set a read-only property.</exception>
	/// <exception cref="T:System.Configuration.SettingsPropertyWrongTypeException">The value supplied is of a type incompatible with the settings property, during a set operation.</exception>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be parsed.</exception>
	public override object this[string propertyName]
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

	/// <summary>Gets the collection of settings properties in the wrapper.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsPropertyCollection" /> containing all the <see cref="T:System.Configuration.SettingsProperty" /> objects used in the current wrapper.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The associated settings provider could not be found or its instantiation failed.</exception>
	public override SettingsPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a collection of property values.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsPropertyValueCollection" /> of property values.</returns>
	public override SettingsPropertyValueCollection PropertyValues
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the collection of application settings providers used by the wrapper.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsProviderCollection" /> containing all the <see cref="T:System.Configuration.SettingsProvider" /> objects used by the settings properties of the current settings wrapper.</returns>
	public override SettingsProviderCollection Providers
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the settings key for the application settings group.</summary>
	/// <returns>A <see cref="T:System.String" /> containing the settings key for the current settings group.</returns>
	public string SettingsKey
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

	/// <summary>Occurs after the value of an application settings property is changed.</summary>
	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Occurs before the value of an application settings property is changed.</summary>
	public event SettingChangingEventHandler SettingChanging
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Occurs after the application settings are retrieved from storage.</summary>
	public event SettingsLoadedEventHandler SettingsLoaded
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Occurs before values are saved to the data store.</summary>
	public event SettingsSavingEventHandler SettingsSaving
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes an instance of the <see cref="T:System.Configuration.ApplicationSettingsBase" /> class to its default state.</summary>
	protected ApplicationSettingsBase()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes an instance of the <see cref="T:System.Configuration.ApplicationSettingsBase" /> class using the supplied owner component.</summary>
	/// <param name="owner">The component that will act as the owner of the application settings object.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="owner" /> is <see langword="null" />.</exception>
	protected ApplicationSettingsBase(IComponent owner)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes an instance of the <see cref="T:System.Configuration.ApplicationSettingsBase" /> class using the supplied owner component and settings key.</summary>
	/// <param name="owner">The component that will act as the owner of the application settings object.</param>
	/// <param name="settingsKey">A <see cref="T:System.String" /> that uniquely identifies separate instances of the wrapper class.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="owner" /> is <see langword="null" />.</exception>
	protected ApplicationSettingsBase(IComponent owner, string settingsKey)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes an instance of the <see cref="T:System.Configuration.ApplicationSettingsBase" /> class using the supplied settings key.</summary>
	/// <param name="settingsKey">A <see cref="T:System.String" /> that uniquely identifies separate instances of the wrapper class.</param>
	protected ApplicationSettingsBase(string settingsKey)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns the value of the named settings property for the previous version of the same application.</summary>
	/// <param name="propertyName">A <see cref="T:System.String" /> containing the name of the settings property whose value is to be returned.</param>
	/// <returns>An <see cref="T:System.Object" /> containing the value of the specified <see cref="T:System.Configuration.SettingsProperty" /> if found; otherwise, <see langword="null" />.</returns>
	/// <exception cref="T:System.Configuration.SettingsPropertyNotFoundException">The property does not exist. The property count is zero or the property cannot be found in the data store.</exception>
	public object GetPreviousVersion(string propertyName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Raises the <see cref="E:System.Configuration.ApplicationSettingsBase.PropertyChanged" /> event.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.ComponentModel.PropertyChangedEventArgs" /> that contains the event data.</param>
	protected virtual void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Raises the <see cref="E:System.Configuration.ApplicationSettingsBase.SettingChanging" /> event.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.Configuration.SettingChangingEventArgs" /> that contains the event data.</param>
	protected virtual void OnSettingChanging(object sender, SettingChangingEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Raises the <see cref="E:System.Configuration.ApplicationSettingsBase.SettingsLoaded" /> event.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.Configuration.SettingsLoadedEventArgs" /> that contains the event data.</param>
	protected virtual void OnSettingsLoaded(object sender, SettingsLoadedEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Raises the <see cref="E:System.Configuration.ApplicationSettingsBase.SettingsSaving" /> event.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.ComponentModel.CancelEventArgs" /> that contains the event data.</param>
	protected virtual void OnSettingsSaving(object sender, CancelEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Refreshes the application settings property values from persistent storage.</summary>
	public void Reload()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Restores the persisted application settings values to their corresponding default properties.</summary>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be parsed.</exception>
	public void Reset()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Stores the current values of the application settings properties.</summary>
	public override void Save()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Updates application settings to reflect a more recent installation of the application.</summary>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be parsed.</exception>
	public virtual void Upgrade()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
