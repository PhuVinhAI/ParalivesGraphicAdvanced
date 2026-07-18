using System.Text;

namespace System.Xml.Serialization;

/// <summary>Provides mappings between code entities in .NET Framework Web service methods and the content of Web Services Description Language (WSDL) messages that are defined for SOAP Web services. </summary>
public class XmlReflectionMember
{
	private bool isReturnValue;

	private string memberName;

	private Type memberType;

	private bool overrideIsNullable;

	private SoapAttributes soapAttributes;

	private XmlAttributes xmlAttributes;

	private Type declaringType;

	/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlReflectionMember" /> represents a Web service method return value, as opposed to an output parameter. </summary>
	/// <returns>
	///     <see langword="true" />, if the member represents a Web service return value; otherwise, <see langword="false" />.</returns>
	public bool IsReturnValue
	{
		get
		{
			return isReturnValue;
		}
		set
		{
			isReturnValue = value;
		}
	}

	/// <summary>Gets or sets the name of the Web service method member for this mapping. </summary>
	/// <returns>The name of the Web service method.</returns>
	public string MemberName
	{
		get
		{
			return memberName;
		}
		set
		{
			memberName = value;
		}
	}

	/// <summary>Gets or sets the type of the Web service method member code entity that is represented by this mapping. </summary>
	/// <returns>The <see cref="T:System.Type" /> of the Web service method member code entity that is represented by this mapping.</returns>
	public Type MemberType
	{
		get
		{
			return memberType;
		}
		set
		{
			memberType = value;
		}
	}

	/// <summary>Gets or sets a value that indicates that the value of the corresponding XML element definition's isNullable attribute is <see langword="false" />.</summary>
	/// <returns>
	///     <see langword="True" /> to override the <see cref="P:System.Xml.Serialization.XmlElementAttribute.IsNullable" /> property; otherwise, <see langword="false" />.</returns>
	public bool OverrideIsNullable
	{
		get
		{
			return overrideIsNullable;
		}
		set
		{
			overrideIsNullable = value;
		}
	}

	/// <summary>Gets or sets a <see cref="T:System.Xml.Serialization.SoapAttributes" /> with the collection of SOAP-related attributes that have been applied to the member code entity. </summary>
	/// <returns>A <see cref="T:System.Xml.Serialization.SoapAttributes" /> that contains the objects that represent SOAP attributes applied to the member.</returns>
	public SoapAttributes SoapAttributes
	{
		get
		{
			if (soapAttributes == null)
			{
				soapAttributes = new SoapAttributes();
			}
			return soapAttributes;
		}
		set
		{
			soapAttributes = value;
		}
	}

	/// <summary>Gets or sets an <see cref="T:System.Xml.Serialization.XmlAttributes" /> with the collection of <see cref="T:System.Xml.Serialization.XmlSerializer" />-related attributes that have been applied to the member code entity. </summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributes" /> that represents XML attributes that have been applied to the member code.</returns>
	public XmlAttributes XmlAttributes
	{
		get
		{
			if (xmlAttributes == null)
			{
				xmlAttributes = new XmlAttributes();
			}
			return xmlAttributes;
		}
		set
		{
			xmlAttributes = value;
		}
	}

	internal Type DeclaringType
	{
		get
		{
			return declaringType;
		}
		set
		{
			declaringType = value;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlReflectionMember" /> class. </summary>
	public XmlReflectionMember()
	{
	}

	internal XmlReflectionMember(string name, Type type, XmlAttributes attributes)
	{
		memberName = name;
		memberType = type;
		xmlAttributes = attributes;
	}

	internal XmlReflectionMember(string name, Type type, SoapAttributes attributes)
	{
		memberName = name;
		memberType = type;
		soapAttributes = attributes;
	}

	internal void AddKeyHash(StringBuilder sb)
	{
		sb.Append("XRM ");
		KeyHelper.AddField(sb, 1, isReturnValue);
		KeyHelper.AddField(sb, 1, memberName);
		KeyHelper.AddField(sb, 1, memberType);
		KeyHelper.AddField(sb, 1, overrideIsNullable);
		if (soapAttributes != null)
		{
			soapAttributes.AddKeyHash(sb);
		}
		if (xmlAttributes != null)
		{
			xmlAttributes.AddKeyHash(sb);
		}
		sb.Append('|');
	}
}
