using System.Configuration;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Xml.Serialization.Configuration;

/// <summary>Handles the XML elements used to configure the operation of the <see cref="T:System.Xml.Serialization.XmlSchemaImporter" />. This class cannot be inherited.</summary>
[ConfigurationCollection(typeof(SchemaImporterExtensionElement))]
public sealed class SchemaImporterExtensionElementCollection : ConfigurationElementCollection
{
	/// <summary>Gets or sets the item with the specified name.</summary>
	/// <param name="name">The name of the item to get or set.</param>
	/// <returns>The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> with the specified name.</returns>
	public new SchemaImporterExtensionElement this[string name]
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElementCollection" /> class.</summary>
	public SchemaImporterExtensionElementCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	[SpecialName]
	public SchemaImporterExtensionElement get_Item(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	[SpecialName]
	public void set_Item(int index, SchemaImporterExtensionElement value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds an item to the end of the collection.</summary>
	/// <param name="element">The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> to add to the collection.</param>
	public void Add(SchemaImporterExtensionElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes all items from the collection.</summary>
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

	/// <summary>Returns the zero-based index of the first element in the collection with the specified value.</summary>
	/// <param name="element">The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> to find.</param>
	/// <returns>The index of the found element.</returns>
	public int IndexOf(SchemaImporterExtensionElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Removes the item with the specified name from the collection.</summary>
	/// <param name="name">The name of the item to remove.</param>
	public void Remove(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the first occurrence of a specific item from the collection.</summary>
	/// <param name="element">The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> to remove.</param>
	public void Remove(SchemaImporterExtensionElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the item at the specified index from the collection.</summary>
	/// <param name="index">The index of the object to remove.</param>
	public void RemoveAt(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
