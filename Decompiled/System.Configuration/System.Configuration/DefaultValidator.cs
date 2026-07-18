using Unity;

namespace System.Configuration;

/// <summary>Provides validation of an object. This class cannot be inherited.</summary>
public sealed class DefaultValidator : ConfigurationValidatorBase
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.DefaultValidator" /> class.</summary>
	public DefaultValidator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Determines whether an object can be validated, based on type.</summary>
	/// <param name="type">The object type.</param>
	/// <returns>
	///   <see langword="true" /> for all types being validated.</returns>
	public override bool CanValidate(Type type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Determines whether the value of an object is valid.</summary>
	/// <param name="value">The object value.</param>
	public override void Validate(object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
