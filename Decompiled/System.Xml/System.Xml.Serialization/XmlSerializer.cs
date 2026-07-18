using System.CodeDom.Compiler;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using Unity;

namespace System.Xml.Serialization;

/// <summary>Serializes and deserializes objects into and from XML documents. The <see cref="T:System.Xml.Serialization.XmlSerializer" /> enables you to control how objects are encoded into XML.</summary>
public class XmlSerializer
{
	internal class SerializerData
	{
		public int UsageCount;

		public bool Generated;

		public Type ReaderType;

		public MethodInfo ReaderMethod;

		public Type WriterType;

		public MethodInfo WriterMethod;

		public GenerationBatch Batch;

		public XmlSerializerImplementation Implementation;

		public XmlSerializationReader CreateReader()
		{
			if (ReaderType != null)
			{
				return (XmlSerializationReader)Activator.CreateInstance(ReaderType);
			}
			if (Implementation != null)
			{
				return Implementation.Reader;
			}
			return null;
		}

		public XmlSerializationWriter CreateWriter()
		{
			if (WriterType != null)
			{
				return (XmlSerializationWriter)Activator.CreateInstance(WriterType);
			}
			if (Implementation != null)
			{
				return Implementation.Writer;
			}
			return null;
		}
	}

	internal class GenerationBatch
	{
		public bool Done;

		public XmlMapping[] Maps;

		public SerializerData[] Datas;
	}

	internal const string WsdlNamespace = "http://schemas.xmlsoap.org/wsdl/";

	internal const string EncodingNamespace = "http://schemas.xmlsoap.org/soap/encoding/";

	internal const string WsdlTypesNamespace = "http://microsoft.com/wsdl/types/";

	private static int generationThreshold;

	private static bool backgroundGeneration;

	private static bool deleteTempFiles;

	private static bool generatorFallback;

	private bool customSerializer;

	private XmlMapping typeMapping;

	private SerializerData serializerData;

	private static Hashtable serializerTypes;

	private UnreferencedObjectEventHandler onUnreferencedObject;

	private XmlAttributeEventHandler onUnknownAttribute;

	private XmlElementEventHandler onUnknownElement;

	private XmlNodeEventHandler onUnknownNode;

	private static Encoding DefaultEncoding;

	internal XmlMapping Mapping => typeMapping;

	/// <summary>Occurs when the <see cref="T:System.Xml.Serialization.XmlSerializer" /> encounters an XML attribute of unknown type during deserialization.</summary>
	public event XmlAttributeEventHandler UnknownAttribute
	{
		add
		{
			onUnknownAttribute = (XmlAttributeEventHandler)Delegate.Combine(onUnknownAttribute, value);
		}
		remove
		{
			onUnknownAttribute = (XmlAttributeEventHandler)Delegate.Remove(onUnknownAttribute, value);
		}
	}

	/// <summary>Occurs when the <see cref="T:System.Xml.Serialization.XmlSerializer" /> encounters an XML element of unknown type during deserialization.</summary>
	public event XmlElementEventHandler UnknownElement
	{
		add
		{
			onUnknownElement = (XmlElementEventHandler)Delegate.Combine(onUnknownElement, value);
		}
		remove
		{
			onUnknownElement = (XmlElementEventHandler)Delegate.Remove(onUnknownElement, value);
		}
	}

	/// <summary>Occurs when the <see cref="T:System.Xml.Serialization.XmlSerializer" /> encounters an XML node of unknown type during deserialization.</summary>
	public event XmlNodeEventHandler UnknownNode
	{
		add
		{
			onUnknownNode = (XmlNodeEventHandler)Delegate.Combine(onUnknownNode, value);
		}
		remove
		{
			onUnknownNode = (XmlNodeEventHandler)Delegate.Remove(onUnknownNode, value);
		}
	}

	/// <summary>Occurs during deserialization of a SOAP-encoded XML stream, when the <see cref="T:System.Xml.Serialization.XmlSerializer" /> encounters a recognized type that is not used or is unreferenced.</summary>
	public event UnreferencedObjectEventHandler UnreferencedObject
	{
		add
		{
			onUnreferencedObject = (UnreferencedObjectEventHandler)Delegate.Combine(onUnreferencedObject, value);
		}
		remove
		{
			onUnreferencedObject = (UnreferencedObjectEventHandler)Delegate.Remove(onUnreferencedObject, value);
		}
	}

	static XmlSerializer()
	{
		backgroundGeneration = true;
		deleteTempFiles = true;
		generatorFallback = true;
		serializerTypes = new Hashtable();
		DefaultEncoding = Encoding.Default;
		string text = null;
		generationThreshold = -1;
		backgroundGeneration = false;
		deleteTempFiles = text == null || text == "no";
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class.</summary>
	protected XmlSerializer()
	{
		customSerializer = true;
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and deserialize XML documents into objects of the specified type.</summary>
	/// <param name="type">The type of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize. </param>
	public XmlSerializer(Type type)
		: this(type, null, null, null, null)
	{
	}

	/// <summary>Initializes an instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class using an object that maps one type to another.</summary>
	/// <param name="xmlTypeMapping">An <see cref="T:System.Xml.Serialization.XmlTypeMapping" /> that maps one type to another. </param>
	public XmlSerializer(XmlTypeMapping xmlTypeMapping)
	{
		typeMapping = xmlTypeMapping;
	}

	internal XmlSerializer(XmlMapping mapping, SerializerData data)
	{
		typeMapping = mapping;
		serializerData = data;
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and deserialize XML documents into objects of the specified type. Specifies the default namespace for all the XML elements.</summary>
	/// <param name="type">The type of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize. </param>
	/// <param name="defaultNamespace">The default namespace to use for all the XML elements. </param>
	public XmlSerializer(Type type, string defaultNamespace)
		: this(type, null, null, null, defaultNamespace)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and deserialize XML documents into object of a specified type. If a property or field returns an array, the <paramref name="extraTypes" /> parameter specifies objects that can be inserted into the array.</summary>
	/// <param name="type">The type of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize. </param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize. </param>
	public XmlSerializer(Type type, Type[] extraTypes)
		: this(type, null, extraTypes, null, null)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of type <see cref="T:System.Object" /> into XML document instances, and deserialize XML document instances into objects of type <see cref="T:System.Object" />. Each object to be serialized can itself contain instances of classes, which this overload overrides with other classes. This overload also specifies the default namespace for all the XML elements and the class to use as the XML root element.</summary>
	/// <param name="type">The type of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize.</param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that extends or overrides the behavior of the class specified in the <paramref name="type" /> parameter.</param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize.</param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that defines the XML root element properties.</param>
	/// <param name="defaultNamespace">The default namespace of all XML elements in the XML document.</param>
	/// <param name="location">The location of the types.</param>
	public XmlSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace, string location)
		: this(type, overrides, extraTypes, root, defaultNamespace, location, null)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and deserialize XML documents into objects of the specified type. Each object to be serialized can itself contain instances of classes, which this overload can override with other classes.</summary>
	/// <param name="type">The type of the object to serialize. </param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" />. </param>
	public XmlSerializer(Type type, XmlAttributeOverrides overrides)
		: this(type, overrides, null, null, null)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and deserialize an XML document into object of the specified type. It also specifies the class to use as the XML root element.</summary>
	/// <param name="type">The type of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize. </param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that represents the XML root element. </param>
	public XmlSerializer(Type type, XmlRootAttribute root)
		: this(type, null, null, root, null)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of type <see cref="T:System.Object" /> into XML document instances, and deserialize XML document instances into objects of type <see cref="T:System.Object" />. Each object to be serialized can itself contain instances of classes, which this overload overrides with other classes. This overload also specifies the default namespace for all the XML elements and the class to use as the XML root element.</summary>
	/// <param name="type">The type of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize. </param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that extends or overrides the behavior of the class specified in the <paramref name="type" /> parameter. </param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize. </param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that defines the XML root element properties. </param>
	/// <param name="defaultNamespace">The default namespace of all XML elements in the XML document. </param>
	public XmlSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		XmlReflectionImporter xmlReflectionImporter = new XmlReflectionImporter(overrides, defaultNamespace);
		if (extraTypes != null)
		{
			foreach (Type type2 in extraTypes)
			{
				xmlReflectionImporter.IncludeType(type2);
			}
		}
		typeMapping = xmlReflectionImporter.ImportTypeMapping(type, root, defaultNamespace);
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML document instances, and deserialize XML document instances into objects of the specified type. This overload allows you to supply other types that can be encountered during a serialization or deserialization operation, as well as a default namespace for all XML elements, the class to use as the XML root element, its location, and credentials required for access.</summary>
	/// <param name="type">The type of the object that this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can serialize.</param>
	/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that extends or overrides the behavior of the class specified in the <paramref name="type" /> parameter.</param>
	/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize.</param>
	/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that defines the XML root element properties.</param>
	/// <param name="defaultNamespace">The default namespace of all XML elements in the XML document.</param>
	/// <param name="location">The location of the types.</param>
	/// <param name="evidence">An instance of the <see cref="T:System.Security.Policy.Evidence" /> class that contains credentials required to access types.</param>
	[System.MonoTODO]
	public XmlSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace, string location, Evidence evidence)
	{
	}

	internal virtual void OnUnknownAttribute(XmlAttributeEventArgs e)
	{
		if (onUnknownAttribute != null)
		{
			onUnknownAttribute(this, e);
		}
	}

	internal virtual void OnUnknownElement(XmlElementEventArgs e)
	{
		if (onUnknownElement != null)
		{
			onUnknownElement(this, e);
		}
	}

	internal virtual void OnUnknownNode(XmlNodeEventArgs e)
	{
		if (onUnknownNode != null)
		{
			onUnknownNode(this, e);
		}
	}

	internal virtual void OnUnreferencedObject(UnreferencedObjectEventArgs e)
	{
		if (onUnreferencedObject != null)
		{
			onUnreferencedObject(this, e);
		}
	}

	/// <summary>Gets a value that indicates whether this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can deserialize a specified XML document.</summary>
	/// <param name="xmlReader">An <see cref="T:System.Xml.XmlReader" /> that points to the document to deserialize. </param>
	/// <returns>
	///     <see langword="true" /> if this <see cref="T:System.Xml.Serialization.XmlSerializer" /> can deserialize the object that the <see cref="T:System.Xml.XmlReader" /> points to; otherwise, <see langword="false" />.</returns>
	public virtual bool CanDeserialize(XmlReader xmlReader)
	{
		xmlReader.MoveToContent();
		if (typeMapping is XmlMembersMapping)
		{
			return true;
		}
		return ((XmlTypeMapping)typeMapping).ElementName == xmlReader.LocalName;
	}

	/// <summary>Returns an object used to read the XML document to be serialized.</summary>
	/// <returns>An <see cref="T:System.Xml.Serialization.XmlSerializationReader" /> used to read the XML document.</returns>
	/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method when the method is not overridden in a descendant class. </exception>
	protected virtual XmlSerializationReader CreateReader()
	{
		throw new NotImplementedException();
	}

	/// <summary>When overridden in a derived class, returns a writer used to serialize the object.</summary>
	/// <returns>An instance that implements the <see cref="T:System.Xml.Serialization.XmlSerializationWriter" /> class.</returns>
	/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method when the method is not overridden in a descendant class. </exception>
	protected virtual XmlSerializationWriter CreateWriter()
	{
		throw new NotImplementedException();
	}

	/// <summary>Deserializes the XML document contained by the specified <see cref="T:System.IO.Stream" />.</summary>
	/// <param name="stream">The <see cref="T:System.IO.Stream" /> that contains the XML document to deserialize. </param>
	/// <returns>The <see cref="T:System.Object" /> being deserialized.</returns>
	public object Deserialize(Stream stream)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(stream);
		xmlTextReader.Normalization = true;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		return Deserialize(xmlTextReader);
	}

	/// <summary>Deserializes the XML document contained by the specified <see cref="T:System.IO.TextReader" />.</summary>
	/// <param name="textReader">The <see cref="T:System.IO.TextReader" /> that contains the XML document to deserialize. </param>
	/// <returns>The <see cref="T:System.Object" /> being deserialized.</returns>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during deserialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	public object Deserialize(TextReader textReader)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(textReader);
		xmlTextReader.Normalization = true;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		return Deserialize(xmlTextReader);
	}

	/// <summary>Deserializes the XML document contained by the specified <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="xmlReader">The <see cref="T:System.Xml.XmlReader" /> that contains the XML document to deserialize. </param>
	/// <returns>The <see cref="T:System.Object" /> being deserialized.</returns>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during deserialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	public object Deserialize(XmlReader xmlReader)
	{
		XmlSerializationReader xmlSerializationReader = ((!customSerializer) ? CreateReader(typeMapping) : CreateReader());
		xmlSerializationReader.Initialize(xmlReader, this);
		return Deserialize(xmlSerializationReader);
	}

	/// <summary>Deserializes the XML document contained by the specified <see cref="T:System.Xml.Serialization.XmlSerializationReader" />.</summary>
	/// <param name="reader">The <see cref="T:System.Xml.Serialization.XmlSerializationReader" /> that contains the XML document to deserialize. </param>
	/// <returns>The deserialized object.</returns>
	/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method when the method is not overridden in a descendant class. </exception>
	protected virtual object Deserialize(XmlSerializationReader reader)
	{
		if (customSerializer)
		{
			throw new NotImplementedException();
		}
		try
		{
			if (reader is XmlSerializationReaderInterpreter)
			{
				return ((XmlSerializationReaderInterpreter)reader).ReadRoot();
			}
			try
			{
				return serializerData.ReaderMethod.Invoke(reader, null);
			}
			catch (TargetInvocationException ex)
			{
				throw ex.InnerException;
			}
		}
		catch (Exception ex2)
		{
			if (ex2 is InvalidOperationException || ex2 is InvalidCastException)
			{
				throw new InvalidOperationException("There is an error in XML document.", ex2);
			}
			throw;
		}
	}

	/// <summary>Returns an array of <see cref="T:System.Xml.Serialization.XmlSerializer" /> objects created from an array of <see cref="T:System.Xml.Serialization.XmlTypeMapping" /> objects.</summary>
	/// <param name="mappings">An array of <see cref="T:System.Xml.Serialization.XmlTypeMapping" /> that maps one type to another. </param>
	/// <returns>An array of <see cref="T:System.Xml.Serialization.XmlSerializer" /> objects.</returns>
	public static XmlSerializer[] FromMappings(XmlMapping[] mappings)
	{
		XmlSerializer[] array = new XmlSerializer[mappings.Length];
		SerializerData[] array2 = new SerializerData[mappings.Length];
		GenerationBatch generationBatch = new GenerationBatch();
		generationBatch.Maps = mappings;
		generationBatch.Datas = array2;
		for (int i = 0; i < mappings.Length; i++)
		{
			if (mappings[i] != null)
			{
				SerializerData serializerData = new SerializerData();
				serializerData.Batch = generationBatch;
				array[i] = new XmlSerializer(mappings[i], serializerData);
				array2[i] = serializerData;
			}
		}
		return array;
	}

	/// <summary>Returns an array of <see cref="T:System.Xml.Serialization.XmlSerializer" /> objects created from an array of types.</summary>
	/// <param name="types">An array of <see cref="T:System.Type" /> objects. </param>
	/// <returns>An array of <see cref="T:System.Xml.Serialization.XmlSerializer" /> objects.</returns>
	public static XmlSerializer[] FromTypes(Type[] types)
	{
		XmlSerializer[] array = new XmlSerializer[types.Length];
		for (int i = 0; i < types.Length; i++)
		{
			array[i] = new XmlSerializer(types[i]);
		}
		return array;
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.Xml.Serialization.XmlSerializationWriter" />.</summary>
	/// <param name="o">The <see cref="T:System.Object" /> to serialize. </param>
	/// <param name="writer">The <see cref="T:System.Xml.Serialization.XmlSerializationWriter" /> used to write the XML document. </param>
	/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method when the method is not overridden in a descendant class. </exception>
	protected virtual void Serialize(object o, XmlSerializationWriter writer)
	{
		if (customSerializer)
		{
			throw new NotImplementedException();
		}
		if (writer is XmlSerializationWriterInterpreter)
		{
			((XmlSerializationWriterInterpreter)writer).WriteRoot(o);
			return;
		}
		try
		{
			serializerData.WriterMethod.Invoke(writer, new object[1] { o });
		}
		catch (TargetInvocationException ex)
		{
			throw ex.InnerException;
		}
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.IO.Stream" />.</summary>
	/// <param name="stream">The <see cref="T:System.IO.Stream" /> used to write the XML document. </param>
	/// <param name="o">The <see cref="T:System.Object" /> to serialize. </param>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during serialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	public void Serialize(Stream stream, object o)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, DefaultEncoding);
		xmlTextWriter.Formatting = Formatting.Indented;
		Serialize(xmlTextWriter, o, null);
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.IO.TextWriter" />.</summary>
	/// <param name="textWriter">The <see cref="T:System.IO.TextWriter" /> used to write the XML document. </param>
	/// <param name="o">The <see cref="T:System.Object" /> to serialize. </param>
	public void Serialize(TextWriter textWriter, object o)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(textWriter);
		xmlTextWriter.Formatting = Formatting.Indented;
		Serialize(xmlTextWriter, o, null);
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
	/// <param name="xmlWriter">The <see cref="T:System.Xml.XmlWriter" /> used to write the XML document. </param>
	/// <param name="o">The <see cref="T:System.Object" /> to serialize. </param>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during serialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	public void Serialize(XmlWriter xmlWriter, object o)
	{
		Serialize(xmlWriter, o, null);
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.IO.Stream" />that references the specified namespaces.</summary>
	/// <param name="stream">The <see cref="T:System.IO.Stream" /> used to write the XML document. </param>
	/// <param name="o">The <see cref="T:System.Object" /> to serialize. </param>
	/// <param name="namespaces">The <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> referenced by the object. </param>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during serialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	public void Serialize(Stream stream, object o, XmlSerializerNamespaces namespaces)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, DefaultEncoding);
		xmlTextWriter.Formatting = Formatting.Indented;
		Serialize(xmlTextWriter, o, namespaces);
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.IO.TextWriter" /> and references the specified namespaces.</summary>
	/// <param name="textWriter">The <see cref="T:System.IO.TextWriter" /> used to write the XML document. </param>
	/// <param name="o">The <see cref="T:System.Object" /> to serialize. </param>
	/// <param name="namespaces">The <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> that contains namespaces for the generated XML document. </param>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during serialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	public void Serialize(TextWriter textWriter, object o, XmlSerializerNamespaces namespaces)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(textWriter);
		xmlTextWriter.Formatting = Formatting.Indented;
		Serialize(xmlTextWriter, o, namespaces);
		xmlTextWriter.Flush();
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.Xml.XmlWriter" /> and references the specified namespaces.</summary>
	/// <param name="xmlWriter">The <see cref="T:System.Xml.XmlWriter" /> used to write the XML document. </param>
	/// <param name="o">The <see cref="T:System.Object" /> to serialize. </param>
	/// <param name="namespaces">The <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> referenced by the object. </param>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during serialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	public void Serialize(XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces)
	{
		try
		{
			XmlSerializationWriter xmlSerializationWriter = ((!customSerializer) ? CreateWriter(typeMapping) : CreateWriter());
			if (namespaces == null || namespaces.Count == 0)
			{
				namespaces = new XmlSerializerNamespaces();
				namespaces.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");
				namespaces.Add("xsd", "http://www.w3.org/2001/XMLSchema");
			}
			xmlSerializationWriter.Initialize(xmlWriter, namespaces);
			Serialize(o, xmlSerializationWriter);
			xmlWriter.Flush();
		}
		catch (Exception innerException)
		{
			if (innerException is TargetInvocationException)
			{
				innerException = innerException.InnerException;
			}
			if (innerException is InvalidOperationException || innerException is InvalidCastException)
			{
				throw new InvalidOperationException("There was an error generating the XML document.", innerException);
			}
			throw;
		}
	}

	/// <summary>Deserializes the object using the data contained by the specified <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="xmlReader">An instance of the <see cref="T:System.Xml.XmlReader" /> class used to read the document.</param>
	/// <param name="encodingStyle">The encoding used.</param>
	/// <param name="events">An instance of the <see cref="T:System.Xml.Serialization.XmlDeserializationEvents" /> class. </param>
	/// <returns>The object being deserialized.</returns>
	[System.MonoTODO]
	public object Deserialize(XmlReader xmlReader, string encodingStyle, XmlDeserializationEvents events)
	{
		throw new NotImplementedException();
	}

	/// <summary>Deserializes the XML document contained by the specified <see cref="T:System.Xml.XmlReader" /> and encoding style.</summary>
	/// <param name="xmlReader">The <see cref="T:System.Xml.XmlReader" /> that contains the XML document to deserialize. </param>
	/// <param name="encodingStyle">The encoding style of the serialized XML. </param>
	/// <returns>The deserialized object.</returns>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during deserialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	[System.MonoTODO]
	public object Deserialize(XmlReader xmlReader, string encodingStyle)
	{
		throw new NotImplementedException();
	}

	/// <summary>Deserializes an XML document contained by the specified <see cref="T:System.Xml.XmlReader" /> and allows the overriding of events that occur during deserialization.</summary>
	/// <param name="xmlReader">The <see cref="T:System.Xml.XmlReader" /> that contains the document to deserialize.</param>
	/// <param name="events">An instance of the <see cref="T:System.Xml.Serialization.XmlDeserializationEvents" /> class. </param>
	/// <returns>The <see cref="T:System.Object" /> being deserialized.</returns>
	[System.MonoTODO]
	public object Deserialize(XmlReader xmlReader, XmlDeserializationEvents events)
	{
		throw new NotImplementedException();
	}

	/// <summary>Returns an instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class created from mappings of one XML type to another.</summary>
	/// <param name="mappings">An array of <see cref="T:System.Xml.Serialization.XmlMapping" /> objects used to map one type to another.</param>
	/// <param name="evidence">An instance of the <see cref="T:System.Security.Policy.Evidence" /> class that contains host and assembly data presented to the common language runtime policy system.</param>
	/// <returns>An instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class.</returns>
	[System.MonoTODO]
	public static XmlSerializer[] FromMappings(XmlMapping[] mappings, Evidence evidence)
	{
		throw new NotImplementedException();
	}

	/// <summary>Returns an instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class from the specified mappings.</summary>
	/// <param name="mappings">An array of <see cref="T:System.Xml.Serialization.XmlMapping" /> objects.</param>
	/// <param name="type">The <see cref="T:System.Type" /> of the deserialized object.</param>
	/// <returns>An instance of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class.</returns>
	[System.MonoTODO]
	public static XmlSerializer[] FromMappings(XmlMapping[] mappings, Type type)
	{
		throw new NotImplementedException();
	}

	/// <summary>Returns the name of the assembly that contains one or more versions of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> especially created to serialize or deserialize the specified type.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> you are deserializing.</param>
	/// <returns>The name of the assembly that contains an <see cref="T:System.Xml.Serialization.XmlSerializer" /> for the type.</returns>
	public static string GetXmlSerializerAssemblyName(Type type)
	{
		return type.Assembly.GetName().Name + ".XmlSerializers";
	}

	/// <summary>Returns the name of the assembly that contains the serializer for the specified type in the specified namespace.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> you are interested in.</param>
	/// <param name="defaultNamespace">The namespace of the type.</param>
	/// <returns>The name of the assembly that contains specially built serializers.</returns>
	public static string GetXmlSerializerAssemblyName(Type type, string defaultNamespace)
	{
		return GetXmlSerializerAssemblyName(type) + "." + defaultNamespace.GetHashCode();
	}

	/// <summary>Serializes the specified object and writes the XML document to a file using the specified <see cref="T:System.Xml.XmlWriter" /> and references the specified namespaces and encoding style.</summary>
	/// <param name="xmlWriter">The <see cref="T:System.Xml.XmlWriter" /> used to write the XML document. </param>
	/// <param name="o">The object to serialize. </param>
	/// <param name="namespaces">The <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> referenced by the object. </param>
	/// <param name="encodingStyle">The encoding style of the serialized XML. </param>
	/// <exception cref="T:System.InvalidOperationException">An error occurred during serialization. The original exception is available using the <see cref="P:System.Exception.InnerException" /> property. </exception>
	[System.MonoTODO]
	public void Serialize(XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces, string encodingStyle)
	{
		throw new NotImplementedException();
	}

	/// <summary>Serializes the specified <see cref="T:System.Object" /> and writes the XML document to a file using the specified <see cref="T:System.Xml.XmlWriter" />, XML namespaces, and encoding. </summary>
	/// <param name="xmlWriter">The <see cref="T:System.Xml.XmlWriter" /> used to write the XML document.</param>
	/// <param name="o">The object to serialize.</param>
	/// <param name="namespaces">An instance of the <see langword="XmlSerializaerNamespaces" /> that contains namespaces and prefixes to use.</param>
	/// <param name="encodingStyle">The encoding used in the document.</param>
	/// <param name="id">For SOAP encoded messages, the base used to generate id attributes. </param>
	[System.MonoNotSupported("")]
	public void Serialize(XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces, string encodingStyle, string id)
	{
		throw new NotImplementedException();
	}

	private XmlSerializationWriter CreateWriter(XmlMapping typeMapping)
	{
		lock (this)
		{
			if (serializerData != null)
			{
				XmlSerializationWriter xmlSerializationWriter;
				lock (serializerData)
				{
					xmlSerializationWriter = serializerData.CreateWriter();
				}
				if (xmlSerializationWriter != null)
				{
					return xmlSerializationWriter;
				}
			}
		}
		return new XmlSerializationWriterInterpreter(typeMapping);
	}

	private XmlSerializationReader CreateReader(XmlMapping typeMapping)
	{
		return new XmlSerializationReaderInterpreter(typeMapping);
	}

	private void CheckGeneratedTypes(XmlMapping typeMapping)
	{
		throw new NotImplementedException();
	}

	private void GenerateSerializersAsync(GenerationBatch batch)
	{
		throw new NotImplementedException();
	}

	private void RunSerializerGeneration(object obj)
	{
		throw new NotImplementedException();
	}

	private GenerationBatch LoadFromSatelliteAssembly(GenerationBatch batch)
	{
		return batch;
	}

	/// <summary>Returns an assembly that contains custom-made serializers used to serialize or deserialize the specified type or types, using the specified mappings.</summary>
	/// <param name="types">A collection of types.</param>
	/// <param name="mappings">A collection of <see cref="T:System.Xml.Serialization.XmlMapping" /> objects used to convert one type to another.</param>
	/// <returns>An <see cref="T:System.Reflection.Assembly" /> object that contains serializers for the supplied types and mappings.</returns>
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public static Assembly GenerateSerializer(Type[] types, XmlMapping[] mappings)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns an assembly that contains custom-made serializers used to serialize or deserialize the specified type or types, using the specified mappings and compiler settings and options. </summary>
	/// <param name="types">An array of type <see cref="T:System.Type" /> that contains objects used to serialize and deserialize data.</param>
	/// <param name="mappings">An array of type <see cref="T:System.Xml.Serialization.XmlMapping" /> that maps the XML data to the type data.</param>
	/// <param name="parameters">An instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class that represents the parameters used to invoke a compiler.</param>
	/// <returns>An <see cref="T:System.Reflection.Assembly" /> that contains special versions of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static Assembly GenerateSerializer(Type[] types, XmlMapping[] mappings, CompilerParameters parameters)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
