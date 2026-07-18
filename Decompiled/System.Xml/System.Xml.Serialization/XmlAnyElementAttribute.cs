using System.Text;

namespace System.Xml.Serialization;

/// <summary>Specifies that the member (a field that returns an array of <see cref="T:System.Xml.XmlElement" /> or <see cref="T:System.Xml.XmlNode" /> objects) contains objects that represent any XML element that has no corresponding member in the object being serialized or deserialized.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
public class XmlAnyElementAttribute : Attribute
{
	private string elementName;

	private string ns;

	private bool isNamespaceSpecified;

	private int order = -1;

	/// <summary>Gets or sets the XML element name.</summary>
	/// <returns>The name of the XML element.</returns>
	/// <exception cref="T:System.InvalidOperationException">The element name of an array member does not match the element name specified by the <see cref="P:System.Xml.Serialization.XmlAnyElementAttribute.Name" /> property. </exception>
	public string Name
	{
		get
		{
			if (elementName == null)
			{
				return string.Empty;
			}
			return elementName;
		}
		set
		{
			elementName = value;
		}
	}

	/// <summary>Gets or sets the XML namespace generated in the XML document.</summary>
	/// <returns>An XML namespace.</returns>
	public string Namespace
	{
		get
		{
			return ns;
		}
		set
		{
			isNamespaceSpecified = true;
			ns = value;
		}
	}

	internal bool NamespaceSpecified => isNamespaceSpecified;

	[System.MonoTODO]
	internal bool IsNullableSpecified { get; set; }

	/// <summary>Gets or sets the explicit order in which the elements are serialized or deserialized.</summary>
	/// <returns>The order of the code generation.</returns>
	public int Order
	{
		get
		{
			return order;
		}
		set
		{
			order = value;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class.</summary>
	public XmlAnyElementAttribute()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class and specifies the XML element name generated in the XML document.</summary>
	/// <param name="name">The name of the XML element that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates. </param>
	public XmlAnyElementAttribute(string name)
	{
		elementName = name;
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class and specifies the XML element name generated in the XML document and its XML namespace.</summary>
	/// <param name="name">The name of the XML element that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates. </param>
	/// <param name="ns">The XML namespace of the XML element. </param>
	public XmlAnyElementAttribute(string name, string ns)
	{
		elementName = name;
		this.ns = ns;
	}

	internal void AddKeyHash(StringBuilder sb)
	{
		sb.Append("XAEA ");
		KeyHelper.AddField(sb, 1, ns);
		KeyHelper.AddField(sb, 2, elementName);
		sb.Append('|');
	}
}
