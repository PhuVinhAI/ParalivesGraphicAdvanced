using Unity;

namespace System.Configuration;

/// <summary>Converts between a string and an enumeration type.</summary>
public sealed class GenericEnumConverter : ConfigurationConverterBase
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.GenericEnumConverter" /> class.</summary>
	/// <param name="typeEnum">The enumeration type to convert.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="typeEnum" /> is <see langword="null" />.</exception>
	public GenericEnumConverter(Type typeEnum)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
