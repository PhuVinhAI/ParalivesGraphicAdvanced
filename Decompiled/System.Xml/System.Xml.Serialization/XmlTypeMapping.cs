using System.Collections;
using Unity;

namespace System.Xml.Serialization;

/// <summary>Contains a mapping of one type to another.</summary>
public class XmlTypeMapping : XmlMapping
{
	private string xmlType;

	private string xmlTypeNamespace;

	private TypeData type;

	private XmlTypeMapping baseMap;

	private bool multiReferenceType;

	private bool isSimpleType;

	private string documentation;

	private bool includeInSchema;

	private bool isNullable;

	private bool isAny;

	private ArrayList _derivedTypes;

	/// <summary>The fully qualified type name that includes the namespace (or namespaces) and type.</summary>
	/// <returns>The fully qualified type name.</returns>
	public string TypeFullName => type.FullTypeName;

	/// <summary>Gets the type name of the mapped object.</summary>
	/// <returns>The type name of the mapped object.</returns>
	public string TypeName => type.TypeName;

	/// <summary>Gets the XML element name of the mapped object.</summary>
	/// <returns>The XML element name of the mapped object. The default is the class name of the object.</returns>
	public string XsdTypeName => XmlType;

	/// <summary>Gets the XML namespace of the mapped object.</summary>
	/// <returns>The XML namespace of the mapped object. The default is an empty string ("").</returns>
	public string XsdTypeNamespace => XmlTypeNamespace;

	internal TypeData TypeData => type;

	internal string XmlType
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

	internal string XmlTypeNamespace
	{
		get
		{
			return xmlTypeNamespace ?? string.Empty;
		}
		set
		{
			xmlTypeNamespace = value;
		}
	}

	internal bool HasXmlTypeNamespace => xmlTypeNamespace != null;

	internal ArrayList DerivedTypes
	{
		get
		{
			return _derivedTypes;
		}
		set
		{
			_derivedTypes = value;
		}
	}

	internal bool MultiReferenceType
	{
		get
		{
			return multiReferenceType;
		}
		set
		{
			multiReferenceType = value;
		}
	}

	internal XmlTypeMapping BaseMap
	{
		get
		{
			return baseMap;
		}
		set
		{
			baseMap = value;
		}
	}

	internal bool IsSimpleType
	{
		get
		{
			return isSimpleType;
		}
		set
		{
			isSimpleType = value;
		}
	}

	internal string Documentation
	{
		get
		{
			return documentation;
		}
		set
		{
			documentation = value;
		}
	}

	internal bool IncludeInSchema
	{
		get
		{
			return includeInSchema;
		}
		set
		{
			includeInSchema = value;
		}
	}

	internal bool IsNullable
	{
		get
		{
			return isNullable;
		}
		set
		{
			isNullable = value;
		}
	}

	internal bool IsAny
	{
		get
		{
			return isAny;
		}
		set
		{
			isAny = value;
		}
	}

	internal XmlTypeMapping(string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace)
	{
		isNullable = true;
		_derivedTypes = new ArrayList();
		base._002Ector(elementName, ns);
		type = typeData;
		this.xmlType = xmlType;
		this.xmlTypeNamespace = xmlTypeNamespace;
	}

	internal XmlTypeMapping GetRealTypeMap(Type objectType)
	{
		if (TypeData.SchemaType == SchemaTypes.Enum)
		{
			return this;
		}
		if (TypeData.Type == objectType)
		{
			return this;
		}
		for (int i = 0; i < _derivedTypes.Count; i++)
		{
			XmlTypeMapping xmlTypeMapping = (XmlTypeMapping)_derivedTypes[i];
			if (xmlTypeMapping.TypeData.Type == objectType)
			{
				return xmlTypeMapping;
			}
		}
		return null;
	}

	internal XmlTypeMapping GetRealElementMap(string name, string ens)
	{
		if (xmlType == name && XmlTypeNamespace == ens)
		{
			return this;
		}
		foreach (XmlTypeMapping derivedType in _derivedTypes)
		{
			if (derivedType.xmlType == name && derivedType.XmlTypeNamespace == ens)
			{
				return derivedType;
			}
		}
		return null;
	}

	internal void UpdateRoot(XmlQualifiedName qname)
	{
		if (qname != null)
		{
			_elementName = qname.Name;
			_namespace = qname.Namespace;
		}
	}

	internal XmlTypeMapping()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
