using Unity;

namespace System.Diagnostics;

/// <summary>Provides a set of utility functions for interpreting performance counter data.</summary>
public static class CounterSampleCalculator
{
	/// <summary>Computes the calculated value of a single raw counter sample.</summary>
	/// <param name="newSample">A <see cref="T:System.Diagnostics.CounterSample" /> that indicates the most recent sample the system has taken.</param>
	/// <returns>A floating-point representation of the performance counter's calculated value.</returns>
	public static float ComputeCounterValue(CounterSample newSample)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(float);
	}

	/// <summary>Computes the calculated value of two raw counter samples.</summary>
	/// <param name="oldSample">A <see cref="T:System.Diagnostics.CounterSample" /> that indicates a previous sample the system has taken.</param>
	/// <param name="newSample">A <see cref="T:System.Diagnostics.CounterSample" /> that indicates the most recent sample the system has taken.</param>
	/// <returns>A floating-point representation of the performance counter's calculated value.</returns>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="oldSample" /> uses a counter type that is different from <paramref name="newSample" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">
	///   <paramref name="newSample" /> counter type has a Performance Data Helper (PDH) error. For more information, see "Checking PDH Interface Return Values" in the Win32 and COM Development section of this documentation.</exception>
	public static float ComputeCounterValue(CounterSample oldSample, CounterSample newSample)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(float);
	}
}
