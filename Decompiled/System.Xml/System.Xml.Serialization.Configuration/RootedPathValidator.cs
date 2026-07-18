using System.Configuration;
using Unity;

namespace System.Xml.Serialization.Configuration;

/// <summary>Validates the rules governing the use of the tempFilesLocation configuration switch. </summary>
public class RootedPathValidator : ConfigurationValidatorBase
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.RootedPathValidator" /> class. </summary>
	public RootedPathValidator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Determines whether the type of the object can be validated.</summary>
	/// <param name="type">The type of the object.</param>
	/// <returns>
	///     <see langword="true" /> if the <paramref name="type" /> parameter matches a valid <see langword="XMLSerializer" /> object; otherwise, <see langword="false" />.</returns>
	public override bool CanValidate(Type type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Determines whether the value of an object is valid.</summary>
	/// <param name="value">The value of an object.</param>
	public override void Validate(object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
