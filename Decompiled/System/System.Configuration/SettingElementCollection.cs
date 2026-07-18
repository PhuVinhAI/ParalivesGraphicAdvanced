using Unity;

namespace System.Configuration;

/// <summary>Contains a collection of <see cref="T:System.Configuration.SettingElement" /> objects. This class cannot be inherited.</summary>
public sealed class SettingElementCollection : ConfigurationElementCollection
{
	/// <summary>Gets the type of the configuration collection.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> object of the collection.</returns>
	public override ConfigurationElementCollectionType CollectionType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ConfigurationElementCollectionType);
		}
	}

	protected override string ElementName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingElementCollection" /> class.</summary>
	public SettingElementCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a <see cref="T:System.Configuration.SettingElement" /> object to the collection.</summary>
	/// <param name="element">The <see cref="T:System.Configuration.SettingElement" /> object to add to the collection.</param>
	public void Add(SettingElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes all <see cref="T:System.Configuration.SettingElement" /> objects from the collection.</summary>
	public void Clear()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override ConfigurationElement CreateNewElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets a <see cref="T:System.Configuration.SettingElement" /> object from the collection.</summary>
	/// <param name="elementKey">A string value representing the <see cref="T:System.Configuration.SettingElement" /> object in the collection.</param>
	/// <returns>A <see cref="T:System.Configuration.SettingElement" /> object.</returns>
	public SettingElement Get(string elementKey)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Removes a <see cref="T:System.Configuration.SettingElement" /> object from the collection.</summary>
	/// <param name="element">A <see cref="T:System.Configuration.SettingElement" /> object.</param>
	public void Remove(SettingElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
