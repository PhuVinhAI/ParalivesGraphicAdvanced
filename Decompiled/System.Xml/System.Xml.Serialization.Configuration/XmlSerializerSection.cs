using System.Configuration;
using Unity;

namespace System.Xml.Serialization.Configuration;

/// <summary>Handles the XML elements used to configure XML serialization. </summary>
public sealed class XmlSerializerSection : ConfigurationSection
{
	/// <summary>Gets or sets a value that determines whether an additional check of progress of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is done.</summary>
	/// <returns>
	///     <see langword="true" /> if the check is made; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	public bool CheckDeserializeAdvances
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Returns the location that was specified for the creation of the temporary file.</summary>
	/// <returns>The location that was specified for the creation of the temporary file.</returns>
	public string TempFilesLocation
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value that indicates whether the specified object uses legacy serializer generation.</summary>
	/// <returns>
	///     <see langword="true" /> if the object uses legacy serializer generation; otherwise, <see langword="false" />.</returns>
	public bool UseLegacySerializerGeneration
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.XmlSerializerSection" /> class. </summary>
	public XmlSerializerSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
