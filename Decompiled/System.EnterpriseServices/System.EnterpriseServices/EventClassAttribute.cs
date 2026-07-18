using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Marks the attributed class as an event class. This class cannot be inherited.</summary>
[ComVisible(false)]
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class EventClassAttribute : Attribute
{
	/// <summary>Gets or sets a value that indicates whether subscribers can be activated in the publisher's process.</summary>
	/// <returns>
	///   <see langword="true" /> if subscribers can be activated in the publisher's process; otherwise, <see langword="false" />.</returns>
	public bool AllowInprocSubscribers
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value that indicates whether events are to be delivered to subscribers in parallel.</summary>
	/// <returns>
	///   <see langword="true" /> if events are to be delivered to subscribers in parallel; otherwise, <see langword="false" />.</returns>
	public bool FireInParallel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a publisher filter for an event method.</summary>
	/// <returns>The publisher filter.</returns>
	public string PublisherFilter
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.EventClassAttribute" /> class.</summary>
	public EventClassAttribute()
	{
	}
}
