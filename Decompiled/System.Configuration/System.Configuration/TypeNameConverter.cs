using Unity;

namespace System.Configuration;

/// <summary>Converts between type and string values. This class cannot be inherited.</summary>
public sealed class TypeNameConverter : ConfigurationConverterBase
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.TypeNameConverter" /> class.</summary>
	public TypeNameConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
