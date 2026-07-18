using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Xml.Linq;

/// <summary>Represents a name of an XML element or attribute.</summary>
[Serializable]
[KnownType(typeof(NameSerializer))]
public sealed class XName : IEquatable<XName>, ISerializable
{
	private XNamespace ns;

	private string localName;

	private int hashCode;

	/// <summary>Gets the local (unqualified) part of the name.</summary>
	/// <returns>A <see cref="T:System.String" /> that contains the local (unqualified) part of the name.</returns>
	public string LocalName => localName;

	/// <summary>Gets the namespace part of the fully qualified name.</summary>
	/// <returns>An <see cref="T:System.Xml.Linq.XNamespace" /> that contains the namespace part of the name.</returns>
	public XNamespace Namespace => ns;

	/// <summary>Returns the URI of the <see cref="T:System.Xml.Linq.XNamespace" /> for this <see cref="T:System.Xml.Linq.XName" />.</summary>
	/// <returns>The URI of the <see cref="T:System.Xml.Linq.XNamespace" /> for this <see cref="T:System.Xml.Linq.XName" />.</returns>
	public string NamespaceName => ns.NamespaceName;

	internal XName(XNamespace ns, string localName)
	{
		this.ns = ns;
		this.localName = XmlConvert.VerifyNCName(localName);
		hashCode = ns.GetHashCode() ^ localName.GetHashCode();
	}

	/// <summary>Returns the expanded XML name in the format {namespace}localname.</summary>
	/// <returns>A <see cref="T:System.String" /> that contains the expanded XML name in the format {namespace}localname.</returns>
	public override string ToString()
	{
		if (ns.NamespaceName.Length == 0)
		{
			return localName;
		}
		return "{" + ns.NamespaceName + "}" + localName;
	}

	/// <summary>Gets an <see cref="T:System.Xml.Linq.XName" /> object from an expanded name.</summary>
	/// <param name="expandedName">A <see cref="T:System.String" /> that contains an expanded XML name in the format {namespace}localname.</param>
	/// <returns>An <see cref="T:System.Xml.Linq.XName" /> object constructed from the expanded name.</returns>
	public static XName Get(string expandedName)
	{
		if (expandedName == null)
		{
			throw new ArgumentNullException("expandedName");
		}
		if (expandedName.Length == 0)
		{
			throw new ArgumentException(Res.GetString("Argument_InvalidExpandedName", expandedName));
		}
		if (expandedName[0] == '{')
		{
			int num = expandedName.LastIndexOf('}');
			if (num <= 1 || num == expandedName.Length - 1)
			{
				throw new ArgumentException(Res.GetString("Argument_InvalidExpandedName", expandedName));
			}
			return XNamespace.Get(expandedName, 1, num - 1).GetName(expandedName, num + 1, expandedName.Length - num - 1);
		}
		return XNamespace.None.GetName(expandedName);
	}

	/// <summary>Gets an <see cref="T:System.Xml.Linq.XName" /> object from a local name and a namespace.</summary>
	/// <param name="localName">A local (unqualified) name.</param>
	/// <param name="namespaceName">An XML namespace.</param>
	/// <returns>An <see cref="T:System.Xml.Linq.XName" /> object created from the specified local name and namespace.</returns>
	public static XName Get(string localName, string namespaceName)
	{
		return XNamespace.Get(namespaceName).GetName(localName);
	}

	/// <summary>Converts a string formatted as an expanded XML name (that is,{namespace}localname) to an <see cref="T:System.Xml.Linq.XName" /> object.</summary>
	/// <param name="expandedName">A string that contains an expanded XML name in the format {namespace}localname.</param>
	/// <returns>An <see cref="T:System.Xml.Linq.XName" /> object constructed from the expanded name.</returns>
	[CLSCompliant(false)]
	public static implicit operator XName(string expandedName)
	{
		if (expandedName == null)
		{
			return null;
		}
		return Get(expandedName);
	}

	/// <summary>Determines whether the specified <see cref="T:System.Xml.Linq.XName" /> is equal to this <see cref="T:System.Xml.Linq.XName" />.</summary>
	/// <param name="obj">The <see cref="T:System.Xml.Linq.XName" /> to compare to the current <see cref="T:System.Xml.Linq.XName" />.</param>
	/// <returns>
	///   <see langword="true" /> if the specified <see cref="T:System.Xml.Linq.XName" /> is equal to the current <see cref="T:System.Xml.Linq.XName" />; otherwise <see langword="false" />.</returns>
	public override bool Equals(object obj)
	{
		return this == obj;
	}

	/// <summary>Gets a hash code for this <see cref="T:System.Xml.Linq.XName" />.</summary>
	/// <returns>An <see cref="T:System.Int32" /> that contains the hash code for the <see cref="T:System.Xml.Linq.XName" />.</returns>
	public override int GetHashCode()
	{
		return hashCode;
	}

	/// <summary>Returns a value indicating whether two instances of <see cref="T:System.Xml.Linq.XName" /> are equal.</summary>
	/// <param name="left">The first <see cref="T:System.Xml.Linq.XName" /> to compare.</param>
	/// <param name="right">The second <see cref="T:System.Xml.Linq.XName" /> to compare.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="left" /> and <paramref name="right" /> are equal; otherwise <see langword="false" />.</returns>
	public static bool operator ==(XName left, XName right)
	{
		return (object)left == right;
	}

	/// <summary>Returns a value indicating whether two instances of <see cref="T:System.Xml.Linq.XName" /> are not equal.</summary>
	/// <param name="left">The first <see cref="T:System.Xml.Linq.XName" /> to compare.</param>
	/// <param name="right">The second <see cref="T:System.Xml.Linq.XName" /> to compare.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="left" /> and <paramref name="right" /> are not equal; otherwise <see langword="false" />.</returns>
	public static bool operator !=(XName left, XName right)
	{
		return (object)left != right;
	}

	/// <summary>Indicates whether the current <see cref="T:System.Xml.Linq.XName" /> is equal to the specified <see cref="T:System.Xml.Linq.XName" />.</summary>
	/// <param name="other">The <see cref="T:System.Xml.Linq.XName" /> to compare with this <see cref="T:System.Xml.Linq.XName" />.</param>
	/// <returns>
	///   <see langword="true" /> if this <see cref="T:System.Xml.Linq.XName" /> is equal to the specified <see cref="T:System.Xml.Linq.XName" />, otherwise <see langword="false" />.</returns>
	bool IEquatable<XName>.Equals(XName other)
	{
		return (object)this == other;
	}

	/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data required to serialize the target object.</summary>
	/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
	/// <param name="context">The destination (see <see cref="T:System.Runtime.Serialization.StreamingContext" />) for this serialization.</param>
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("name", ToString());
		info.SetType(typeof(NameSerializer));
	}

	internal XName()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
