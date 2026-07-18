using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace System.Xml.Serialization;

/// <summary>Represents a collection of attribute objects that control how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes and deserializes an object.</summary>
public class XmlAttributes
{
	private XmlAnyAttributeAttribute xmlAnyAttribute;

	private XmlAnyElementAttributes xmlAnyElements = new XmlAnyElementAttributes();

	private XmlArrayAttribute xmlArray;

	private XmlArrayItemAttributes xmlArrayItems = new XmlArrayItemAttributes();

	private XmlAttributeAttribute xmlAttribute;

	private XmlChoiceIdentifierAttribute xmlChoiceIdentifier;

	private object xmlDefaultValue = DBNull.Value;

	private XmlElementAttributes xmlElements = new XmlElementAttributes();

	private XmlEnumAttribute xmlEnum;

	private bool xmlIgnore;

	private bool xmlns;

	private XmlRootAttribute xmlRoot;

	private XmlTextAttribute xmlText;

	private XmlTypeAttribute xmlType;

	/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.XmlAnyAttributeAttribute" /> to override.</summary>
	/// <returns>The <see cref="T:System.Xml.Serialization.XmlAnyAttributeAttribute" /> to override.</returns>
	public XmlAnyAttributeAttribute XmlAnyAttribute
	{
		get
		{
			return xmlAnyAttribute;
		}
		set
		{
			xmlAnyAttribute = value;
		}
	}

	/// <summary>Gets the collection of <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> objects to override.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlAnyElementAttributes" /> object that represents the collection of <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> objects.</returns>
	public XmlAnyElementAttributes XmlAnyElements => xmlAnyElements;

	/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or read/write property that returns an array.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlArrayAttribute" /> that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or read/write property that returns an array.</returns>
	public XmlArrayAttribute XmlArray
	{
		get
		{
			return xmlArray;
		}
		set
		{
			xmlArray = value;
		}
	}

	/// <summary>Gets or sets a collection of objects that specify how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes items inserted into an array returned by a public field or read/write property.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlArrayItemAttributes" /> object that contains a collection of <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> objects.</returns>
	public XmlArrayItemAttributes XmlArrayItems => xmlArrayItems;

	/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or public read/write property as an XML attribute.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributeAttribute" /> that controls the serialization of a public field or read/write property as an XML attribute.</returns>
	public XmlAttributeAttribute XmlAttribute
	{
		get
		{
			return xmlAttribute;
		}
		set
		{
			xmlAttribute = value;
		}
	}

	/// <summary>Gets or sets an object that allows you to distinguish between a set of choices.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlChoiceIdentifierAttribute" /> that can be applied to a class member that is serialized as an <see langword="xsi:choice" /> element.</returns>
	public XmlChoiceIdentifierAttribute XmlChoiceIdentifier => xmlChoiceIdentifier;

	/// <summary>Gets or sets the default value of an XML element or attribute.</summary>
	/// <returns>An <see cref="T:System.Object" /> that represents the default value of an XML element or attribute.</returns>
	public object XmlDefaultValue
	{
		get
		{
			return xmlDefaultValue;
		}
		set
		{
			xmlDefaultValue = value;
		}
	}

	/// <summary>Gets a collection of objects that specify how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or read/write property as an XML element.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlElementAttributes" /> that contains a collection of <see cref="T:System.Xml.Serialization.XmlElementAttribute" /> objects.</returns>
	public XmlElementAttributes XmlElements => xmlElements;

	/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes an enumeration member.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlEnumAttribute" /> that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes an enumeration member.</returns>
	public XmlEnumAttribute XmlEnum
	{
		get
		{
			return xmlEnum;
		}
		set
		{
			xmlEnum = value;
		}
	}

	/// <summary>Gets or sets a value that specifies whether or not the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or public read/write property.</summary>
	/// <returns>
	///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must not serialize the field or property; otherwise, <see langword="false" />.</returns>
	public bool XmlIgnore
	{
		get
		{
			return xmlIgnore;
		}
		set
		{
			xmlIgnore = value;
		}
	}

	/// <summary>Gets or sets a value that specifies whether to keep all namespace declarations when an object containing a member that returns an <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> object is overridden.</summary>
	/// <returns>
	///     <see langword="true" /> if the namespace declarations should be kept; otherwise, <see langword="false" />.</returns>
	public bool Xmlns
	{
		get
		{
			return xmlns;
		}
		set
		{
			xmlns = value;
		}
	}

	/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a class as an XML root element.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that overrides a class attributed as an XML root element.</returns>
	public XmlRootAttribute XmlRoot
	{
		get
		{
			return xmlRoot;
		}
		set
		{
			xmlRoot = value;
		}
	}

	/// <summary>Gets or sets an object that instructs the <see cref="T:System.Xml.Serialization.XmlSerializer" /> to serialize a public field or public read/write property as XML text.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlTextAttribute" /> that overrides the default serialization of a public property or field.</returns>
	public XmlTextAttribute XmlText
	{
		get
		{
			return xmlText;
		}
		set
		{
			xmlText = value;
		}
	}

	/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a class to which the <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> has been applied.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> that overrides an <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> applied to a class declaration.</returns>
	public XmlTypeAttribute XmlType
	{
		get
		{
			return xmlType;
		}
		set
		{
			xmlType = value;
		}
	}

	internal int? Order
	{
		get
		{
			int? result = null;
			if (XmlElements.Count > 0)
			{
				result = XmlElements.Order;
			}
			else if (XmlArray != null)
			{
				result = XmlArray.Order;
			}
			else if (XmlAnyElements.Count > 0)
			{
				result = XmlAnyElements.Order;
			}
			return result;
		}
	}

	internal int SortableOrder
	{
		get
		{
			if (!Order.HasValue)
			{
				return int.MinValue;
			}
			return Order.Value;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAttributes" /> class.</summary>
	public XmlAttributes()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAttributes" /> class and customizes how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes and deserializes an object. </summary>
	/// <param name="provider">A class that can provide alternative implementations of attributes that control XML serialization.</param>
	public XmlAttributes(ICustomAttributeProvider provider)
	{
		object[] customAttributes = provider.GetCustomAttributes(inherit: false);
		foreach (object obj in customAttributes)
		{
			if (obj is XmlAnyAttributeAttribute)
			{
				xmlAnyAttribute = (XmlAnyAttributeAttribute)obj;
			}
			else if (obj is XmlAnyElementAttribute)
			{
				xmlAnyElements.Add((XmlAnyElementAttribute)obj);
			}
			else if (obj is XmlArrayAttribute)
			{
				xmlArray = (XmlArrayAttribute)obj;
			}
			else if (obj is XmlArrayItemAttribute)
			{
				xmlArrayItems.Add((XmlArrayItemAttribute)obj);
			}
			else if (obj is XmlAttributeAttribute)
			{
				xmlAttribute = (XmlAttributeAttribute)obj;
			}
			else if (obj is XmlChoiceIdentifierAttribute)
			{
				xmlChoiceIdentifier = (XmlChoiceIdentifierAttribute)obj;
			}
			else if (obj is DefaultValueAttribute)
			{
				xmlDefaultValue = ((DefaultValueAttribute)obj).Value;
			}
			else if (obj is XmlElementAttribute)
			{
				xmlElements.Add((XmlElementAttribute)obj);
			}
			else if (obj is XmlEnumAttribute)
			{
				xmlEnum = (XmlEnumAttribute)obj;
			}
			else if (obj is XmlIgnoreAttribute)
			{
				xmlIgnore = true;
			}
			else if (obj is XmlNamespaceDeclarationsAttribute)
			{
				xmlns = true;
			}
			else if (obj is XmlRootAttribute)
			{
				xmlRoot = (XmlRootAttribute)obj;
			}
			else if (obj is XmlTextAttribute)
			{
				xmlText = (XmlTextAttribute)obj;
			}
			else if (obj is XmlTypeAttribute)
			{
				xmlType = (XmlTypeAttribute)obj;
			}
		}
		if (xmlIgnore)
		{
			xmlAnyAttribute = null;
			xmlAnyElements.Clear();
			xmlArray = null;
			xmlArrayItems.Clear();
			xmlAttribute = null;
			xmlChoiceIdentifier = null;
			xmlDefaultValue = null;
			xmlElements.Clear();
			xmlEnum = null;
			xmlns = false;
			xmlRoot = null;
			xmlText = null;
			xmlType = null;
		}
	}

	internal void AddKeyHash(StringBuilder sb)
	{
		sb.Append("XA ");
		KeyHelper.AddField(sb, 1, xmlIgnore);
		KeyHelper.AddField(sb, 2, xmlns);
		KeyHelper.AddField(sb, 3, xmlAnyAttribute != null);
		xmlAnyElements.AddKeyHash(sb);
		xmlArrayItems.AddKeyHash(sb);
		xmlElements.AddKeyHash(sb);
		if (xmlArray != null)
		{
			xmlArray.AddKeyHash(sb);
		}
		if (xmlAttribute != null)
		{
			xmlAttribute.AddKeyHash(sb);
		}
		if (xmlDefaultValue == null)
		{
			sb.Append("n");
		}
		else if (!(xmlDefaultValue is DBNull))
		{
			string text = XmlCustomFormatter.ToXmlString(TypeTranslator.GetTypeData(xmlDefaultValue.GetType()), xmlDefaultValue);
			sb.Append("v" + text);
		}
		if (xmlEnum != null)
		{
			xmlEnum.AddKeyHash(sb);
		}
		if (xmlRoot != null)
		{
			xmlRoot.AddKeyHash(sb);
		}
		if (xmlText != null)
		{
			xmlText.AddKeyHash(sb);
		}
		if (xmlType != null)
		{
			xmlType.AddKeyHash(sb);
		}
		if (xmlChoiceIdentifier != null)
		{
			xmlChoiceIdentifier.AddKeyHash(sb);
		}
		sb.Append("|");
	}
}
