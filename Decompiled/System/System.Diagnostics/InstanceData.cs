using Unity;

namespace System.Diagnostics;

/// <summary>Holds instance data associated with a performance counter sample.</summary>
public class InstanceData
{
	/// <summary>Gets the instance name associated with this instance data.</summary>
	/// <returns>The name of an instance associated with the performance counter.</returns>
	public string InstanceName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the raw data value associated with the performance counter sample.</summary>
	/// <returns>The raw value read by the performance counter sample associated with the <see cref="P:System.Diagnostics.InstanceData.Sample" /> property.</returns>
	public long RawValue
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(long);
		}
	}

	/// <summary>Gets the performance counter sample that generated this data.</summary>
	/// <returns>A <see cref="T:System.Diagnostics.CounterSample" /> taken from the instance specified by the <see cref="P:System.Diagnostics.InstanceData.InstanceName" /> property.</returns>
	public CounterSample Sample
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(CounterSample);
		}
	}

	/// <summary>Initializes a new instance of the InstanceData class, using the specified sample and performance counter instance.</summary>
	/// <param name="instanceName">The name of an instance associated with the performance counter.</param>
	/// <param name="sample">A <see cref="T:System.Diagnostics.CounterSample" /> taken from the instance specified by the <paramref name="instanceName" /> parameter.</param>
	public InstanceData(string instanceName, CounterSample sample)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
