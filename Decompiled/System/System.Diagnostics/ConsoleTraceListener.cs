using System.Security.Permissions;
using Unity;

namespace System.Diagnostics;

/// <summary>Directs tracing or debugging output to either the standard output or the standard error stream.</summary>
[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
public class ConsoleTraceListener : TextWriterTraceListener
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.ConsoleTraceListener" /> class with trace output written to the standard output stream.</summary>
	public ConsoleTraceListener()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.ConsoleTraceListener" /> class with an option to write trace output to the standard output stream or the standard error stream.</summary>
	/// <param name="useErrorStream">
	///   <see langword="true" /> to write tracing and debugging output to the standard error stream; <see langword="false" /> to write tracing and debugging output to the standard output stream.</param>
	public ConsoleTraceListener(bool useErrorStream)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
