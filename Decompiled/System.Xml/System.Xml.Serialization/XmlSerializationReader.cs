using System.Collections;
using System.Globalization;
using System.Reflection;

namespace System.Xml.Serialization;

/// <summary>Controls deserialization by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class. </summary>
[System.MonoTODO]
public abstract class XmlSerializationReader : XmlSerializationGeneratedCode
{
	private class WriteCallbackInfo
	{
		public Type Type;

		public string TypeName;

		public string TypeNs;

		public XmlSerializationReadCallback Callback;
	}

	/// <summary>Holds an <see cref="T:System.Xml.Serialization.XmlSerializationCollectionFixupCallback" /> delegate instance, plus the method's inputs; also supplies the method's parameters. </summary>
	protected class CollectionFixup
	{
		private XmlSerializationCollectionFixupCallback callback;

		private object collection;

		private object collectionItems;

		private string id;

		/// <summary>Gets the callback method that instantiates the <see cref="T:System.Xml.Serialization.XmlSerializationCollectionFixupCallback" /> delegate. </summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializationCollectionFixupCallback" /> delegate that points to the callback method.</returns>
		public XmlSerializationCollectionFixupCallback Callback => callback;

		/// <summary>Gets the <paramref name="object collection" /> for the callback method. </summary>
		/// <returns>The collection that is used for the fixup.</returns>
		public object Collection => collection;

		internal object Id => id;

		/// <summary>Gets the array into which the callback method copies a collection. </summary>
		/// <returns>The array into which the callback method copies a collection.</returns>
		public object CollectionItems
		{
			get
			{
				return collectionItems;
			}
			internal set
			{
				collectionItems = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializationReader.CollectionFixup" /> class with parameters for a callback method. </summary>
		/// <param name="collection">A collection into which the callback method copies the collection items array.</param>
		/// <param name="callback">A method that instantiates the <see cref="T:System.Xml.Serialization.XmlSerializationCollectionFixupCallback" /> delegate.</param>
		/// <param name="collectionItems">An array into which the callback method copies a collection.</param>
		public CollectionFixup(object collection, XmlSerializationCollectionFixupCallback callback, object collectionItems)
		{
			this.callback = callback;
			this.collection = collection;
			this.collectionItems = collectionItems;
		}

		internal CollectionFixup(object collection, XmlSerializationCollectionFixupCallback callback, string id)
		{
			this.callback = callback;
			this.collection = collection;
			this.id = id;
		}
	}

	/// <summary>Holds an <see cref="T:System.Xml.Serialization.XmlSerializationFixupCallback" /> delegate instance, plus the method's inputs; also serves as the parameter for the method.</summary>
	protected class Fixup
	{
		private object source;

		private string[] ids;

		private XmlSerializationFixupCallback callback;

		/// <summary>Gets the callback method that creates an instance of the <see cref="T:System.Xml.Serialization.XmlSerializationFixupCallback" /> delegate.</summary>
		/// <returns>The callback method that creates an instance of the <see cref="T:System.Xml.Serialization.XmlSerializationFixupCallback" /> delegate.</returns>
		public XmlSerializationFixupCallback Callback => callback;

		/// <summary>Gets or sets an array of keys for the objects that belong to the <see cref="P:System.Xml.Serialization.XmlSerializationReader.Fixup.Source" /> property whose values get filled in by the callback implementation.</summary>
		/// <returns>The array of keys.</returns>
		public string[] Ids => ids;

		/// <summary>Gets or sets the object that contains other objects whose values get filled in by the callback implementation.</summary>
		/// <returns>The source containing objects with values to fill.</returns>
		public object Source
		{
			get
			{
				return source;
			}
			set
			{
				source = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializationReader.Fixup" /> class.</summary>
		/// <param name="o">The object that contains other objects whose values get filled in by the callback implementation.</param>
		/// <param name="callback">A method that instantiates the <see cref="T:System.Xml.Serialization.XmlSerializationFixupCallback" /> delegate.</param>
		/// <param name="count">The size of the string array obtained through the <see cref="P:System.Xml.Serialization.XmlSerializationReader.Fixup.Ids" /> property.</param>
		public Fixup(object o, XmlSerializationFixupCallback callback, int count)
		{
			source = o;
			this.callback = callback;
			ids = new string[count];
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializationReader.Fixup" /> class.</summary>
		/// <param name="o">The object that contains other objects whose values get filled in by the callback implementation.</param>
		/// <param name="callback">A method that instantiates the <see cref="T:System.Xml.Serialization.XmlSerializationFixupCallback" /> delegate.</param>
		/// <param name="ids">The string array obtained through the <see cref="P:System.Xml.Serialization.XmlSerializationReader.Fixup.Ids" /> property.</param>
		public Fixup(object o, XmlSerializationFixupCallback callback, string[] ids)
		{
			source = o;
			this.ids = ids;
			this.callback = callback;
		}
	}

	private class CollectionItemFixup
	{
		private Array list;

		private int index;

		private string id;

		public Array Collection => list;

		public int Index => index;

		public string Id => id;

		public CollectionItemFixup(Array list, int index, string id)
		{
			this.list = list;
			this.index = index;
			this.id = id;
		}
	}

	private XmlDocument document;

	private XmlReader reader;

	private ArrayList fixups;

	private Hashtable collFixups;

	private ArrayList collItemFixups;

	private Hashtable typesCallbacks;

	private ArrayList noIDTargets;

	private Hashtable targets;

	private Hashtable delayedListFixups;

	private XmlSerializer eventSource;

	private int delayedFixupId;

	private Hashtable referencedObjects;

	private int readCount;

	private int whileIterationCount;

	private string w3SchemaNS;

	private string w3InstanceNS;

	private string w3InstanceNS2000;

	private string w3InstanceNS1999;

	private string soapNS;

	private string wsdlNS;

	private string nullX;

	private string nil;

	private string typeX;

	private string arrayType;

	private XmlQualifiedName arrayQName;

	/// <summary>Gets the XML document object into which the XML document is being deserialized. </summary>
	/// <returns>An <see cref="T:System.Xml.XmlDocument" /> that represents the deserialized <see cref="T:System.Xml.XmlDocument" /> data.</returns>
	protected XmlDocument Document
	{
		get
		{
			if (document == null)
			{
				document = new XmlDocument(reader.NameTable);
			}
			return document;
		}
	}

	/// <summary>Gets the <see cref="T:System.Xml.XmlReader" /> object that is being used by <see cref="T:System.Xml.Serialization.XmlSerializationReader" />. </summary>
	/// <returns>The <see cref="T:System.Xml.XmlReader" /> that is being used by the <see cref="T:System.Xml.Serialization.XmlSerializationReader" />.</returns>
	protected XmlReader Reader => reader;

	/// <summary>Gets or sets a value that should be <see langword="true" /> for a SOAP 1.1 return value.</summary>
	/// <returns>
	///     <see langword="true" />, if the value is a return value. </returns>
	[System.MonoTODO]
	protected bool IsReturnValue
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

	/// <summary>Gets the current count of the <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <returns>The current count of an <see cref="T:System.Xml.XmlReader" />.</returns>
	protected int ReaderCount => readCount;

	/// <summary>Gets or sets a value that determines whether XML strings are translated into valid .NET Framework type names.</summary>
	/// <returns>
	///     <see langword="true" /> if XML strings are decoded into valid .NET Framework type names; otherwise, <see langword="false" />.</returns>
	[System.MonoTODO]
	protected bool DecodeName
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

	internal void Initialize(XmlReader reader, XmlSerializer eventSource)
	{
		w3SchemaNS = reader.NameTable.Add("http://www.w3.org/2001/XMLSchema");
		w3InstanceNS = reader.NameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
		w3InstanceNS2000 = reader.NameTable.Add("http://www.w3.org/2000/10/XMLSchema-instance");
		w3InstanceNS1999 = reader.NameTable.Add("http://www.w3.org/1999/XMLSchema-instance");
		soapNS = reader.NameTable.Add("http://schemas.xmlsoap.org/soap/encoding/");
		wsdlNS = reader.NameTable.Add("http://schemas.xmlsoap.org/wsdl/");
		nullX = reader.NameTable.Add("null");
		nil = reader.NameTable.Add("nil");
		typeX = reader.NameTable.Add("type");
		arrayType = reader.NameTable.Add("arrayType");
		this.reader = reader;
		this.eventSource = eventSource;
		arrayQName = new XmlQualifiedName("Array", soapNS);
		InitIDs();
	}

	private ArrayList EnsureArrayList(ArrayList list)
	{
		if (list == null)
		{
			list = new ArrayList();
		}
		return list;
	}

	private Hashtable EnsureHashtable(Hashtable hash)
	{
		if (hash == null)
		{
			hash = new Hashtable();
		}
		return hash;
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializationReader" /> class.</summary>
	protected XmlSerializationReader()
	{
	}

	/// <summary>Stores an object that contains a callback method that will be called, as necessary, to fill in .NET Framework collections or enumerations that map to SOAP-encoded arrays or SOAP-encoded, multi-referenced elements. </summary>
	/// <param name="fixup">A <see cref="T:System.Xml.Serialization.XmlSerializationCollectionFixupCallback" /> delegate and the callback method's input data.</param>
	protected void AddFixup(CollectionFixup fixup)
	{
		collFixups = EnsureHashtable(collFixups);
		collFixups[fixup.Id] = fixup;
		if (delayedListFixups != null && delayedListFixups.ContainsKey(fixup.Id))
		{
			fixup.CollectionItems = delayedListFixups[fixup.Id];
			delayedListFixups.Remove(fixup.Id);
		}
	}

	/// <summary>Stores an object that contains a callback method instance that will be called, as necessary, to fill in the objects in a SOAP-encoded array. </summary>
	/// <param name="fixup">An <see cref="T:System.Xml.Serialization.XmlSerializationFixupCallback" /> delegate and the callback method's input data.</param>
	protected void AddFixup(Fixup fixup)
	{
		fixups = EnsureArrayList(fixups);
		fixups.Add(fixup);
	}

	private void AddFixup(CollectionItemFixup fixup)
	{
		collItemFixups = EnsureArrayList(collItemFixups);
		collItemFixups.Add(fixup);
	}

	/// <summary>Stores an implementation of the <see cref="T:System.Xml.Serialization.XmlSerializationReadCallback" /> delegate and its input data for a later invocation. </summary>
	/// <param name="name">The name of the .NET Framework type that is being deserialized.</param>
	/// <param name="ns">The namespace of the .NET Framework type that is being deserialized.</param>
	/// <param name="type">The <see cref="T:System.Type" /> to be deserialized.</param>
	/// <param name="read">An <see cref="T:System.Xml.Serialization.XmlSerializationReadCallback" /> delegate.</param>
	protected void AddReadCallback(string name, string ns, Type type, XmlSerializationReadCallback read)
	{
		WriteCallbackInfo writeCallbackInfo = new WriteCallbackInfo();
		writeCallbackInfo.Type = type;
		writeCallbackInfo.TypeName = name;
		writeCallbackInfo.TypeNs = ns;
		writeCallbackInfo.Callback = read;
		typesCallbacks = EnsureHashtable(typesCallbacks);
		typesCallbacks.Add(new XmlQualifiedName(name, ns), writeCallbackInfo);
	}

	/// <summary>Stores an object that is being deserialized from a SOAP-encoded <see langword="multiRef" /> element for later access through the <see cref="M:System.Xml.Serialization.XmlSerializationReader.GetTarget(System.String)" /> method. </summary>
	/// <param name="id">The value of the <see langword="id" /> attribute of a <see langword="multiRef" /> element that identifies the element.</param>
	/// <param name="o">The object that is deserialized from the XML element.</param>
	protected void AddTarget(string id, object o)
	{
		if (id != null)
		{
			targets = EnsureHashtable(targets);
			if (targets[id] == null)
			{
				targets.Add(id, o);
			}
		}
		else if (o == null)
		{
			noIDTargets = EnsureArrayList(noIDTargets);
			noIDTargets.Add(o);
		}
	}

	private string CurrentTag()
	{
		return reader.NodeType switch
		{
			XmlNodeType.Element => $"<{reader.LocalName} xmlns='{reader.NamespaceURI}'>", 
			XmlNodeType.Attribute => reader.Value, 
			XmlNodeType.Text => "CDATA", 
			XmlNodeType.ProcessingInstruction => "<--", 
			XmlNodeType.Entity => "<?", 
			XmlNodeType.EndElement => ">", 
			_ => "(unknown)", 
		};
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that an object being deserialized cannot be instantiated because the constructor throws a security exception.</summary>
	/// <param name="typeName">The name of the type.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	protected Exception CreateCtorHasSecurityException(string typeName)
	{
		return new InvalidOperationException($"The type '{typeName}' cannot be serialized because its parameterless constructor is decorated with declarative security permission attributes. Consider using imperative asserts or demands in the constructor.");
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that an object being deserialized cannot be instantiated because there is no constructor available.</summary>
	/// <param name="typeName">The name of the type.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	protected Exception CreateInaccessibleConstructorException(string typeName)
	{
		return new InvalidOperationException($"{typeName} cannot be serialized because it does not have a default public constructor.");
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that an object being deserialized should be abstract. </summary>
	/// <param name="name">The name of the abstract type.</param>
	/// <param name="ns">The .NET Framework namespace of the abstract type.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	protected Exception CreateAbstractTypeException(string name, string ns)
	{
		return new InvalidOperationException("The specified type is abstrace: name='" + name + "' namespace='" + ns + "', at " + CurrentTag());
	}

	/// <summary>Creates an <see cref="T:System.InvalidCastException" /> that indicates that an explicit reference conversion failed.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> that an object cannot be cast to. This type is incorporated into the exception message.</param>
	/// <param name="value">The object that cannot be cast. This object is incorporated into the exception message.</param>
	/// <returns>An <see cref="T:System.InvalidCastException" /> exception.</returns>
	protected Exception CreateInvalidCastException(Type type, object value)
	{
		return new InvalidCastException(string.Format(CultureInfo.InvariantCulture, "Cannot assign object of type {0} to an object of type {1}.", value.GetType(), type));
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that a SOAP-encoded collection type cannot be modified and its values cannot be filled in. </summary>
	/// <param name="name">The fully qualified name of the .NET Framework type for which there is a mapping.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	protected Exception CreateReadOnlyCollectionException(string name)
	{
		return new InvalidOperationException($"Could not serialize {name}. Default constructors are required for collections and enumerators.");
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that an enumeration value is not valid. </summary>
	/// <param name="value">The enumeration value that is not valid.</param>
	/// <param name="enumType">The enumeration type.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	protected Exception CreateUnknownConstantException(string value, Type enumType)
	{
		return new InvalidOperationException($"'{value}' is not a valid value for {enumType}.");
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that the current position of <see cref="T:System.Xml.XmlReader" /> represents an unknown XML node. </summary>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	protected Exception CreateUnknownNodeException()
	{
		return new InvalidOperationException(CurrentTag() + " was not expected");
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that a type is unknown. </summary>
	/// <param name="type">An <see cref="T:System.Xml.XmlQualifiedName" /> that represents the name of the unknown type.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	protected Exception CreateUnknownTypeException(XmlQualifiedName type)
	{
		return new InvalidOperationException("The specified type was not recognized: name='" + type.Name + "' namespace='" + type.Namespace + "', at " + CurrentTag());
	}

	/// <summary>Checks whether the deserializer has advanced.</summary>
	/// <param name="whileIterations">The current <see langword="count" /> in a while loop.</param>
	/// <param name="readerCount">The current <see cref="P:System.Xml.Serialization.XmlSerializationReader.ReaderCount" />. </param>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Xml.Serialization.XmlSerializationReader.ReaderCount" /> has not advanced. </exception>
	protected void CheckReaderCount(ref int whileIterations, ref int readerCount)
	{
		whileIterations = whileIterationCount;
		readerCount = readCount;
	}

	/// <summary>Ensures that a given array, or a copy, is large enough to contain a specified index. </summary>
	/// <param name="a">The <see cref="T:System.Array" /> that is being checked.</param>
	/// <param name="index">The required index.</param>
	/// <param name="elementType">The <see cref="T:System.Type" /> of the array's elements.</param>
	/// <returns>The existing <see cref="T:System.Array" />, if it is already large enough; otherwise, a new, larger array that contains the original array's elements.</returns>
	protected Array EnsureArrayIndex(Array a, int index, Type elementType)
	{
		if (a != null && index < a.Length)
		{
			return a;
		}
		int length = ((a != null) ? (a.Length * 2) : 32);
		Array array = Array.CreateInstance(elementType, length);
		if (a != null)
		{
			Array.Copy(a, array, index);
		}
		return array;
	}

	/// <summary>Fills in the values of a SOAP-encoded array whose data type maps to a .NET Framework reference type.</summary>
	/// <param name="fixup">An object that contains the array whose values are filled in.</param>
	[System.MonoTODO]
	protected void FixupArrayRefs(object fixup)
	{
		throw new NotImplementedException();
	}

	/// <summary>Gets the length of the SOAP-encoded array where the <see cref="T:System.Xml.XmlReader" /> is currently positioned.</summary>
	/// <param name="name">The local name that the array should have.</param>
	/// <param name="ns">The namespace that the array should have.</param>
	/// <returns>The length of the SOAP array.</returns>
	[System.MonoTODO]
	protected int GetArrayLength(string name, string ns)
	{
		throw new NotImplementedException();
	}

	/// <summary>Determines whether the XML element where the <see cref="T:System.Xml.XmlReader" /> is currently positioned has a null attribute set to the value <see langword="true" />.</summary>
	/// <returns>
	///     <see langword="true" /> if <see cref="T:System.Xml.XmlReader" /> is currently positioned over a null attribute with the value <see langword="true" />; otherwise, <see langword="false" />.</returns>
	protected bool GetNullAttr()
	{
		string attribute = reader.GetAttribute(nullX, w3InstanceNS);
		if (attribute == null)
		{
			attribute = reader.GetAttribute(nil, w3InstanceNS);
			if (attribute == null)
			{
				attribute = reader.GetAttribute(nullX, w3InstanceNS2000);
				if (attribute == null)
				{
					attribute = reader.GetAttribute(nullX, w3InstanceNS1999);
				}
			}
		}
		return attribute != null;
	}

	/// <summary>Gets an object that is being deserialized from a SOAP-encoded <see langword="multiRef" /> element and that was stored earlier by <see cref="M:System.Xml.Serialization.XmlSerializationReader.AddTarget(System.String,System.Object)" />.  </summary>
	/// <param name="id">The value of the <see langword="id" /> attribute of a <see langword="multiRef" /> element that identifies the element.</param>
	/// <returns>An object to be deserialized from a SOAP-encoded <see langword="multiRef" /> element.</returns>
	protected object GetTarget(string id)
	{
		if (targets == null)
		{
			return null;
		}
		object obj = targets[id];
		if (obj != null)
		{
			if (referencedObjects == null)
			{
				referencedObjects = new Hashtable();
			}
			referencedObjects[obj] = obj;
		}
		return obj;
	}

	private bool TargetReady(string id)
	{
		if (targets == null)
		{
			return false;
		}
		return targets.ContainsKey(id);
	}

	/// <summary>Gets the value of the <see langword="xsi:type" /> attribute for the XML element at the current location of the <see cref="T:System.Xml.XmlReader" />. </summary>
	/// <returns>An XML qualified name that indicates the data type of an XML element.</returns>
	protected XmlQualifiedName GetXsiType()
	{
		string attribute = Reader.GetAttribute(typeX, "http://www.w3.org/2001/XMLSchema-instance");
		if (attribute == string.Empty || attribute == null)
		{
			attribute = Reader.GetAttribute(typeX, w3InstanceNS1999);
			if (attribute == string.Empty || attribute == null)
			{
				attribute = Reader.GetAttribute(typeX, w3InstanceNS2000);
				if (attribute == string.Empty || attribute == null)
				{
					return null;
				}
			}
		}
		int num = attribute.IndexOf(":");
		if (num == -1)
		{
			return new XmlQualifiedName(attribute, Reader.NamespaceURI);
		}
		string prefix = attribute.Substring(0, num);
		return new XmlQualifiedName(attribute.Substring(num + 1), Reader.LookupNamespace(prefix));
	}

	/// <summary>Initializes callback methods that populate objects that map to SOAP-encoded XML data. </summary>
	protected abstract void InitCallbacks();

	/// <summary>Stores element and attribute names in a <see cref="T:System.Xml.NameTable" /> object. </summary>
	protected abstract void InitIDs();

	/// <summary>Determines whether an XML attribute name indicates an XML namespace. </summary>
	/// <param name="name">The name of an XML attribute.</param>
	/// <returns>
	///     <see langword="true " />if the XML attribute name indicates an XML namespace; otherwise, <see langword="false" />.</returns>
	protected bool IsXmlnsAttribute(string name)
	{
		int length = name.Length;
		if (length < 5)
		{
			return false;
		}
		if (length == 5)
		{
			return name == "xmlns";
		}
		return name.StartsWith("xmlns:");
	}

	/// <summary>Sets the value of the XML attribute if it is of type <see langword="arrayType" /> from the Web Services Description Language (WSDL) namespace. </summary>
	/// <param name="attr">An <see cref="T:System.Xml.XmlAttribute" /> that may have the type <see langword="wsdl:array" />.</param>
	protected void ParseWsdlArrayType(XmlAttribute attr)
	{
		if (attr.NamespaceURI == wsdlNS && attr.LocalName == arrayType)
		{
			string ns = "";
			TypeTranslator.ParseArrayType(attr.Value, out var type, out ns, out var dimensions);
			if (ns != "")
			{
				ns = Reader.LookupNamespace(ns) + ":";
			}
			attr.Value = ns + type + dimensions;
		}
	}

	/// <summary>Makes the <see cref="T:System.Xml.XmlReader" /> read the fully qualified name of the element where it is currently positioned. </summary>
	/// <returns>The fully qualified name of the current XML element.</returns>
	protected XmlQualifiedName ReadElementQualifiedName()
	{
		readCount++;
		if (reader.IsEmptyElement)
		{
			reader.Skip();
			return ToXmlQualifiedName(string.Empty);
		}
		reader.ReadStartElement();
		XmlQualifiedName result = ToXmlQualifiedName(reader.ReadString());
		reader.ReadEndElement();
		return result;
	}

	/// <summary>Makes the <see cref="T:System.Xml.XmlReader" /> read an XML end tag.</summary>
	protected void ReadEndElement()
	{
		readCount++;
		while (reader.NodeType == XmlNodeType.Whitespace)
		{
			reader.Skip();
		}
		if (reader.NodeType != XmlNodeType.None)
		{
			reader.ReadEndElement();
		}
		else
		{
			reader.Skip();
		}
	}

	/// <summary>Instructs the <see cref="T:System.Xml.XmlReader" /> to read the current XML element if the element has a null attribute with the value true. </summary>
	/// <returns>
	///     <see langword="true" /> if the element has a null="true" attribute value and has been read; otherwise, <see langword="false" />.</returns>
	protected bool ReadNull()
	{
		if (!GetNullAttr())
		{
			return false;
		}
		readCount++;
		if (reader.IsEmptyElement)
		{
			reader.Skip();
			return true;
		}
		reader.ReadStartElement();
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			UnknownNode(null);
		}
		ReadEndElement();
		return true;
	}

	/// <summary>Instructs the <see cref="T:System.Xml.XmlReader" /> to read the fully qualified name of the element where it is currently positioned. </summary>
	/// <returns>A <see cref="T:System.Xml.XmlQualifiedName" /> that represents the fully qualified name of the current XML element; otherwise, <see langword="null" /> if a null="true" attribute value is present.</returns>
	protected XmlQualifiedName ReadNullableQualifiedName()
	{
		if (ReadNull())
		{
			return null;
		}
		return ReadElementQualifiedName();
	}

	/// <summary>Instructs the <see cref="T:System.Xml.XmlReader" /> to read a simple, text-only XML element that could be <see langword="null" />. </summary>
	/// <returns>The string value; otherwise, <see langword="null" />.</returns>
	protected string ReadNullableString()
	{
		if (ReadNull())
		{
			return null;
		}
		readCount++;
		return reader.ReadElementString();
	}

	/// <summary>Reads the value of the <see langword="href" /> attribute (<see langword="ref" /> attribute for SOAP 1.2) that is used to refer to an XML element in SOAP encoding. </summary>
	/// <param name="fixupReference">An output string into which the <see langword="href" /> attribute value is read.</param>
	/// <returns>
	///     <see langword="true" /> if the value was read; otherwise, <see langword="false" />.</returns>
	protected bool ReadReference(out string fixupReference)
	{
		string attribute = reader.GetAttribute("href");
		if (attribute == null)
		{
			fixupReference = null;
			return false;
		}
		if (attribute[0] != '#')
		{
			throw new InvalidOperationException("href not found: " + attribute);
		}
		fixupReference = attribute.Substring(1);
		readCount++;
		if (!reader.IsEmptyElement)
		{
			reader.ReadStartElement();
			ReadEndElement();
		}
		else
		{
			reader.Skip();
		}
		return true;
	}

	/// <summary>Deserializes an object from a SOAP-encoded <see langword="multiRef" /> XML element. </summary>
	/// <returns>The value of the referenced element in the document.</returns>
	protected object ReadReferencedElement()
	{
		return ReadReferencedElement(Reader.LocalName, Reader.NamespaceURI);
	}

	private WriteCallbackInfo GetCallbackInfo(XmlQualifiedName qname)
	{
		if (typesCallbacks == null)
		{
			typesCallbacks = new Hashtable();
			InitCallbacks();
		}
		return (WriteCallbackInfo)typesCallbacks[qname];
	}

	/// <summary>Deserializes an object from a SOAP-encoded <see langword="multiRef" /> XML element. </summary>
	/// <param name="name">The local name of the element's XML Schema data type.</param>
	/// <param name="ns">The namespace of the element's XML Schema data type.</param>
	/// <returns>The value of the referenced element in the document.</returns>
	protected object ReadReferencedElement(string name, string ns)
	{
		XmlQualifiedName xmlQualifiedName = GetXsiType();
		if (xmlQualifiedName == null)
		{
			xmlQualifiedName = new XmlQualifiedName(name, ns);
		}
		string attribute = Reader.GetAttribute("id");
		string attribute2 = Reader.GetAttribute(arrayType, soapNS);
		object resultList;
		if (xmlQualifiedName == arrayQName || (attribute2 != null && attribute2.Length > 0))
		{
			CollectionFixup collectionFixup = ((collFixups != null) ? ((CollectionFixup)collFixups[attribute]) : null);
			if (ReadList(out resultList))
			{
				if (collectionFixup != null)
				{
					collectionFixup.Callback(collectionFixup.Collection, resultList);
					collFixups.Remove(attribute);
					resultList = collectionFixup.Collection;
				}
			}
			else if (collectionFixup != null)
			{
				collectionFixup.CollectionItems = (object[])resultList;
				resultList = collectionFixup.Collection;
			}
		}
		else
		{
			WriteCallbackInfo callbackInfo = GetCallbackInfo(xmlQualifiedName);
			resultList = ((callbackInfo != null) ? callbackInfo.Callback() : ReadTypedPrimitive(xmlQualifiedName, attribute != null));
		}
		AddTarget(attribute, resultList);
		return resultList;
	}

	private bool ReadList(out object resultList)
	{
		string attribute = Reader.GetAttribute(arrayType, soapNS);
		if (attribute == null)
		{
			attribute = Reader.GetAttribute(arrayType, wsdlNS);
		}
		XmlQualifiedName xmlQualifiedName = ToXmlQualifiedName(attribute);
		int num = xmlQualifiedName.Name.LastIndexOf('[');
		string text = xmlQualifiedName.Name.Substring(num);
		string text2 = xmlQualifiedName.Name.Substring(0, num);
		int num2 = int.Parse(text.Substring(1, text.Length - 2), CultureInfo.InvariantCulture);
		num = text2.IndexOf('[');
		if (num == -1)
		{
			num = text2.Length;
		}
		string text3 = text2.Substring(0, num);
		string typeName;
		if (xmlQualifiedName.Namespace == w3SchemaNS)
		{
			typeName = TypeTranslator.GetPrimitiveTypeData(text3).Type.FullName + text2.Substring(num);
		}
		else
		{
			WriteCallbackInfo callbackInfo = GetCallbackInfo(new XmlQualifiedName(text3, xmlQualifiedName.Namespace));
			typeName = callbackInfo.Type.FullName + text2.Substring(num) + ", " + callbackInfo.Type.Assembly.FullName;
		}
		Array array = Array.CreateInstance(Type.GetType(typeName), num2);
		bool result = true;
		if (Reader.IsEmptyElement)
		{
			readCount++;
			Reader.Skip();
		}
		else
		{
			Reader.ReadStartElement();
			for (int i = 0; i < num2; i++)
			{
				whileIterationCount++;
				readCount++;
				Reader.MoveToContent();
				string fixupReference;
				object value = ReadReferencingElement(text2, xmlQualifiedName.Namespace, out fixupReference);
				if (fixupReference == null)
				{
					array.SetValue(value, i);
					continue;
				}
				AddFixup(new CollectionItemFixup(array, i, fixupReference));
				result = false;
			}
			whileIterationCount = 0;
			Reader.ReadEndElement();
		}
		resultList = array;
		return result;
	}

	/// <summary>Deserializes objects from the SOAP-encoded <see langword="multiRef" /> elements in a SOAP message. </summary>
	protected void ReadReferencedElements()
	{
		reader.MoveToContent();
		XmlNodeType nodeType = reader.NodeType;
		while (nodeType != XmlNodeType.EndElement && nodeType != XmlNodeType.None)
		{
			whileIterationCount++;
			readCount++;
			ReadReferencedElement();
			reader.MoveToContent();
			nodeType = reader.NodeType;
		}
		whileIterationCount = 0;
		if (delayedListFixups != null)
		{
			foreach (DictionaryEntry delayedListFixup in delayedListFixups)
			{
				AddTarget((string)delayedListFixup.Key, delayedListFixup.Value);
			}
		}
		if (collItemFixups != null)
		{
			foreach (CollectionItemFixup collItemFixup in collItemFixups)
			{
				collItemFixup.Collection.SetValue(GetTarget(collItemFixup.Id), collItemFixup.Index);
			}
		}
		if (collFixups != null)
		{
			foreach (CollectionFixup value in collFixups.Values)
			{
				value.Callback(value.Collection, value.CollectionItems);
			}
		}
		if (fixups != null)
		{
			foreach (Fixup fixup in fixups)
			{
				fixup.Callback(fixup);
			}
		}
		if (targets == null)
		{
			return;
		}
		foreach (DictionaryEntry target in targets)
		{
			if (target.Value != null && (referencedObjects == null || !referencedObjects.Contains(target.Value)))
			{
				UnreferencedObject((string)target.Key, target.Value);
			}
		}
	}

	/// <summary>Deserializes an object from an XML element in a SOAP message that contains a reference to a <see langword="multiRef" /> element. </summary>
	/// <param name="fixupReference">An output string into which the <see langword="href" /> attribute value is read.</param>
	/// <returns>The deserialized object.</returns>
	protected object ReadReferencingElement(out string fixupReference)
	{
		return ReadReferencingElement(Reader.LocalName, Reader.NamespaceURI, elementCanBeType: false, out fixupReference);
	}

	/// <summary>Deserializes an object from an XML element in a SOAP message that contains a reference to a <see langword="multiRef" /> element. </summary>
	/// <param name="name">The local name of the element's XML Schema data type.</param>
	/// <param name="ns">The namespace of the element's XML Schema data type.</param>
	/// <param name="fixupReference">An output string into which the <see langword="href" /> attribute value is read.</param>
	/// <returns>The deserialized object.</returns>
	protected object ReadReferencingElement(string name, string ns, out string fixupReference)
	{
		return ReadReferencingElement(name, ns, elementCanBeType: false, out fixupReference);
	}

	/// <summary>Deserializes an object from an XML element in a SOAP message that contains a reference to a <see langword="multiRef" /> element.</summary>
	/// <param name="name">The local name of the element's XML Schema data type.</param>
	/// <param name="ns">The namespace of the element's XML Schema data type.</param>
	/// <param name="elementCanBeType">
	///       <see langword="true" /> if the element name is also the XML Schema data type name; otherwise, <see langword="false" />.</param>
	/// <param name="fixupReference">An output string into which the value of the <see langword="href" /> attribute is read.</param>
	/// <returns>The deserialized object.</returns>
	protected object ReadReferencingElement(string name, string ns, bool elementCanBeType, out string fixupReference)
	{
		if (ReadNull())
		{
			fixupReference = null;
			return null;
		}
		string text = Reader.GetAttribute("href");
		if (text == string.Empty || text == null)
		{
			fixupReference = null;
			XmlQualifiedName xmlQualifiedName = GetXsiType();
			if (xmlQualifiedName == null)
			{
				xmlQualifiedName = new XmlQualifiedName(name, ns);
			}
			string attribute = Reader.GetAttribute(arrayType, soapNS);
			if (xmlQualifiedName == arrayQName || attribute != null)
			{
				delayedListFixups = EnsureHashtable(delayedListFixups);
				fixupReference = "__<" + delayedFixupId++ + ">";
				ReadList(out var resultList);
				delayedListFixups[fixupReference] = resultList;
				return null;
			}
			WriteCallbackInfo callbackInfo = GetCallbackInfo(xmlQualifiedName);
			if (callbackInfo == null)
			{
				return ReadTypedPrimitive(xmlQualifiedName, reportUnknown: true);
			}
			return callbackInfo.Callback();
		}
		if (text.StartsWith("#"))
		{
			text = text.Substring(1);
		}
		readCount++;
		Reader.Skip();
		if (TargetReady(text))
		{
			fixupReference = null;
			return GetTarget(text);
		}
		fixupReference = text;
		return null;
	}

	/// <summary>Populates an object from its XML representation at the current location of the <see cref="T:System.Xml.XmlReader" />. </summary>
	/// <param name="serializable">An <see cref="T:System.Xml.Serialization.IXmlSerializable" /> that corresponds to the current position of the <see cref="T:System.Xml.XmlReader" />.</param>
	/// <returns>An object that implements the <see cref="T:System.Xml.Serialization.IXmlSerializable" /> interface with its members populated from the location of the <see cref="T:System.Xml.XmlReader" />.</returns>
	protected IXmlSerializable ReadSerializable(IXmlSerializable serializable)
	{
		if (ReadNull())
		{
			return null;
		}
		int depth = reader.Depth;
		readCount++;
		serializable.ReadXml(reader);
		Reader.MoveToContent();
		while (reader.Depth > depth)
		{
			reader.Skip();
		}
		if (reader.Depth == depth && reader.NodeType == XmlNodeType.EndElement)
		{
			reader.ReadEndElement();
		}
		return serializable;
	}

	/// <summary>This method supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	/// <param name="serializable">An IXmlSerializable object that corresponds to the current position of the XMLReader.</param>
	/// <param name="wrappedAny">Specifies whether the serializable object is wrapped.</param>
	/// <returns>An object that implements the IXmlSerializable interface with its members populated from the location of the XmlReader.</returns>
	protected IXmlSerializable ReadSerializable(IXmlSerializable serializable, bool wrappedAny)
	{
		string text = null;
		string text2 = null;
		if (wrappedAny)
		{
			text = reader.LocalName;
			text2 = reader.NamespaceURI;
			reader.Read();
			reader.MoveToContent();
		}
		serializable.ReadXml(reader);
		if (wrappedAny)
		{
			while (reader.NodeType == XmlNodeType.Whitespace)
			{
				reader.Skip();
			}
			if (reader.NodeType == XmlNodeType.None)
			{
				reader.Skip();
			}
			if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == text && reader.NamespaceURI == text2)
			{
				reader.Read();
			}
		}
		return serializable;
	}

	/// <summary>Produces the result of a call to the <see cref="M:System.Xml.XmlReader.ReadString" /> method appended to the input value. </summary>
	/// <param name="value">A string to prefix to the result of a call to the <see cref="M:System.Xml.XmlReader.ReadString" /> method.</param>
	/// <returns>The result of call to the <see cref="M:System.Xml.XmlReader.ReadString" /> method appended to the input value.</returns>
	protected string ReadString(string value)
	{
		readCount++;
		if (value == null || value == string.Empty)
		{
			return reader.ReadString();
		}
		return value + reader.ReadString();
	}

	/// <summary>Gets the value of the XML node at which the <see cref="T:System.Xml.XmlReader" /> is currently positioned. </summary>
	/// <param name="type">The <see cref="T:System.Xml.XmlQualifiedName" /> that represents the simple data type for the current location of the <see cref="T:System.Xml.XmlReader" />.</param>
	/// <returns>The value of the node as a .NET Framework value type, if the value is a simple XML Schema data type.</returns>
	protected object ReadTypedPrimitive(XmlQualifiedName type)
	{
		return ReadTypedPrimitive(type, reportUnknown: false);
	}

	private object ReadTypedPrimitive(XmlQualifiedName qname, bool reportUnknown)
	{
		if (qname == null)
		{
			qname = GetXsiType();
		}
		TypeData typeData = TypeTranslator.FindPrimitiveTypeData(qname.Name);
		if (typeData == null || typeData.SchemaType != SchemaTypes.Primitive)
		{
			readCount++;
			XmlNode xmlNode = Document.ReadNode(reader);
			if (reportUnknown)
			{
				OnUnknownNode(xmlNode, null, null);
			}
			if (xmlNode.ChildNodes.Count == 0 && xmlNode.Attributes.Count == 0)
			{
				return new object();
			}
			if (!(xmlNode is XmlElement xmlElement))
			{
				return new XmlNode[1] { xmlNode };
			}
			XmlNode[] array = new XmlNode[xmlElement.Attributes.Count + xmlElement.ChildNodes.Count];
			int num = 0;
			foreach (XmlNode attribute in xmlElement.Attributes)
			{
				array[num++] = attribute;
			}
			{
				foreach (XmlNode childNode in xmlElement.ChildNodes)
				{
					array[num++] = childNode;
				}
				return array;
			}
		}
		if (typeData.Type == typeof(XmlQualifiedName))
		{
			return ReadNullableQualifiedName();
		}
		readCount++;
		return XmlCustomFormatter.FromXmlString(typeData, Reader.ReadElementString());
	}

	/// <summary>Instructs the <see cref="T:System.Xml.XmlReader" /> to read the XML node at its current position. </summary>
	/// <param name="wrapped">
	///       <see langword="true" /> to read content only after reading the element's start element; otherwise, <see langword="false" />.</param>
	/// <returns>An <see cref="T:System.Xml.XmlNode" /> that represents the XML node that has been read.</returns>
	protected XmlNode ReadXmlNode(bool wrapped)
	{
		readCount++;
		XmlNode xmlNode = Document.ReadNode(reader);
		if (wrapped)
		{
			return xmlNode.FirstChild;
		}
		return xmlNode;
	}

	/// <summary>Instructs the <see cref="T:System.Xml.XmlReader" /> to read an XML document root element at its current position.</summary>
	/// <param name="wrapped">
	///       <see langword="true" /> if the method should read content only after reading the element's start element; otherwise, <see langword="false" />.</param>
	/// <returns>An <see cref="T:System.Xml.XmlDocument" /> that contains the root element that has been read.</returns>
	protected XmlDocument ReadXmlDocument(bool wrapped)
	{
		readCount++;
		if (wrapped)
		{
			reader.ReadStartElement();
		}
		reader.MoveToContent();
		XmlDocument xmlDocument = new XmlDocument(reader.NameTable);
		XmlNode newChild = xmlDocument.ReadNode(reader);
		xmlDocument.AppendChild(newChild);
		if (wrapped)
		{
			reader.ReadEndElement();
		}
		return xmlDocument;
	}

	/// <summary>Stores an object to be deserialized from a SOAP-encoded <see langword="multiRef" /> element.</summary>
	/// <param name="o">The object to be deserialized.</param>
	protected void Referenced(object o)
	{
		if (o != null)
		{
			if (referencedObjects == null)
			{
				referencedObjects = new Hashtable();
			}
			referencedObjects[o] = o;
		}
	}

	/// <summary>Ensures that a given array, or a copy, is no larger than a specified length. </summary>
	/// <param name="a">The array that is being checked.</param>
	/// <param name="length">The maximum length of the array.</param>
	/// <param name="elementType">The <see cref="T:System.Type" /> of the array's elements.</param>
	/// <param name="isNullable">
	///       <see langword="true" /> if <see langword="null" /> for the array, if present for the input array, can be returned; otherwise, a new, smaller array.</param>
	/// <returns>The existing <see cref="T:System.Array" />, if it is already small enough; otherwise, a new, smaller array that contains the original array's elements up to the size of<paramref name=" length" />.</returns>
	protected Array ShrinkArray(Array a, int length, Type elementType, bool isNullable)
	{
		if (length == 0 && isNullable)
		{
			return null;
		}
		if (a == null)
		{
			return Array.CreateInstance(elementType, length);
		}
		if (a.Length == length)
		{
			return a;
		}
		Array array = Array.CreateInstance(elementType, length);
		Array.Copy(a, array, length);
		return array;
	}

	/// <summary>Instructs the <see cref="T:System.Xml.XmlReader" /> to read the string value at its current position and return it as a base-64 byte array.</summary>
	/// <param name="isNull">
	///       <see langword="true" /> to return <see langword="null" />; <see langword="false" /> to return a base-64 byte array.</param>
	/// <returns>A base-64 byte array; otherwise, <see langword="null" /> if the value of the <paramref name="isNull" /> parameter is <see langword="true" />.</returns>
	protected byte[] ToByteArrayBase64(bool isNull)
	{
		readCount++;
		if (isNull)
		{
			Reader.ReadString();
			return null;
		}
		return ToByteArrayBase64(Reader.ReadString());
	}

	/// <summary>Produces a base-64 byte array from an input string. </summary>
	/// <param name="value">A string to translate into a base-64 byte array.</param>
	/// <returns>A base-64 byte array.</returns>
	protected static byte[] ToByteArrayBase64(string value)
	{
		return Convert.FromBase64String(value);
	}

	/// <summary>Instructs the <see cref="T:System.Xml.XmlReader" /> to read the string value at its current position and return it as a hexadecimal byte array.</summary>
	/// <param name="isNull">
	///       <see langword="true" /> to return <see langword="null" />; <see langword="false" /> to return a hexadecimal byte array.</param>
	/// <returns>A hexadecimal byte array; otherwise, <see langword="null" /> if the value of the <paramref name="isNull" /> parameter is true. </returns>
	protected byte[] ToByteArrayHex(bool isNull)
	{
		readCount++;
		if (isNull)
		{
			Reader.ReadString();
			return null;
		}
		return ToByteArrayHex(Reader.ReadString());
	}

	/// <summary>Produces a hexadecimal byte array from an input string.</summary>
	/// <param name="value">A string to translate into a hexadecimal byte array.</param>
	/// <returns>A hexadecimal byte array.</returns>
	protected static byte[] ToByteArrayHex(string value)
	{
		return XmlConvert.FromBinHexString(value);
	}

	/// <summary>Produces a <see cref="T:System.Char" /> object from an input string. </summary>
	/// <param name="value">A string to translate into a <see cref="T:System.Char" /> object.</param>
	/// <returns>A <see cref="T:System.Char" /> object.</returns>
	protected static char ToChar(string value)
	{
		return XmlCustomFormatter.ToChar(value);
	}

	/// <summary>Produces a <see cref="T:System.DateTime" /> object from an input string. </summary>
	/// <param name="value">A string to translate into a <see cref="T:System.DateTime" /> class object.</param>
	/// <returns>A <see cref="T:System.DateTime" />object.</returns>
	protected static DateTime ToDate(string value)
	{
		return XmlCustomFormatter.ToDate(value);
	}

	/// <summary>Produces a <see cref="T:System.DateTime" /> object from an input string. </summary>
	/// <param name="value">A string to translate into a <see cref="T:System.DateTime" /> object.</param>
	/// <returns>A <see cref="T:System.DateTime" /> object.</returns>
	protected static DateTime ToDateTime(string value)
	{
		return XmlCustomFormatter.ToDateTime(value);
	}

	/// <summary>Produces a numeric enumeration value from a string that consists of delimited identifiers that represent constants from the enumerator list. </summary>
	/// <param name="value">A string that consists of delimited identifiers where each identifier represents a constant from the set enumerator list.</param>
	/// <param name="h">A <see cref="T:System.Collections.Hashtable" /> that consists of the identifiers as keys and the constants as integral numbers.</param>
	/// <param name="typeName">The name of the enumeration type.</param>
	/// <returns>A long value that consists of the enumeration value as a series of bitwise <see langword="OR" /> operations.</returns>
	protected static long ToEnum(string value, Hashtable h, string typeName)
	{
		return XmlCustomFormatter.ToEnum(value, h, typeName, validate: true);
	}

	/// <summary>Produces a <see cref="T:System.DateTime" /> from a string that represents the time. </summary>
	/// <param name="value">A string to translate into a <see cref="T:System.DateTime" /> object.</param>
	/// <returns>A <see cref="T:System.DateTime" /> object.</returns>
	protected static DateTime ToTime(string value)
	{
		return XmlCustomFormatter.ToTime(value);
	}

	/// <summary>Decodes an XML name.</summary>
	/// <param name="value">An XML name to be decoded.</param>
	/// <returns>A decoded string.</returns>
	protected static string ToXmlName(string value)
	{
		return XmlCustomFormatter.ToXmlName(value);
	}

	/// <summary>Decodes an XML name.</summary>
	/// <param name="value">An XML name to be decoded.</param>
	/// <returns>A decoded string.</returns>
	protected static string ToXmlNCName(string value)
	{
		return XmlCustomFormatter.ToXmlNCName(value);
	}

	/// <summary>Decodes an XML name.</summary>
	/// <param name="value">An XML name to be decoded.</param>
	/// <returns>A decoded string.</returns>
	protected static string ToXmlNmToken(string value)
	{
		return XmlCustomFormatter.ToXmlNmToken(value);
	}

	/// <summary>Decodes an XML name.</summary>
	/// <param name="value">An XML name to be decoded.</param>
	/// <returns>A decoded string.</returns>
	protected static string ToXmlNmTokens(string value)
	{
		return XmlCustomFormatter.ToXmlNmTokens(value);
	}

	/// <summary>Obtains an <see cref="T:System.Xml.XmlQualifiedName" /> from a name that may contain a prefix. </summary>
	/// <param name="value">A name that may contain a prefix.</param>
	/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> that represents a namespace-qualified XML name.</returns>
	protected XmlQualifiedName ToXmlQualifiedName(string value)
	{
		int num = value.LastIndexOf(':');
		string array = XmlConvert.DecodeName(value);
		string name;
		string text;
		if (num < 0)
		{
			name = reader.NameTable.Add(array);
			text = reader.LookupNamespace(string.Empty);
		}
		else
		{
			string text2 = value.Substring(0, num);
			text = reader.LookupNamespace(text2);
			if (text == null)
			{
				throw new InvalidOperationException("namespace " + text2 + " not defined");
			}
			name = reader.NameTable.Add(value.Substring(num + 1));
		}
		return new XmlQualifiedName(name, text);
	}

	/// <summary>Raises an <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownAttribute" /> event for the current position of the <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="o">An object that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is attempting to deserialize, subsequently accessible through the <see cref="P:System.Xml.Serialization.XmlAttributeEventArgs.ObjectBeingDeserialized" /> property.</param>
	/// <param name="attr">An <see cref="T:System.Xml.XmlAttribute" /> that represents the attribute in question.</param>
	protected void UnknownAttribute(object o, XmlAttribute attr)
	{
		UnknownAttribute(o, attr, null);
	}

	/// <summary>Raises an <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownAttribute" /> event for the current position of the <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="o">An object that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is attempting to deserialize, subsequently accessible through the <see cref="P:System.Xml.Serialization.XmlAttributeEventArgs.ObjectBeingDeserialized" /> property.</param>
	/// <param name="attr">A <see cref="T:System.Xml.XmlAttribute" /> that represents the attribute in question.</param>
	/// <param name="qnames">A comma-delimited list of XML qualified names.</param>
	protected void UnknownAttribute(object o, XmlAttribute attr, string qnames)
	{
		int lineNumber;
		int linePosition;
		if (Reader is XmlTextReader)
		{
			lineNumber = ((XmlTextReader)Reader).LineNumber;
			linePosition = ((XmlTextReader)Reader).LinePosition;
		}
		else
		{
			lineNumber = 0;
			linePosition = 0;
		}
		XmlAttributeEventArgs e = new XmlAttributeEventArgs(attr, lineNumber, linePosition, o, qnames);
		if (eventSource != null)
		{
			eventSource.OnUnknownAttribute(e);
		}
	}

	/// <summary>Raises an <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event for the current position of the <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="o">The <see cref="T:System.Object" /> that is being deserialized.</param>
	/// <param name="elem">The <see cref="T:System.Xml.XmlElement" /> for which an event is raised.</param>
	protected void UnknownElement(object o, XmlElement elem)
	{
		UnknownElement(o, elem, null);
	}

	/// <summary>Raises an <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event for the current position of the <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="o">An object that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is attempting to deserialize, subsequently accessible through the <see cref="P:System.Xml.Serialization.XmlAttributeEventArgs.ObjectBeingDeserialized" /> property.</param>
	/// <param name="elem">The <see cref="T:System.Xml.XmlElement" /> for which an event is raised.</param>
	/// <param name="qnames">A comma-delimited list of XML qualified names.</param>
	protected void UnknownElement(object o, XmlElement elem, string qnames)
	{
		int lineNumber;
		int linePosition;
		if (Reader is XmlTextReader)
		{
			lineNumber = ((XmlTextReader)Reader).LineNumber;
			linePosition = ((XmlTextReader)Reader).LinePosition;
		}
		else
		{
			lineNumber = 0;
			linePosition = 0;
		}
		XmlElementEventArgs e = new XmlElementEventArgs(elem, lineNumber, linePosition, o, qnames);
		if (eventSource != null)
		{
			eventSource.OnUnknownElement(e);
		}
	}

	/// <summary>Raises an <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event for the current position of the <see cref="T:System.Xml.XmlReader" />. </summary>
	/// <param name="o">The object that is being deserialized.</param>
	protected void UnknownNode(object o)
	{
		UnknownNode(o, null);
	}

	/// <summary>Raises an <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event for the current position of the <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="o">The object being deserialized.</param>
	/// <param name="qnames">A comma-delimited list of XML qualified names.</param>
	protected void UnknownNode(object o, string qnames)
	{
		OnUnknownNode(ReadXmlNode(wrapped: false), o, qnames);
	}

	private void OnUnknownNode(XmlNode node, object o, string qnames)
	{
		int lineNumber;
		int linePosition;
		if (Reader is XmlTextReader)
		{
			lineNumber = ((XmlTextReader)Reader).LineNumber;
			linePosition = ((XmlTextReader)Reader).LinePosition;
		}
		else
		{
			lineNumber = 0;
			linePosition = 0;
		}
		if (node is XmlAttribute)
		{
			UnknownAttribute(o, (XmlAttribute)node, qnames);
			return;
		}
		if (node is XmlElement)
		{
			UnknownElement(o, (XmlElement)node, qnames);
			return;
		}
		if (eventSource != null)
		{
			eventSource.OnUnknownNode(new XmlNodeEventArgs(node, lineNumber, linePosition, o));
		}
		if (Reader.ReadState != ReadState.EndOfFile)
		{
			return;
		}
		throw new InvalidOperationException("End of document found");
	}

	/// <summary>Raises an <see cref="E:System.Xml.Serialization.XmlSerializer.UnreferencedObject" /> event for the current position of the <see cref="T:System.Xml.XmlReader" />.</summary>
	/// <param name="id">A unique string that is used to identify the unreferenced object, subsequently accessible through the <see cref="P:System.Xml.Serialization.UnreferencedObjectEventArgs.UnreferencedId" /> property.</param>
	/// <param name="o">An object that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is attempting to deserialize, subsequently accessible through the <see cref="P:System.Xml.Serialization.UnreferencedObjectEventArgs.UnreferencedObject" /> property.</param>
	protected void UnreferencedObject(string id, object o)
	{
		if (eventSource != null)
		{
			eventSource.OnUnreferencedObject(new UnreferencedObjectEventArgs(o, id));
		}
	}

	/// <summary>Removes all occurrences of white space characters from the beginning and end of the specified string.</summary>
	/// <param name="value">The string that will have its white space trimmed.</param>
	/// <returns>The trimmed string.</returns>
	protected string CollapseWhitespace(string value)
	{
		return value?.Trim();
	}

	/// <summary>Populates an object from its XML representation at the current location of the <see cref="T:System.Xml.XmlReader" />, with an option to read the inner element.</summary>
	/// <param name="xsdDerived">The local name of the derived XML Schema data type.</param>
	/// <param name="nsDerived">The namespace of the derived XML Schema data type.</param>
	/// <param name="xsdBase">The local name of the base XML Schema data type.</param>
	/// <param name="nsBase">The namespace of the base XML Schema data type.</param>
	/// <param name="clrDerived">The namespace of the derived .NET Framework type.</param>
	/// <param name="clrBase">The name of the base .NET Framework type.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	[System.MonoTODO]
	protected Exception CreateBadDerivationException(string xsdDerived, string nsDerived, string xsdBase, string nsBase, string clrDerived, string clrBase)
	{
		throw new NotImplementedException();
	}

	/// <summary>Creates an <see cref="T:System.InvalidCastException" /> that indicates that an explicit reference conversion failed.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> that an object cannot be cast to. This type is incorporated into the exception message.</param>
	/// <param name="value">The object that cannot be cast. This object is incorporated into the exception message.</param>
	/// <param name="id">A string identifier.</param>
	/// <returns>An <see cref="T:System.InvalidCastException" /> exception.</returns>
	[System.MonoTODO]
	protected Exception CreateInvalidCastException(Type type, object value, string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that a derived type that is mapped to an XML Schema data type cannot be located.</summary>
	/// <param name="name">The local name of the XML Schema data type that is mapped to the unavailable derived type.</param>
	/// <param name="ns">The namespace of the XML Schema data type that is mapped to the unavailable derived type.</param>
	/// <param name="clrType">The full name of the .NET Framework base type for which a derived type cannot be located.</param>
	/// <returns>An <see cref="T:System.InvalidOperationException" /> exception.</returns>
	[System.MonoTODO]
	protected Exception CreateMissingIXmlSerializableType(string name, string ns, string clrType)
	{
		throw new NotImplementedException();
	}

	/// <summary>Returns the result of a call to the <see cref="M:System.Xml.XmlReader.ReadString" /> method of the <see cref="T:System.Xml.XmlReader" /> class, trimmed of white space if needed, and appended to the input value.</summary>
	/// <param name="value">A string that will be appended to.</param>
	/// <param name="trim">
	///       <see langword="true" /> if the result of the read operation should be trimmed; otherwise, <see langword="false" />.</param>
	/// <returns>The result of the read operation appended to the input value.</returns>
	protected string ReadString(string value, bool trim)
	{
		readCount++;
		string text = reader.ReadString();
		if (text != null && trim)
		{
			text = text.Trim();
		}
		if (value == null || value.Length == 0)
		{
			return text;
		}
		return value + text;
	}

	/// <summary>Reads an XML element that allows null values (<see langword="xsi:nil = 'true'" />) and returns a generic <see cref="T:System.Nullable`1" /> value. </summary>
	/// <param name="type">The <see cref="T:System.Xml.XmlQualifiedName" /> that represents the simple data type for the current location of the <see cref="T:System.Xml.XmlReader" />.</param>
	/// <returns>A generic <see cref="T:System.Nullable`1" /> that represents a null XML value.</returns>
	[System.MonoTODO]
	protected object ReadTypedNull(XmlQualifiedName type)
	{
		throw new NotImplementedException();
	}

	/// <summary>Gets a dynamically generated assembly by name.</summary>
	/// <param name="assemblyFullName">The full name of the assembly.</param>
	/// <returns>A dynamically generated <see cref="T:System.Reflection.Assembly" />.</returns>
	[System.MonoTODO]
	protected static Assembly ResolveDynamicAssembly(string assemblyFullName)
	{
		throw new NotImplementedException();
	}
}
