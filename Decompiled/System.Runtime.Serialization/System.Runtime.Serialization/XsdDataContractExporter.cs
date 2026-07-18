using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;

namespace System.Runtime.Serialization;

/// <summary>Allows the transformation of a set of .NET Framework types that are used in data contracts into an XML schema file (.xsd).</summary>
public class XsdDataContractExporter
{
	/// <summary>Gets or sets an <see cref="T:System.Runtime.Serialization.ExportOptions" /> that contains options that can be set for the export operation.</summary>
	/// <returns>An <see cref="T:System.Runtime.Serialization.ExportOptions" /> that contains options used to customize how types are exported to schemas.</returns>
	public ExportOptions Options
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Gets the collection of exported XML schemas.</summary>
	/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSet" /> that contains the schemas transformed from the set of common language runtime (CLR) types after calling the <see cref="Overload:System.Runtime.Serialization.XsdDataContractExporter.Export" /> method.</returns>
	public XmlSchemaSet Schemas
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.XsdDataContractExporter" /> class.</summary>
	public XsdDataContractExporter()
	{
		throw new NotImplementedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.XsdDataContractExporter" /> class with the specified set of schemas.</summary>
	/// <param name="schemas">An <see cref="T:System.Xml.Schema.XmlSchemaSet" /> that contains the schemas to be exported.</param>
	public XsdDataContractExporter(XmlSchemaSet schemas)
	{
		throw new NotImplementedException();
	}

	/// <summary>Gets a value that indicates whether the set of .common language runtime (CLR) types contained in a set of assemblies can be exported.</summary>
	/// <param name="assemblies">A <see cref="T:System.Collections.Generic.ICollection`1" /> of <see cref="T:System.Reflection.Assembly" /> that contains the assemblies with the types to export.</param>
	/// <returns>
	///   <see langword="true" /> if the types can be exported; otherwise, <see langword="false" />.</returns>
	public bool CanExport(ICollection<Assembly> assemblies)
	{
		throw new NotImplementedException();
	}

	/// <summary>Gets a value that indicates whether the set of .common language runtime (CLR) types contained in a <see cref="T:System.Collections.Generic.ICollection`1" /> can be exported.</summary>
	/// <param name="types">A <see cref="T:System.Collections.Generic.ICollection`1" /> that contains the specified types to export.</param>
	/// <returns>
	///   <see langword="true" /> if the types can be exported; otherwise, <see langword="false" />.</returns>
	public bool CanExport(ICollection<Type> types)
	{
		throw new NotImplementedException();
	}

	/// <summary>Gets a value that indicates whether the specified common language runtime (CLR) type can be exported.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to export.</param>
	/// <returns>
	///   <see langword="true" /> if the type can be exported; otherwise, <see langword="false" />.</returns>
	public bool CanExport(Type type)
	{
		throw new NotImplementedException();
	}

	/// <summary>Transforms the types contained in the specified collection of assemblies.</summary>
	/// <param name="assemblies">A <see cref="T:System.Collections.Generic.ICollection`1" /> (of <see cref="T:System.Reflection.Assembly" />) that contains the types to export.</param>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="assemblies" /> argument is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">An <see cref="T:System.Reflection.Assembly" /> in the collection is <see langword="null" />.</exception>
	public void Export(ICollection<Assembly> assemblies)
	{
		throw new NotImplementedException();
	}

	/// <summary>Transforms the types contained in the <see cref="T:System.Collections.Generic.ICollection`1" /> passed to this method.</summary>
	/// <param name="types">A  <see cref="T:System.Collections.Generic.ICollection`1" /> (of <see cref="T:System.Type" />) that contains the types to export.</param>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="types" /> argument is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">A type in the collection is <see langword="null" />.</exception>
	public void Export(ICollection<Type> types)
	{
		throw new NotImplementedException();
	}

	/// <summary>Transforms the specified .NET Framework type into an XML schema definition language (XSD) schema.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to transform into an XML schema.</param>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> argument is <see langword="null" />.</exception>
	public void Export(Type type)
	{
		throw new NotImplementedException();
	}

	/// <summary>Returns the top-level name and namespace for the <see cref="T:System.Type" />.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to query.</param>
	/// <returns>The <see cref="T:System.Xml.XmlQualifiedName" /> that represents the top-level name and namespace for this <see cref="T:System.Type" />, which is written to the stream when writing this object.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> argument is <see langword="null" />.</exception>
	public XmlQualifiedName GetRootElementName(Type type)
	{
		throw new NotImplementedException();
	}

	/// <summary>Returns the XML schema type for the specified type.</summary>
	/// <param name="type">The type to return a schema for.</param>
	/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> that contains the XML schema.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> argument is <see langword="null" />.</exception>
	public XmlSchemaType GetSchemaType(Type type)
	{
		throw new NotImplementedException();
	}

	/// <summary>Returns the contract name and contract namespace for the <see cref="T:System.Type" />.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> that was exported.</param>
	/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> that represents the contract name of the type and its namespace.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> argument is <see langword="null" />.</exception>
	public XmlQualifiedName GetSchemaTypeName(Type type)
	{
		throw new NotImplementedException();
	}
}
