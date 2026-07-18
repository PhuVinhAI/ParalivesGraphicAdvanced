using System.Collections;
using System.Runtime.CompilerServices;
using System.Xml;
using Unity;

namespace System.Configuration;

/// <summary>Represents a configuration element within a configuration file.</summary>
public abstract class ConfigurationElement
{
	/// <summary>Gets a reference to the top-level <see cref="T:System.Configuration.Configuration" /> instance that represents the configuration hierarchy that the current <see cref="T:System.Configuration.ConfigurationElement" /> instance belongs to.</summary>
	/// <returns>The top-level <see cref="T:System.Configuration.Configuration" /> instance that the current <see cref="T:System.Configuration.ConfigurationElement" /> instance belongs to.</returns>
	public Configuration CurrentConfiguration
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets an <see cref="T:System.Configuration.ElementInformation" /> object that contains the non-customizable information and functionality of the <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
	/// <returns>An <see cref="T:System.Configuration.ElementInformation" /> that contains the non-customizable information and functionality of the <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
	public ElementInformation ElementInformation
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationElementProperty" /> object that represents the <see cref="T:System.Configuration.ConfigurationElement" /> object itself.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationElementProperty" /> that represents the <see cref="T:System.Configuration.ConfigurationElement" /> itself.</returns>
	protected internal virtual ConfigurationElementProperty ElementProperty
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the <see cref="T:System.Configuration.ContextInformation" /> object for the <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
	/// <returns>The <see cref="T:System.Configuration.ContextInformation" /> for the <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The current element is not associated with a context.</exception>
	protected ContextInformation EvaluationContext
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value that indicates whether the <see cref="P:System.Configuration.ConfigurationElement.CurrentConfiguration" /> property is <see langword="null" />.</summary>
	/// <returns>false if the <see cref="P:System.Configuration.ConfigurationElement.CurrentConfiguration" /> property is <see langword="null" />; otherwise, <see langword="true" />.</returns>
	protected bool HasContext
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets a property, attribute, or child element of this configuration element.</summary>
	/// <param name="propertyName">The name of the <see cref="T:System.Configuration.ConfigurationProperty" /> to access.</param>
	/// <returns>The specified property, attribute, or child element</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
	///   <paramref name="prop" /> is read-only or locked.</exception>
	protected internal object this[string propertyName]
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

	/// <summary>Gets the collection of locked attributes.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationLockCollection" /> of locked attributes (properties) for the element.</returns>
	public ConfigurationLockCollection LockAllAttributesExcept
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the collection of locked elements.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationLockCollection" /> of locked elements.</returns>
	public ConfigurationLockCollection LockAllElementsExcept
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the collection of locked attributes</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationLockCollection" /> of locked attributes (properties) for the element.</returns>
	public ConfigurationLockCollection LockAttributes
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the collection of locked elements.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationLockCollection" /> of locked elements.</returns>
	public ConfigurationLockCollection LockElements
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a value indicating whether the element is locked.</summary>
	/// <returns>
	///   <see langword="true" /> if the element is locked; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element has already been locked at a higher configuration level.</exception>
	public bool LockItem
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

	/// <summary>Gets the collection of properties.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> of properties for the element.</returns>
	protected internal virtual ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationElement" /> class.</summary>
	protected ConfigurationElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	[SpecialName]
	protected internal object get_Item(ConfigurationProperty prop)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	[SpecialName]
	protected internal void set_Item(ConfigurationProperty prop, object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Reads XML from the configuration file.</summary>
	/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> that reads from the configuration file.</param>
	/// <param name="serializeCollectionKey">
	///   <see langword="true" /> to serialize only the collection key properties; otherwise, <see langword="false" />.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element to read is locked.  
	/// -or-
	///  An attribute of the current node is not recognized.  
	/// -or-
	///  The lock status of the current node cannot be determined.</exception>
	protected internal virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns the transformed version of the specified assembly name.</summary>
	/// <param name="assemblyName">The name of the assembly.</param>
	/// <returns>The transformed version of the assembly name. If no transformer is available, the <paramref name="assemblyName" /> parameter value is returned unchanged. The <see cref="P:System.Configuration.Configuration.TypeStringTransformer" /> property is <see langword="null" /> if no transformer is available.</returns>
	protected virtual string GetTransformedAssemblyString(string assemblyName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns the transformed version of the specified type name.</summary>
	/// <param name="typeName">The name of the type.</param>
	/// <returns>The transformed version of the specified type name. If no transformer is available, the <paramref name="typeName" /> parameter value is returned unchanged. The <see cref="P:System.Configuration.Configuration.TypeStringTransformer" /> property is <see langword="null" /> if no transformer is available.</returns>
	protected virtual string GetTransformedTypeString(string typeName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Sets the <see cref="T:System.Configuration.ConfigurationElement" /> object to its initial state.</summary>
	protected internal virtual void Init()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Used to initialize a default set of values for the <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
	protected internal virtual void InitializeDefault()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Indicates whether this configuration element has been modified since it was last saved or loaded, when implemented in a derived class.</summary>
	/// <returns>
	///   <see langword="true" /> if the element has been modified; otherwise, <see langword="false" />.</returns>
	protected internal virtual bool IsModified()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Gets a value indicating whether the <see cref="T:System.Configuration.ConfigurationElement" /> object is read-only.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationElement" /> object is read-only; otherwise, <see langword="false" />.</returns>
	public virtual bool IsReadOnly()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Adds the invalid-property errors in this <see cref="T:System.Configuration.ConfigurationElement" /> object, and in all subelements, to the passed list.</summary>
	/// <param name="errorList">An object that implements the <see cref="T:System.Collections.IList" /> interface.</param>
	protected virtual void ListErrors(IList errorList)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets a value indicating whether an unknown attribute is encountered during deserialization.</summary>
	/// <param name="name">The name of the unrecognized attribute.</param>
	/// <param name="value">The value of the unrecognized attribute.</param>
	/// <returns>
	///   <see langword="true" /> when an unknown attribute is encountered while deserializing; otherwise, <see langword="false" />.</returns>
	protected virtual bool OnDeserializeUnrecognizedAttribute(string name, string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Gets a value indicating whether an unknown element is encountered during deserialization.</summary>
	/// <param name="elementName">The name of the unknown subelement.</param>
	/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> being used for deserialization.</param>
	/// <returns>
	///   <see langword="true" /> when an unknown element is encountered while deserializing; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element identified by <paramref name="elementName" /> is locked.  
	/// -or-
	///  One or more of the element's attributes is locked.  
	/// -or-
	///  <paramref name="elementName" /> is unrecognized, or the element has an unrecognized attribute.  
	/// -or-
	///  The element has a Boolean attribute with an invalid value.  
	/// -or-
	///  An attempt was made to deserialize a property more than once.  
	/// -or-
	///  An attempt was made to deserialize a property that is not a valid member of the element.  
	/// -or-
	///  The element cannot contain a CDATA or text element.</exception>
	protected virtual bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Throws an exception when a required property is not found.</summary>
	/// <param name="name">The name of the required attribute that was not found.</param>
	/// <returns>None.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">In all cases.</exception>
	protected virtual object OnRequiredPropertyNotFound(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Called after deserialization.</summary>
	protected virtual void PostDeserialize()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Called before serialization.</summary>
	/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> that will be used to serialize the <see cref="T:System.Configuration.ConfigurationElement" />.</param>
	protected virtual void PreSerialize(XmlWriter writer)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Resets the internal state of the <see cref="T:System.Configuration.ConfigurationElement" /> object, including the locks and the properties collections.</summary>
	/// <param name="parentElement">The parent node of the configuration element.</param>
	protected internal virtual void Reset(ConfigurationElement parentElement)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Resets the value of the <see cref="M:System.Configuration.ConfigurationElement.IsModified" /> method to <see langword="false" /> when implemented in a derived class.</summary>
	protected internal virtual void ResetModified()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the contents of this configuration element to the configuration file when implemented in a derived class.</summary>
	/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> that writes to the configuration file.</param>
	/// <param name="serializeCollectionKey">
	///   <see langword="true" /> to serialize only the collection key properties; otherwise, <see langword="false" />.</param>
	/// <returns>
	///   <see langword="true" /> if any data was actually serialized; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The current attribute is locked at a higher configuration level.</exception>
	protected internal virtual bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Writes the outer tags of this configuration element to the configuration file when implemented in a derived class.</summary>
	/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> that writes to the configuration file.</param>
	/// <param name="elementName">The name of the <see cref="T:System.Configuration.ConfigurationElement" /> to be written.</param>
	/// <returns>
	///   <see langword="true" /> if writing was successful; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Exception">The element has multiple child elements.</exception>
	protected internal virtual bool SerializeToXmlElement(XmlWriter writer, string elementName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Sets a property to the specified value.</summary>
	/// <param name="prop">The element property to set.</param>
	/// <param name="value">The value to assign to the property.</param>
	/// <param name="ignoreLocks">
	///   <see langword="true" /> if the locks on the property should be ignored; otherwise, <see langword="false" />.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Occurs if the element is read-only or <paramref name="ignoreLocks" /> is <see langword="true" /> but the locks cannot be ignored.</exception>
	protected void SetPropertyValue(ConfigurationProperty prop, object value, bool ignoreLocks)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the <see cref="M:System.Configuration.ConfigurationElement.IsReadOnly" /> property for the <see cref="T:System.Configuration.ConfigurationElement" /> object and all subelements.</summary>
	protected internal virtual void SetReadOnly()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Modifies the <see cref="T:System.Configuration.ConfigurationElement" /> object to remove all values that should not be saved.</summary>
	/// <param name="sourceElement">A <see cref="T:System.Configuration.ConfigurationElement" /> at the current level containing a merged view of the properties.</param>
	/// <param name="parentElement">The parent <see cref="T:System.Configuration.ConfigurationElement" />, or <see langword="null" /> if this is the top level.</param>
	/// <param name="saveMode">One of the enumeration values that determines which property values to include.</param>
	protected internal virtual void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
