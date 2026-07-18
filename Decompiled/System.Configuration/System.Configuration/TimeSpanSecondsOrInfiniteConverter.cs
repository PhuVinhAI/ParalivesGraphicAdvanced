using Unity;

namespace System.Configuration;

/// <summary>Converts a <see cref="T:System.TimeSpan" /> expressed in seconds or as a standard infinite time span.</summary>
public sealed class TimeSpanSecondsOrInfiniteConverter : TimeSpanSecondsConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.TimeSpanSecondsOrInfiniteConverter" /> class.</summary>
	public TimeSpanSecondsOrInfiniteConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
