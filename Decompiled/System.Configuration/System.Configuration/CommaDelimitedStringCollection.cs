using System.Collections.Specialized;
using System.Reflection;
using Unity;

namespace System.Configuration;

/// <summary>Represents a collection of string elements separated by commas. This class cannot be inherited.</summary>
[DefaultMember("Item")]
public sealed class CommaDelimitedStringCollection : StringCollection
{
	/// <summary>Gets a value that specifies whether the collection has been modified.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.CommaDelimitedStringCollection" /> has been modified; otherwise, <see langword="false" />.</returns>
	public bool IsModified
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Creates a new instance of the <see cref="T:System.Configuration.CommaDelimitedStringCollection" /> class.</summary>
	public CommaDelimitedStringCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a copy of the collection.</summary>
	/// <returns>A copy of the <see cref="T:System.Configuration.CommaDelimitedStringCollection" />.</returns>
	public CommaDelimitedStringCollection Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Sets the collection object to read-only.</summary>
	public void SetReadOnly()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
