using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace System.Xml.Serialization;

/// <summary>Represents a collection of attribute objects that control how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes and deserializes SOAP methods.</summary>
public class SoapAttributes
{
	private SoapAttributeAttribute soapAttribute;

	private object soapDefaultValue = DBNull.Value;

	private SoapElementAttribute soapElement;

	private SoapEnumAttribute soapEnum;

	private bool soapIgnore;

	private SoapTypeAttribute soapType;

	/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.SoapAttributeAttribute" /> to override.</summary>
	/// <returns>A <see cref="T:System.Xml.Serialization.SoapAttributeAttribute" /> that overrides the behavior of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> when the member is serialized.</returns>
	public SoapAttributeAttribute SoapAttribute
	{
		get
		{
			return soapAttribute;
		}
		set
		{
			soapAttribute = value;
		}
	}

	/// <summary>Gets or sets the default value of an XML element or attribute.</summary>
	/// <returns>An object that represents the default value of an XML element or attribute.</returns>
	public object SoapDefaultValue
	{
		get
		{
			return soapDefaultValue;
		}
		set
		{
			soapDefaultValue = value;
		}
	}

	/// <summary>Gets or sets a <see cref="T:System.Xml.Serialization.SoapElementAttribute" /> to override.</summary>
	/// <returns>The <see cref="T:System.Xml.Serialization.SoapElementAttribute" /> to override.</returns>
	public SoapElementAttribute SoapElement
	{
		get
		{
			return soapElement;
		}
		set
		{
			soapElement = value;
		}
	}

	/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a SOAP enumeration.</summary>
	/// <returns>An object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes an enumeration member.</returns>
	public SoapEnumAttribute SoapEnum
	{
		get
		{
			return soapEnum;
		}
		set
		{
			soapEnum = value;
		}
	}

	/// <summary>Gets or sets a value that specifies whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or property as encoded SOAP XML.</summary>
	/// <returns>
	///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must not serialize the field or property; otherwise, <see langword="false" />.</returns>
	public bool SoapIgnore
	{
		get
		{
			return soapIgnore;
		}
		set
		{
			soapIgnore = value;
		}
	}

	/// <summary>Gets or sets an object that instructs the <see cref="T:System.Xml.Serialization.XmlSerializer" /> how to serialize an object type into encoded SOAP XML.</summary>
	/// <returns>A <see cref="T:System.Xml.Serialization.SoapTypeAttribute" /> that either overrides a <see cref="T:System.Xml.Serialization.SoapTypeAttribute" /> applied to a class declaration, or is applied to a class declaration.</returns>
	public SoapTypeAttribute SoapType
	{
		get
		{
			return soapType;
		}
		set
		{
			soapType = value;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.SoapAttributes" /> class.</summary>
	public SoapAttributes()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.SoapAttributes" /> class using the specified custom type.</summary>
	/// <param name="provider">Any object that implements the <see cref="T:System.Reflection.ICustomAttributeProvider" /> interface, such as the <see cref="T:System.Type" /> class.</param>
	public SoapAttributes(ICustomAttributeProvider provider)
	{
		object[] customAttributes = provider.GetCustomAttributes(inherit: false);
		foreach (object obj in customAttributes)
		{
			if (obj is SoapAttributeAttribute)
			{
				soapAttribute = (SoapAttributeAttribute)obj;
			}
			else if (obj is DefaultValueAttribute)
			{
				soapDefaultValue = ((DefaultValueAttribute)obj).Value;
			}
			else if (obj is SoapElementAttribute)
			{
				soapElement = (SoapElementAttribute)obj;
			}
			else if (obj is SoapEnumAttribute)
			{
				soapEnum = (SoapEnumAttribute)obj;
			}
			else if (obj is SoapIgnoreAttribute)
			{
				soapIgnore = true;
			}
			else if (obj is SoapTypeAttribute)
			{
				soapType = (SoapTypeAttribute)obj;
			}
		}
	}

	internal void AddKeyHash(StringBuilder sb)
	{
		sb.Append("SA ");
		if (soapIgnore)
		{
			sb.Append('i');
		}
		if (soapAttribute != null)
		{
			soapAttribute.AddKeyHash(sb);
		}
		if (soapElement != null)
		{
			soapElement.AddKeyHash(sb);
		}
		if (soapEnum != null)
		{
			soapEnum.AddKeyHash(sb);
		}
		if (soapType != null)
		{
			soapType.AddKeyHash(sb);
		}
		if (soapDefaultValue == null)
		{
			sb.Append("n");
		}
		else if (!(soapDefaultValue is DBNull))
		{
			string text = XmlCustomFormatter.ToXmlString(TypeTranslator.GetTypeData(soapDefaultValue.GetType()), soapDefaultValue);
			sb.Append("v" + text);
		}
		sb.Append("|");
	}
}
