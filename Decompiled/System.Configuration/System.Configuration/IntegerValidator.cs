using Unity;

namespace System.Configuration;

/// <summary>Provides validation of an <see cref="T:System.Int32" /> value.</summary>
public class IntegerValidator : ConfigurationValidatorBase
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IntegerValidator" /> class.</summary>
	/// <param name="minValue">An <see cref="T:System.Int32" /> object that specifies the minimum value.</param>
	/// <param name="maxValue">An <see cref="T:System.Int32" /> object that specifies the maximum value.</param>
	public IntegerValidator(int minValue, int maxValue)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IntegerValidator" /> class.</summary>
	/// <param name="minValue">An <see cref="T:System.Int32" /> object that specifies the minimum value.</param>
	/// <param name="maxValue">An <see cref="T:System.Int32" /> object that specifies the maximum value.</param>
	/// <param name="rangeIsExclusive">
	///   <see langword="true" /> to specify that the validation range is exclusive. Inclusive means the value to be validated must be within the specified range; exclusive means that it must be below the minimum or above the maximum.</param>
	public IntegerValidator(int minValue, int maxValue, bool rangeIsExclusive)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IntegerValidator" /> class.</summary>
	/// <param name="minValue">An <see cref="T:System.Int32" /> object that specifies the minimum length of the integer value.</param>
	/// <param name="maxValue">An <see cref="T:System.Int32" /> object that specifies the maximum length of the integer value.</param>
	/// <param name="rangeIsExclusive">A <see cref="T:System.Boolean" /> value that specifies whether the validation range is exclusive.</param>
	/// <param name="resolution">An <see cref="T:System.Int32" /> object that specifies a value that must be matched.</param>
	/// <exception cref="T:System.ArgumentOutOfRangeException">
	///   <paramref name="resolution" /> is less than <see langword="0" />.  
	/// -or-
	///  <paramref name="minValue" /> is greater than <paramref name="maxValue" />.</exception>
	public IntegerValidator(int minValue, int maxValue, bool rangeIsExclusive, int resolution)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Determines whether the type of the object can be validated.</summary>
	/// <param name="type">The type of the object.</param>
	/// <returns>
	///   <see langword="true" /> if the <paramref name="type" /> parameter matches an <see cref="T:System.Int32" /> value; otherwise, <see langword="false" />.</returns>
	public override bool CanValidate(Type type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Determines whether the value of an object is valid.</summary>
	/// <param name="value">The value to be validated.</param>
	public override void Validate(object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
