using Unity;

namespace System.Configuration;

/// <summary>Converts between a string and the standard infinite <see cref="T:System.TimeSpan" /> value.</summary>
public sealed class InfiniteTimeSpanConverter : ConfigurationConverterBase
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.InfiniteTimeSpanConverter" /> class.</summary>
	public InfiniteTimeSpanConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
