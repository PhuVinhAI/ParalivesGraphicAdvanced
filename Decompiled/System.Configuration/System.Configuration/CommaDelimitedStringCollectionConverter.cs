using Unity;

namespace System.Configuration;

/// <summary>Converts a comma-delimited string value to and from a <see cref="T:System.Configuration.CommaDelimitedStringCollection" /> object. This class cannot be inherited.</summary>
public sealed class CommaDelimitedStringCollectionConverter : ConfigurationConverterBase
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.CommaDelimitedStringCollectionConverter" /> class.</summary>
	public CommaDelimitedStringCollectionConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
