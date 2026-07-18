using System.Configuration;
using Unity;

namespace System.Xml.Serialization.Configuration;

/// <summary>Handles configuration settings for XML serialization of <see cref="T:System.DateTime" /> instances.</summary>
public sealed class DateTimeSerializationSection : ConfigurationSection
{
	/// <summary>Determines XML serialization format of <see cref="T:System.DateTime" /> objects.</summary>
	public enum DateTimeSerializationMode
	{
		/// <summary>Same as <see langword="Roundtrip" />.</summary>
		Default = 0,
		/// <summary>The serializer formats all <see cref="T:System.DateTime" /> objects as local time. This is for version 1.0 and 1.1 compatibility.</summary>
		Local = 2,
		/// <summary>The serializer examines individual <see cref="T:System.DateTime" /> instances to determine the serialization format: UTC, local, or unspecified.</summary>
		Roundtrip = 1
	}

	/// <summary>Gets or sets a value that determines the serialization format.</summary>
	/// <returns>One of the <see cref="T:System.Xml.Serialization.Configuration.DateTimeSerializationSection.DateTimeSerializationMode" /> values.</returns>
	public DateTimeSerializationMode Mode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(DateTimeSerializationMode);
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.DateTimeSerializationSection" /> class.</summary>
	public DateTimeSerializationSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
