using System.Configuration;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Runtime.Serialization.Configuration;

/// <summary>Handles the XML elements used to configure XML serialization using the <see cref="T:System.Runtime.Serialization.DataContractSerializer" />.</summary>
[ConfigurationCollection(typeof(DeclaredTypeElement))]
public sealed class DeclaredTypeElementCollection : ConfigurationElementCollection
{
	/// <summary>Gets or sets the element in the collection of types by its key.</summary>
	/// <param name="typeName">The name (that functions as a key) of the type to get or set.</param>
	/// <returns>The specified element (when used to get the element).</returns>
	public new DeclaredTypeElement this[string typeName]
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.Configuration.DeclaredTypeElementCollection" /> class.</summary>
	public DeclaredTypeElementCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	[SpecialName]
	public DeclaredTypeElement get_Item(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	[SpecialName]
	public void set_Item(int index, DeclaredTypeElement value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a specified configuration element to the collection.</summary>
	/// <param name="element">The configuration element to add.</param>
	public void Add(DeclaredTypeElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes all members of the collection.</summary>
	public void Clear()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns a value that specifies whether the element is in the collection.</summary>
	/// <param name="typeName">The name of the type to check for.</param>
	/// <returns>
	///   <see langword="true" /> if the element is in the collection; otherwise, <see langword="false" />.</returns>
	public bool Contains(string typeName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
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

	/// <summary>Returns the position of the specified configuration element.</summary>
	/// <param name="element">The element to find in the collection.</param>
	/// <returns>The index of the specified configuration element; otherwise, -1.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="element" /> argument is <see langword="null" />.</exception>
	public int IndexOf(DeclaredTypeElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Removes the specified configuration element from the collection.</summary>
	/// <param name="element">The <see cref="T:System.Runtime.Serialization.Configuration.DeclaredTypeElement" /> to remove.</param>
	public void Remove(DeclaredTypeElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the element specified by its key from the collection.</summary>
	/// <param name="typeName">The name of the type (which functions as a key) to remove from the collection.</param>
	public void Remove(string typeName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the configuration element found at the specified position.</summary>
	/// <param name="index">The position of the configuration element to remove.</param>
	public void RemoveAt(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
