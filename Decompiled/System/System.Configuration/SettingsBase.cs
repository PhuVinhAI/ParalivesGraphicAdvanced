using Unity;

namespace System.Configuration;

/// <summary>Provides the base class used to support user property settings.</summary>
public abstract class SettingsBase
{
	/// <summary>Gets the associated settings context.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsContext" /> associated with the settings instance.</returns>
	public virtual SettingsContext Context
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value indicating whether access to the object is synchronized (thread safe).</summary>
	/// <returns>
	///   <see langword="true" /> if access to the <see cref="T:System.Configuration.SettingsBase" /> is synchronized; otherwise, <see langword="false" />.</returns>
	public bool IsSynchronized
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets the value of the specified settings property.</summary>
	/// <param name="propertyName">A <see cref="T:System.String" /> containing the name of the property to access.</param>
	/// <returns>If found, the value of the named settings property.</returns>
	/// <exception cref="T:System.Configuration.SettingsPropertyNotFoundException">There are no properties associated with the current object, or the specified property could not be found.</exception>
	/// <exception cref="T:System.Configuration.SettingsPropertyIsReadOnlyException">An attempt was made to set a read-only property.</exception>
	/// <exception cref="T:System.Configuration.SettingsPropertyWrongTypeException">The value supplied is of a type incompatible with the settings property, during a set operation.</exception>
	public virtual object this[string propertyName]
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

	/// <summary>Gets the collection of settings properties.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsPropertyCollection" /> collection containing all the <see cref="T:System.Configuration.SettingsProperty" /> objects.</returns>
	public virtual SettingsPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a collection of settings property values.</summary>
	/// <returns>A collection of <see cref="T:System.Configuration.SettingsPropertyValue" /> objects representing the actual data values for the properties managed by the <see cref="T:System.Configuration.SettingsBase" /> instance.</returns>
	public virtual SettingsPropertyValueCollection PropertyValues
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a collection of settings providers.</summary>
	/// <returns>A <see cref="T:System.Configuration.SettingsProviderCollection" /> containing <see cref="T:System.Configuration.SettingsProvider" /> objects.</returns>
	public virtual SettingsProviderCollection Providers
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingsBase" /> class.</summary>
	protected SettingsBase()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes internal properties used by <see cref="T:System.Configuration.SettingsBase" /> object.</summary>
	/// <param name="context">The settings context related to the settings properties.</param>
	/// <param name="properties">The settings properties that will be accessible from the <see cref="T:System.Configuration.SettingsBase" /> instance.</param>
	/// <param name="providers">The initialized providers that should be used when loading and saving property values.</param>
	public void Initialize(SettingsContext context, SettingsPropertyCollection properties, SettingsProviderCollection providers)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Stores the current values of the settings properties.</summary>
	public virtual void Save()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Provides a <see cref="T:System.Configuration.SettingsBase" /> class that is synchronized (thread safe).</summary>
	/// <param name="settingsBase">The class used to support user property settings.</param>
	/// <returns>A <see cref="T:System.Configuration.SettingsBase" /> class that is synchronized.</returns>
	public static SettingsBase Synchronized(SettingsBase settingsBase)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
