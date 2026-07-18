using System.Collections;
using System.Security.Policy;

namespace System.Xml.Serialization;

/// <summary>Creates typed versions of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> for more efficient serialization.</summary>
public class XmlSerializerFactory
{
	private static Hashtable serializersBySource = new Hashtable();

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerFactory" /> class. </summary>
	public XmlSerializerFactory()
	{
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializerFactory" /> class that is used to serialize the specified type.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that is specifically created to serialize the specified type.</returns>
	public XmlSerializer CreateSerializer(Type type)
	{
		return CreateSerializer(type, null, null, null, null);
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializerFactory" /> class using an object that maps one type to another.</summary>
	/// <param name="xmlTypeMapping">An <see cref="T:System.Xml.Serialization.XmlTypeMapping" /> that maps one type to another.</param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that is specifically created to serialize the mapped type.</returns>
	public XmlSerializer CreateSerializer(XmlTypeMapping xmlTypeMapping)
	{
		lock (serializersBySource)
		{
			XmlSerializer xmlSerializer = (XmlSerializer)serializersBySource[xmlTypeMapping.Source];
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(xmlTypeMapping);
				serializersBySource[xmlTypeMapping.Source] = xmlSerializer;
			}
			return xmlSerializer;
		}
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML document instances, and vice versa. Each object to be serialized can itself contain instances of classes, which this overload can override with other classes. This overload also specifies the default namespace for all the XML elements, and the class to use as the XML root element.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize.</param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that extends or overrides the behavior of the class specified in the type parameter.</param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize.</param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that defines the XML root element properties.</param>
	/// <param name="defaultNamespace">The default namespace of all XML elements in the XML document.</param>
	/// <param name="location">The path that specifies the location of the types.</param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.
	///
	///
	///   </returns>
	public XmlSerializer CreateSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace, string location)
	{
		return CreateSerializer(type, overrides, extraTypes, root, defaultNamespace, location, null);
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializerFactory" /> class that is used to serialize the specified type and namespace.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
	/// <param name="defaultNamespace">The default namespace to use for all the XML elements. </param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that is specifically created to serialize the specified type.</returns>
	public XmlSerializer CreateSerializer(Type type, string defaultNamespace)
	{
		return CreateSerializer(type, null, null, null, defaultNamespace);
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializerFactory" /> class that is used to serialize the specified type. If a property or field returns an array, the <paramref name="extraTypes" /> parameter specifies objects that can be inserted into the array.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize.</param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
	public XmlSerializer CreateSerializer(Type type, Type[] extraTypes)
	{
		return CreateSerializer(type, null, extraTypes, null, null);
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and vice versa. Each object to be serialized can itself contain instances of classes, which this overload can override with other classes.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that contains fields that override the default serialization behavior.</param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
	public XmlSerializer CreateSerializer(Type type, XmlAttributeOverrides overrides)
	{
		return CreateSerializer(type, overrides, null, null, null);
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and vice versa. Specifies the object that represents the XML root element.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that represents the XML root element.</param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
	public XmlSerializer CreateSerializer(Type type, XmlRootAttribute root)
	{
		return CreateSerializer(type, null, null, root, null);
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML document instances, and vice versa. Each object to be serialized can itself contain instances of classes, which this overload can override with other classes. This overload also specifies the default namespace for all the XML elements, and the class to use as the XML root element.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that contains fields that override the default serialization behavior.</param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize.</param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that represents the XML root element.</param>
	/// <param name="defaultNamespace">The default namespace of all XML elements in the XML document. </param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
	public XmlSerializer CreateSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace)
	{
		XmlTypeSerializationSource key = new XmlTypeSerializationSource(type, root, overrides, defaultNamespace, extraTypes);
		lock (serializersBySource)
		{
			XmlSerializer xmlSerializer = (XmlSerializer)serializersBySource[key];
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(type, overrides, extraTypes, root, defaultNamespace);
				serializersBySource[xmlSerializer.Mapping.Source] = xmlSerializer;
			}
			return xmlSerializer;
		}
	}

	/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML document instances, and vice versa. Each object to be serialized can itself contain instances of classes, which this overload can override with other classes. This overload also specifies the default namespace for all the XML elements, and the class to use as the XML root element.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize.</param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that extends or overrides the behavior of the class specified in the type parameter.</param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize.</param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that defines the XML root element properties.</param>
	/// <param name="defaultNamespace">The default namespace of all XML elements in the XML document.</param>
	/// <param name="location">The path that specifies the location of the types.</param>
	/// <param name="evidence">An instance of the <see cref="T:System.Security.Policy.Evidence" /> class that contains credentials needed to access types.</param>
	/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
	[System.MonoTODO]
	public XmlSerializer CreateSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace, string location, Evidence evidence)
	{
		throw new NotImplementedException();
	}
}
