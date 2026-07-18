using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Configuration;

/// <summary>Represents a collection of related sections within a configuration file.</summary>
[Serializable]
public sealed class ConfigurationSectionCollection : NameObjectCollectionBase
{
	/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSection" /> object.</summary>
	/// <param name="name">The name of the <see cref="T:System.Configuration.ConfigurationSection" /> object to be returned.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationSection" /> object with the specified name.</returns>
	public ConfigurationSection this[string name]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal ConfigurationSectionCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	[SpecialName]
	public ConfigurationSection get_Item(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Adds a <see cref="T:System.Configuration.ConfigurationSection" /> object to the <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object.</summary>
	/// <param name="name">The name of the section to be added.</param>
	/// <param name="section">The section to be added.</param>
	public void Add(string name, ConfigurationSection section)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Clears this <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object.</summary>
	public void Clear()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Copies this <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object to an array.</summary>
	/// <param name="array">The array to copy the <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object to.</param>
	/// <param name="index">The index location at which to begin copying.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="array" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException">The length of <paramref name="array" /> is less than the value of <see cref="P:System.Configuration.ConfigurationSectionCollection.Count" /> plus <paramref name="index" />.</exception>
	public void CopyTo(ConfigurationSection[] array, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSection" /> object contained in this <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object.</summary>
	/// <param name="index">The index of the <see cref="T:System.Configuration.ConfigurationSection" /> object to be returned.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationSection" /> object at the specified index.</returns>
	public ConfigurationSection Get(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSection" /> object contained in this <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object.</summary>
	/// <param name="name">The name of the <see cref="T:System.Configuration.ConfigurationSection" /> object to be returned.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationSection" /> object with the specified name.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="name" /> is null or an empty string ("").</exception>
	public ConfigurationSection Get(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the key of the specified <see cref="T:System.Configuration.ConfigurationSection" /> object contained in this <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object.</summary>
	/// <param name="index">The index of the <see cref="T:System.Configuration.ConfigurationSection" /> object whose key is to be returned.</param>
	/// <returns>The key of the <see cref="T:System.Configuration.ConfigurationSection" /> object at the specified index.</returns>
	public string GetKey(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Removes the specified <see cref="T:System.Configuration.ConfigurationSection" /> object from this <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object.</summary>
	/// <param name="name">The name of the section to be removed.</param>
	public void Remove(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the specified <see cref="T:System.Configuration.ConfigurationSection" /> object from this <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object.</summary>
	/// <param name="index">The index of the section to be removed.</param>
	public void RemoveAt(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
