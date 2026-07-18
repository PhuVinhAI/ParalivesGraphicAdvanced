using System.Collections;
using System.Diagnostics;
using System.Xml;
using Unity;

namespace System.Configuration;

/// <summary>Represents a configuration element containing a collection of child elements.</summary>
[DebuggerDisplay("Count = {Count}")]
public abstract class ConfigurationElementCollection : ConfigurationElement, ICollection, IEnumerable
{
	/// <summary>Gets or sets the name of the <see cref="T:System.Configuration.ConfigurationElement" /> to associate with the add operation in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> when overridden in a derived class.</summary>
	/// <returns>The name of the element.</returns>
	/// <exception cref="T:System.ArgumentException">The selected value starts with the reserved prefix "config" or "lock".</exception>
	protected internal string AddElementName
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

	/// <summary>Gets or sets the name for the <see cref="T:System.Configuration.ConfigurationElement" /> to associate with the clear operation in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> when overridden in a derived class.</summary>
	/// <returns>The name of the element.</returns>
	/// <exception cref="T:System.ArgumentException">The selected value starts with the reserved prefix "config" or "lock".</exception>
	protected internal string ClearElementName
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

	/// <summary>Gets the type of the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> of this collection.</returns>
	public virtual ConfigurationElementCollectionType CollectionType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ConfigurationElementCollectionType);
		}
	}

	/// <summary>Gets the number of elements in the collection.</summary>
	/// <returns>The number of elements in the collection.</returns>
	public int Count
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the name used to identify this collection of elements in the configuration file when overridden in a derived class.</summary>
	/// <returns>The name of the collection; otherwise, an empty string. The default is an empty string.</returns>
	protected virtual string ElementName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a value that specifies whether the collection has been cleared.</summary>
	/// <returns>
	///   <see langword="true" /> if the collection has been cleared; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration is read-only.</exception>
	public bool EmitClear
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a value indicating whether access to the collection is synchronized.</summary>
	/// <returns>
	///   <see langword="true" /> if access to the <see cref="T:System.Configuration.ConfigurationElementCollection" /> is synchronized; otherwise, <see langword="false" />.</returns>
	public bool IsSynchronized
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets the name of the <see cref="T:System.Configuration.ConfigurationElement" /> to associate with the remove operation in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> when overridden in a derived class.</summary>
	/// <returns>The name of the element.</returns>
	/// <exception cref="T:System.ArgumentException">The selected value starts with the reserved prefix "config" or "lock".</exception>
	protected internal string RemoveElementName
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

	/// <summary>Gets an object used to synchronize access to the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <returns>An object used to synchronize access to the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</returns>
	public object SyncRoot
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value indicating whether an attempt to add a duplicate <see cref="T:System.Configuration.ConfigurationElement" /> to the <see cref="T:System.Configuration.ConfigurationElementCollection" /> will cause an exception to be thrown.</summary>
	/// <returns>
	///   <see langword="true" /> if an attempt to add a duplicate <see cref="T:System.Configuration.ConfigurationElement" /> to this <see cref="T:System.Configuration.ConfigurationElementCollection" /> will cause an exception to be thrown; otherwise, <see langword="false" />.</returns>
	protected virtual bool ThrowOnDuplicate
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationElementCollection" /> class.</summary>
	protected ConfigurationElementCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a new instance of the <see cref="T:System.Configuration.ConfigurationElementCollection" /> class.</summary>
	/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> comparer to use.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="comparer" /> is <see langword="null" />.</exception>
	protected ConfigurationElementCollection(IComparer comparer)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a configuration element to the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to add.</param>
	protected virtual void BaseAdd(ConfigurationElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a configuration element to the configuration element collection.</summary>
	/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to add.</param>
	/// <param name="throwIfExists">
	///   <see langword="true" /> to throw an exception if the <see cref="T:System.Configuration.ConfigurationElement" /> specified is already contained in the <see cref="T:System.Configuration.ConfigurationElementCollection" />; otherwise, <see langword="false" />.</param>
	/// <exception cref="T:System.Exception">The <see cref="T:System.Configuration.ConfigurationElement" /> to add already exists in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> and the <paramref name="throwIfExists" /> parameter is <see langword="true" />.</exception>
	protected internal void BaseAdd(ConfigurationElement element, bool throwIfExists)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a configuration element to the configuration element collection.</summary>
	/// <param name="index">The index location at which to add the specified <see cref="T:System.Configuration.ConfigurationElement" />.</param>
	/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to add.</param>
	protected virtual void BaseAdd(int index, ConfigurationElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes all configuration element objects from the collection.</summary>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration is read-only.  
	/// -or-
	///  A collection item has been locked in a higher-level configuration.</exception>
	protected internal void BaseClear()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the configuration element at the specified index location.</summary>
	/// <param name="index">The index location of the <see cref="T:System.Configuration.ConfigurationElement" /> to return.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationElement" /> at the specified index.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
	///   <paramref name="index" /> is less than <see langword="0" />.  
	/// -or-
	///  There is no <see cref="T:System.Configuration.ConfigurationElement" /> at the specified <paramref name="index" />.</exception>
	protected internal ConfigurationElement BaseGet(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns the configuration element with the specified key.</summary>
	/// <param name="key">The key of the element to return.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key; otherwise, <see langword="null" />.</returns>
	protected internal ConfigurationElement BaseGet(object key)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns an array of the keys for all of the configuration elements contained in the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <returns>An array that contains the keys for all of the <see cref="T:System.Configuration.ConfigurationElement" /> objects contained in the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</returns>
	protected internal object[] BaseGetAllKeys()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the key for the <see cref="T:System.Configuration.ConfigurationElement" /> at the specified index location.</summary>
	/// <param name="index">The index location for the <see cref="T:System.Configuration.ConfigurationElement" />.</param>
	/// <returns>The key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
	///   <paramref name="index" /> is less than <see langword="0" />.  
	/// -or-
	///  There is no <see cref="T:System.Configuration.ConfigurationElement" /> at the specified <paramref name="index" />.</exception>
	protected internal object BaseGetKey(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Indicates the index of the specified <see cref="T:System.Configuration.ConfigurationElement" />.</summary>
	/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> for the specified index location.</param>
	/// <returns>The index of the specified <see cref="T:System.Configuration.ConfigurationElement" />; otherwise, -1.</returns>
	protected int BaseIndexOf(ConfigurationElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Indicates whether the <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key has been removed from the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <param name="key">The key of the element to check.</param>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key has been removed; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	protected internal bool BaseIsRemoved(object key)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Removes a <see cref="T:System.Configuration.ConfigurationElement" /> from the collection.</summary>
	/// <param name="key">The key of the <see cref="T:System.Configuration.ConfigurationElement" /> to remove.</param>
	/// <exception cref="T:System.Exception">No <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key exists in the collection, the element has already been removed, or the element cannot be removed because the value of its <see cref="P:System.Configuration.ConfigurationProperty.Type" /> is not <see cref="F:System.Configuration.ConfigurationElementCollectionType.AddRemoveClearMap" />.</exception>
	protected internal void BaseRemove(object key)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the <see cref="T:System.Configuration.ConfigurationElement" /> at the specified index location.</summary>
	/// <param name="index">The index location of the <see cref="T:System.Configuration.ConfigurationElement" /> to remove.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration is read-only.  
	/// -or-
	///  <paramref name="index" /> is less than <see langword="0" /> or greater than the number of <see cref="T:System.Configuration.ConfigurationElement" /> objects in the collection.  
	/// -or-
	///  The <see cref="T:System.Configuration.ConfigurationElement" /> object has already been removed.  
	/// -or-
	///  The value of the <see cref="T:System.Configuration.ConfigurationElement" /> object has been locked at a higher level.  
	/// -or-
	///  The <see cref="T:System.Configuration.ConfigurationElement" /> object was inherited.  
	/// -or-
	///  The value of the <see cref="T:System.Configuration.ConfigurationElement" /> object's <see cref="P:System.Configuration.ConfigurationProperty.Type" /> is not <see cref="F:System.Configuration.ConfigurationElementCollectionType.AddRemoveClearMap" /> or <see cref="F:System.Configuration.ConfigurationElementCollectionType.AddRemoveClearMapAlternate" />.</exception>
	protected internal void BaseRemoveAt(int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Copies the contents of the <see cref="T:System.Configuration.ConfigurationElementCollection" /> to an array.</summary>
	/// <param name="array">Array to which to copy the contents of the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</param>
	/// <param name="index">Index location at which to begin copying.</param>
	public void CopyTo(ConfigurationElement[] array, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.</summary>
	/// <returns>A newly created <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
	protected abstract ConfigurationElement CreateNewElement();

	/// <summary>Creates a new <see cref="T:System.Configuration.ConfigurationElement" /> when overridden in a derived class.</summary>
	/// <param name="elementName">The name of the <see cref="T:System.Configuration.ConfigurationElement" /> to create.</param>
	/// <returns>A new <see cref="T:System.Configuration.ConfigurationElement" /> with a specified name.</returns>
	protected virtual ConfigurationElement CreateNewElement(string elementName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the element key for a specified configuration element when overridden in a derived class.</summary>
	/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for.</param>
	/// <returns>An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
	protected abstract object GetElementKey(ConfigurationElement element);

	/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> which is used to iterate through the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <returns>An <see cref="T:System.Collections.IEnumerator" /> which is used to iterate through the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</returns>
	public IEnumerator GetEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Indicates whether the specified <see cref="T:System.Configuration.ConfigurationElement" /> exists in the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <param name="elementName">The name of the element to verify.</param>
	/// <returns>
	///   <see langword="true" /> if the element exists in the collection; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	protected virtual bool IsElementName(string elementName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the specified <see cref="T:System.Configuration.ConfigurationElement" /> can be removed from the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
	/// <param name="element">The element to check.</param>
	/// <returns>
	///   <see langword="true" /> if the specified <see cref="T:System.Configuration.ConfigurationElement" /> can be removed from this <see cref="T:System.Configuration.ConfigurationElementCollection" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	protected virtual bool IsElementRemovable(ConfigurationElement element)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether this <see cref="T:System.Configuration.ConfigurationElementCollection" /> has been modified since it was last saved or loaded when overridden in a derived class.</summary>
	/// <returns>
	///   <see langword="true" /> if any contained element has been modified; otherwise, <see langword="false" /></returns>
	protected internal override bool IsModified()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the <see cref="T:System.Configuration.ConfigurationElementCollection" /> object is read only.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationElementCollection" /> object is read only; otherwise, <see langword="false" />.</returns>
	public override bool IsReadOnly()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Causes the configuration system to throw an exception.</summary>
	/// <param name="elementName">The name of the unrecognized element.</param>
	/// <param name="reader">An input stream that reads XML from the configuration file.</param>
	/// <returns>
	///   <see langword="true" /> if the unrecognized element was deserialized successfully; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element specified in <paramref name="elementName" /> is the <see langword="&lt;clear&gt;" /> element.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="elementName" /> starts with the reserved prefix "config" or "lock".</exception>
	protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Resets the <see cref="T:System.Configuration.ConfigurationElementCollection" /> to its unmodified state when overridden in a derived class.</summary>
	/// <param name="parentElement">The <see cref="T:System.Configuration.ConfigurationElement" /> representing the collection parent element, if any; otherwise, <see langword="null" />.</param>
	protected internal override void Reset(ConfigurationElement parentElement)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Resets the value of the <see cref="M:System.Configuration.ConfigurationElementCollection.IsModified" /> property to <see langword="false" /> when overridden in a derived class.</summary>
	protected internal override void ResetModified()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the configuration data to an XML element in the configuration file when overridden in a derived class.</summary>
	/// <param name="writer">Output stream that writes XML to the configuration file.</param>
	/// <param name="serializeCollectionKey">
	///   <see langword="true" /> to serialize the collection key; otherwise, <see langword="false" />.</param>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationElementCollection" /> was written to the configuration file successfully.</returns>
	/// <exception cref="T:System.ArgumentException">One of the elements in the collection was added or replaced and starts with the reserved prefix "config" or "lock".</exception>
	protected internal override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Sets the <see cref="M:System.Configuration.ConfigurationElementCollection.IsReadOnly" /> property for the <see cref="T:System.Configuration.ConfigurationElementCollection" /> object and for all sub-elements.</summary>
	protected internal override void SetReadOnly()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Copies the <see cref="T:System.Configuration.ConfigurationElementCollection" /> to an array.</summary>
	/// <param name="arr">Array to which to copy this <see cref="T:System.Configuration.ConfigurationElementCollection" />.</param>
	/// <param name="index">Index location at which to begin copying.</param>
	void ICollection.CopyTo(Array arr, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Reverses the effect of merging configuration information from different levels of the configuration hierarchy.</summary>
	/// <param name="sourceElement">A <see cref="T:System.Configuration.ConfigurationElement" /> object at the current level containing a merged view of the properties.</param>
	/// <param name="parentElement">The parent <see cref="T:System.Configuration.ConfigurationElement" /> object of the current element, or <see langword="null" /> if this is the top level.</param>
	/// <param name="saveMode">One of the enumeration value that determines which property values to include.</param>
	protected internal override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
