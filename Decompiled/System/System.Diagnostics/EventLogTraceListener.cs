using System.Security.Permissions;
using Unity;

namespace System.Diagnostics;

/// <summary>Provides a simple listener that directs tracing or debugging output to an <see cref="T:System.Diagnostics.EventLog" />.</summary>
[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
public sealed class EventLogTraceListener : TraceListener
{
	/// <summary>Gets or sets the event log to write to.</summary>
	/// <returns>The event log to write to.</returns>
	public EventLog EventLog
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogTraceListener" /> class without a trace listener.</summary>
	public EventLogTraceListener()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogTraceListener" /> class using the specified event log.</summary>
	/// <param name="eventLog">The event log to write to.</param>
	public EventLogTraceListener(EventLog eventLog)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogTraceListener" /> class using the specified source.</summary>
	/// <param name="source">The name of an existing event log source.</param>
	public EventLogTraceListener(string source)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes a message to the event log for this instance.</summary>
	/// <param name="message">The message to write.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="message" /> exceeds 32,766 characters.</exception>
	public override void Write(string message)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes a message to the event log for this instance.</summary>
	/// <param name="message">The message to write.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="message" /> exceeds 32,766 characters.</exception>
	public override void WriteLine(string message)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
