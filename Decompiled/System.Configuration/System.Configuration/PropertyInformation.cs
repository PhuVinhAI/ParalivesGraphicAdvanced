using System.ComponentModel;
using Unity;

namespace System.Configuration;

/// <summary>Contains meta-information on an individual property within the configuration. This type cannot be inherited.</summary>
public sealed class PropertyInformation
{
	/// <summary>Gets the <see cref="T:System.ComponentModel.TypeConverter" /> object related to the configuration attribute.</summary>
	/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> object.</returns>
	public TypeConverter Converter
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets an object containing the default value related to a configuration attribute.</summary>
	/// <returns>An object containing the default value of the configuration attribute.</returns>
	public object DefaultValue
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the description of the object that corresponds to a configuration attribute.</summary>
	/// <returns>The description of the configuration attribute.</returns>
	public string Description
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value specifying whether the configuration attribute is a key.</summary>
	/// <returns>
	///   <see langword="true" /> if the configuration attribute is a key; otherwise, <see langword="false" />.</returns>
	public bool IsKey
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value specifying whether the configuration attribute is locked.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.PropertyInformation" /> object is locked; otherwise, <see langword="false" />.</returns>
	public bool IsLocked
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value specifying whether the configuration attribute has been modified.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.PropertyInformation" /> object has been modified; otherwise, <see langword="false" />.</returns>
	public bool IsModified
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value specifying whether the configuration attribute is required.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.PropertyInformation" /> object is required; otherwise, <see langword="false" />.</returns>
	public bool IsRequired
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the line number in the configuration file related to the configuration attribute.</summary>
	/// <returns>A line number of the configuration file.</returns>
	public int LineNumber
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the name of the object that corresponds to a configuration attribute.</summary>
	/// <returns>The name of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
	public string Name
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the source file that corresponds to a configuration attribute.</summary>
	/// <returns>The source file of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
	public string Source
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the <see cref="T:System.Type" /> of the object that corresponds to a configuration attribute.</summary>
	/// <returns>The <see cref="T:System.Type" /> of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
	public Type Type
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a <see cref="T:System.Configuration.ConfigurationValidatorBase" /> object related to the configuration attribute.</summary>
	/// <returns>A <see cref="T:System.Configuration.ConfigurationValidatorBase" /> object.</returns>
	public ConfigurationValidatorBase Validator
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets an object containing the value related to a configuration attribute.</summary>
	/// <returns>An object containing the value for the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
	public object Value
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

	/// <summary>Gets a <see cref="T:System.Configuration.PropertyValueOrigin" /> object related to the configuration attribute.</summary>
	/// <returns>A <see cref="T:System.Configuration.PropertyValueOrigin" /> object.</returns>
	public PropertyValueOrigin ValueOrigin
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PropertyValueOrigin);
		}
	}

	internal PropertyInformation()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
