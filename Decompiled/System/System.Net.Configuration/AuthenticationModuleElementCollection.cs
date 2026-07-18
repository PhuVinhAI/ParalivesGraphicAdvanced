using System.Configuration;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Net.Configuration;

/// <summary>Represents a container for authentication module configuration elements. This class cannot be inherited.</summary>
[ConfigurationCollection(typeof(AuthenticationModuleElement))]
public sealed class AuthenticationModuleElementCollection : ConfigurationElementCollection
{
	/// <summary>Gets or sets the element with the specified key.</summary>
	/// <param name="name">The key for an element in the collection.</param>
	/// <returns>The <see cref="T:System.Net.Configuration.AuthenticationModuleElement" /> with the specified key or <see langword="null" /> if there is no element with the specified key.</returns>
	public new AuthenticationModuleElement this[string name]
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.AuthenticationModuleElementCollection" /> class.</summary>
	public AuthenticationModuleElementCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	[SpecialName]
	public AuthenticationModuleElement get_Item(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	[SpecialName]
	public void set_Item(int index, AuthenticationModuleElement value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds an element to the collection.</summary>
	/// <param name="element">The <see cref="T:System.Net.Configuration.AuthenticationModuleElement" /> to add to the collection.</param>
	public void Add(AuthenticationModuleElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes all elements from the collection.</summary>
	public void Clear()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override ConfigurationElement CreateNewElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns the index of the specified configuration element.</summary>
	/// <param name="element">A <see cref="T:System.Net.Configuration.AuthenticationModuleElement" />.</param>
	/// <returns>The zero-based index of <paramref name="element" />.</returns>
	public int IndexOf(AuthenticationModuleElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Removes the specified configuration element from the collection.</summary>
	/// <param name="element">The <see cref="T:System.Net.Configuration.AuthenticationModuleElement" /> to remove.</param>
	public void Remove(AuthenticationModuleElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the element with the specified key.</summary>
	/// <param name="name">The key of the element to remove.</param>
	public void Remove(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the element at the specified index.</summary>
	/// <param name="index">The zero-based index of the element to remove.</param>
	public void RemoveAt(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
