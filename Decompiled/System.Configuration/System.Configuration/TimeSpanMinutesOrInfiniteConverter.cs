using Unity;

namespace System.Configuration;

/// <summary>Converts a <see cref="T:System.TimeSpan" /> expressed in minutes or as a standard infinite time span.</summary>
public sealed class TimeSpanMinutesOrInfiniteConverter : TimeSpanMinutesConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.TimeSpanMinutesOrInfiniteConverter" /> class.</summary>
	public TimeSpanMinutesOrInfiniteConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
