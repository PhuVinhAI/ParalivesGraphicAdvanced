using System.CodeDom.Compiler;
using System.Xml.Schema;
using Unity;

namespace System.Xml.Serialization;

/// <summary>Maps a code entity in a .NET Framework Web service method to an element in a Web Services Description Language (WSDL) message.</summary>
public class XmlMemberMapping
{
	private XmlTypeMapMember _mapMember;

	private string _elementName;

	private string _memberName;

	private string _namespace;

	private string _typeNamespace;

	private XmlSchemaForm _form;

	/// <summary>Gets or sets a value that indicates whether the .NET Framework type maps to an XML element or attribute of any type. </summary>
	/// <returns>
	///     <see langword="true" />, if the type maps to an XML any element or attribute; otherwise, <see langword="false" />.</returns>
	public bool Any => _mapMember is XmlTypeMapMemberAnyElement;

	/// <summary>Gets the unqualified name of the XML element declaration that applies to this mapping. </summary>
	/// <returns>The unqualified name of the XML element declaration that applies to this mapping.</returns>
	public string ElementName => _elementName;

	/// <summary>Gets the name of the Web service method member that is represented by this mapping. </summary>
	/// <returns>The name of the Web service method member represented by this mapping.</returns>
	public string MemberName => _memberName;

	/// <summary>Gets the XML namespace that applies to this mapping. </summary>
	/// <returns>The XML namespace that applies to this mapping.</returns>
	public string Namespace => _namespace;

	/// <summary>Gets the fully qualified type name of the .NET Framework type for this mapping. </summary>
	/// <returns>The fully qualified type name of the .NET Framework type for this mapping.</returns>
	public string TypeFullName => _mapMember.TypeData.FullTypeName;

	/// <summary>Gets the type name of the .NET Framework type for this mapping. </summary>
	/// <returns>The type name of the .NET Framework type for this mapping.</returns>
	public string TypeName => _mapMember.TypeData.XmlType;

	/// <summary>Gets the namespace of the .NET Framework type for this mapping.</summary>
	/// <returns>The namespace of the .NET Framework type for this mapping.</returns>
	public string TypeNamespace => _typeNamespace;

	internal XmlTypeMapMember TypeMapMember => _mapMember;

	internal XmlSchemaForm Form => _form;

	/// <summary>Gets the XML element name as it appears in the service description document.</summary>
	/// <returns>The XML element name.</returns>
	public string XsdElementName => _mapMember.Name;

	/// <summary>Gets a value that indicates whether the accompanying field in the .NET Framework type has a value specified.</summary>
	/// <returns>
	///     <see langword="true" />, if the accompanying field has a value specified; otherwise, <see langword="false" />.</returns>
	public bool CheckSpecified => _mapMember.IsOptionalValueType;

	internal XmlMemberMapping(string memberName, string defaultNamespace, XmlTypeMapMember mapMem, bool encodedFormat)
	{
		_mapMember = mapMem;
		_memberName = memberName;
		if (mapMem is XmlTypeMapMemberAnyElement)
		{
			XmlTypeMapMemberAnyElement xmlTypeMapMemberAnyElement = (XmlTypeMapMemberAnyElement)mapMem;
			XmlTypeMapElementInfo xmlTypeMapElementInfo = (XmlTypeMapElementInfo)xmlTypeMapMemberAnyElement.ElementInfo[xmlTypeMapMemberAnyElement.ElementInfo.Count - 1];
			_elementName = xmlTypeMapElementInfo.ElementName;
			_namespace = xmlTypeMapElementInfo.Namespace;
			if (xmlTypeMapElementInfo.MappedType != null)
			{
				_typeNamespace = xmlTypeMapElementInfo.MappedType.Namespace;
			}
			else
			{
				_typeNamespace = "";
			}
		}
		else if (mapMem is XmlTypeMapMemberElement)
		{
			XmlTypeMapElementInfo xmlTypeMapElementInfo2 = (XmlTypeMapElementInfo)((XmlTypeMapMemberElement)mapMem).ElementInfo[0];
			_elementName = xmlTypeMapElementInfo2.ElementName;
			if (encodedFormat)
			{
				_namespace = defaultNamespace;
				if (xmlTypeMapElementInfo2.MappedType != null)
				{
					_typeNamespace = "";
				}
				else
				{
					_typeNamespace = xmlTypeMapElementInfo2.DataTypeNamespace;
				}
			}
			else
			{
				_namespace = xmlTypeMapElementInfo2.Namespace;
				if (xmlTypeMapElementInfo2.MappedType != null)
				{
					_typeNamespace = xmlTypeMapElementInfo2.MappedType.Namespace;
				}
				else
				{
					_typeNamespace = "";
				}
				_form = xmlTypeMapElementInfo2.Form;
			}
		}
		else
		{
			_elementName = _memberName;
			_namespace = "";
		}
		if (_form == XmlSchemaForm.None)
		{
			_form = XmlSchemaForm.Qualified;
		}
	}

	internal XmlMemberMapping()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns the name of the type associated with the specified <see cref="T:System.CodeDom.Compiler.CodeDomProvider" />.</summary>
	/// <param name="codeProvider">A <see cref="T:System.CodeDom.Compiler.CodeDomProvider" />  that contains the name of the type.</param>
	/// <returns>The name of the type.</returns>
	public string GenerateTypeName(CodeDomProvider codeProvider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
