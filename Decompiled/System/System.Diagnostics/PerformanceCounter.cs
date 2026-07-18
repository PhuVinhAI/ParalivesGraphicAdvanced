using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics;

/// <summary>Represents a Windows NT performance counter component.</summary>
[InstallerType("System.Diagnostics.PerformanceCounterInstaller,System.Configuration.Install, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[HostProtection(SecurityAction.LinkDemand, Synchronization = true, SharedState = true)]
public sealed class PerformanceCounter : Component, ISupportInitialize
{
	/// <summary>Specifies the size, in bytes, of the global memory shared by performance counters. The default size is 524,288 bytes.</summary>
	[Obsolete("This field has been deprecated and is not used.  Use machine.config or an application configuration file to set the size of the PerformanceCounter file mapping.")]
	public static int DefaultFileMappingSize;

	/// <summary>Gets or sets the name of the performance counter category for this performance counter.</summary>
	/// <returns>The name of the performance counter category (performance object) with which this performance counter is associated.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Diagnostics.PerformanceCounter.CategoryName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	public string CategoryName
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

	/// <summary>Gets the description for this performance counter.</summary>
	/// <returns>A description of the item or quantity that this performance counter measures.</returns>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Diagnostics.PerformanceCounter" /> instance is not associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public string CounterHelp
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the name of the performance counter that is associated with this <see cref="T:System.Diagnostics.PerformanceCounter" /> instance.</summary>
	/// <returns>The name of the counter, which generally describes the quantity being counted. This name is displayed in the list of counters of the Performance Counter Manager MMC snap in's Add Counters dialog box.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Diagnostics.PerformanceCounter.CounterName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	public string CounterName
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

	/// <summary>Gets the counter type of the associated performance counter.</summary>
	/// <returns>A <see cref="T:System.Diagnostics.PerformanceCounterType" /> that describes both how the counter interacts with a monitoring application and the nature of the values it contains (for example, calculated or uncalculated).</returns>
	/// <exception cref="T:System.InvalidOperationException">The instance is not correctly associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public PerformanceCounterType CounterType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PerformanceCounterType);
		}
	}

	/// <summary>Gets or sets the lifetime of a process.</summary>
	/// <returns>One of the <see cref="T:System.Diagnostics.PerformanceCounterInstanceLifetime" /> values. The default is <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Global" />.</returns>
	/// <exception cref="T:System.ArgumentOutOfRangeException">The value set is not a member of the <see cref="T:System.Diagnostics.PerformanceCounterInstanceLifetime" /> enumeration.</exception>
	/// <exception cref="T:System.InvalidOperationException">
	///   <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> is set after the <see cref="T:System.Diagnostics.PerformanceCounter" /> has been initialized.</exception>
	public PerformanceCounterInstanceLifetime InstanceLifetime
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PerformanceCounterInstanceLifetime);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets an instance name for this performance counter.</summary>
	/// <returns>The name of the performance counter category instance, or an empty string (""), if the counter is a single-instance counter.</returns>
	public string InstanceName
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

	/// <summary>Gets or sets the computer name for this performance counter</summary>
	/// <returns>The server on which the performance counter and its associated category reside.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Diagnostics.PerformanceCounter.MachineName" /> format is invalid.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	public string MachineName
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

	/// <summary>Gets or sets the raw, or uncalculated, value of this counter.</summary>
	/// <returns>The raw value of the counter.</returns>
	/// <exception cref="T:System.InvalidOperationException">You are trying to set the counter's raw value, but the counter is read-only.  
	///  -or-  
	///  The instance is not correctly associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public long RawValue
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(long);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value indicating whether this <see cref="T:System.Diagnostics.PerformanceCounter" /> instance is in read-only mode.</summary>
	/// <returns>
	///   <see langword="true" />, if the <see cref="T:System.Diagnostics.PerformanceCounter" /> instance is in read-only mode (even if the counter itself is a custom .NET Framework counter); <see langword="false" /> if it is in read/write mode. The default is the value set by the constructor.</returns>
	public bool ReadOnly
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

	/// <summary>Initializes a new, read-only instance of the <see cref="T:System.Diagnostics.PerformanceCounter" /> class, without associating the instance with any system or custom performance counter.</summary>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	public PerformanceCounter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new, read-only instance of the <see cref="T:System.Diagnostics.PerformanceCounter" /> class and associates it with the specified system or custom performance counter on the local computer. This constructor requires that the category have a single instance.</summary>
	/// <param name="categoryName">The name of the performance counter category (performance object) with which this performance counter is associated.</param>
	/// <param name="counterName">The name of the performance counter.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="categoryName" /> is an empty string ("").  
	/// -or-  
	/// <paramref name="counterName" /> is an empty string ("").  
	/// -or-  
	/// The category specified does not exist.  
	/// -or-  
	/// The category specified is marked as multi-instance and requires the performance counter to be created with an instance name.  
	/// -or-  
	/// <paramref name="categoryName" /> and <paramref name="counterName" /> have been localized into different languages.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="categoryName" /> or <paramref name="counterName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public PerformanceCounter(string categoryName, string counterName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new, read-only or read/write instance of the <see cref="T:System.Diagnostics.PerformanceCounter" /> class and associates it with the specified system or custom performance counter on the local computer. This constructor requires that the category contain a single instance.</summary>
	/// <param name="categoryName">The name of the performance counter category (performance object) with which this performance counter is associated.</param>
	/// <param name="counterName">The name of the performance counter.</param>
	/// <param name="readOnly">
	///   <see langword="true" /> to access the counter in read-only mode (although the counter itself could be read/write); <see langword="false" /> to access the counter in read/write mode.</param>
	/// <exception cref="T:System.InvalidOperationException">The <paramref name="categoryName" /> is an empty string ("").  
	///  -or-  
	///  The <paramref name="counterName" /> is an empty string ("").  
	///  -or-  
	///  The category specified does not exist. (if <paramref name="readOnly" /> is <see langword="true" />).  
	///  -or-  
	///  The category specified is not a .NET Framework custom category (if <paramref name="readOnly" /> is <see langword="false" />).  
	///  -or-  
	///  The category specified is marked as multi-instance and requires the performance counter to be created with an instance name.  
	///  -or-  
	///  <paramref name="categoryName" /> and <paramref name="counterName" /> have been localized into different languages.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="categoryName" /> or <paramref name="counterName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public PerformanceCounter(string categoryName, string counterName, bool readOnly)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new, read-only instance of the <see cref="T:System.Diagnostics.PerformanceCounter" /> class and associates it with the specified system or custom performance counter and category instance on the local computer.</summary>
	/// <param name="categoryName">The name of the performance counter category (performance object) with which this performance counter is associated.</param>
	/// <param name="counterName">The name of the performance counter.</param>
	/// <param name="instanceName">The name of the performance counter category instance, or an empty string (""), if the category contains a single instance.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="categoryName" /> is an empty string ("").  
	/// -or-  
	/// <paramref name="counterName" /> is an empty string ("").  
	/// -or-  
	/// The category specified is not valid.  
	/// -or-  
	/// The category specified is marked as multi-instance and requires the performance counter to be created with an instance name.  
	/// -or-  
	/// <paramref name="instanceName" /> is longer than 127 characters.  
	/// -or-  
	/// <paramref name="categoryName" /> and <paramref name="counterName" /> have been localized into different languages.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="categoryName" /> or <paramref name="counterName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public PerformanceCounter(string categoryName, string counterName, string instanceName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new, read-only or read/write instance of the <see cref="T:System.Diagnostics.PerformanceCounter" /> class and associates it with the specified system or custom performance counter and category instance on the local computer.</summary>
	/// <param name="categoryName">The name of the performance counter category (performance object) with which this performance counter is associated.</param>
	/// <param name="counterName">The name of the performance counter.</param>
	/// <param name="instanceName">The name of the performance counter category instance, or an empty string (""), if the category contains a single instance.</param>
	/// <param name="readOnly">
	///   <see langword="true" /> to access a counter in read-only mode; <see langword="false" /> to access a counter in read/write mode.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="categoryName" /> is an empty string ("").  
	/// -or-  
	/// <paramref name="counterName" /> is an empty string ("").  
	/// -or-  
	/// The read/write permission setting requested is invalid for this counter.  
	/// -or-  
	/// The category specified does not exist (if <paramref name="readOnly" /> is <see langword="true" />).  
	/// -or-  
	/// The category specified is not a .NET Framework custom category (if <paramref name="readOnly" /> is <see langword="false" />).  
	/// -or-  
	/// The category specified is marked as multi-instance and requires the performance counter to be created with an instance name.  
	/// -or-  
	/// <paramref name="instanceName" /> is longer than 127 characters.  
	/// -or-  
	/// <paramref name="categoryName" /> and <paramref name="counterName" /> have been localized into different languages.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="categoryName" /> or <paramref name="counterName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public PerformanceCounter(string categoryName, string counterName, string instanceName, bool readOnly)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new, read-only instance of the <see cref="T:System.Diagnostics.PerformanceCounter" /> class and associates it with the specified system or custom performance counter and category instance, on the specified computer.</summary>
	/// <param name="categoryName">The name of the performance counter category (performance object) with which this performance counter is associated.</param>
	/// <param name="counterName">The name of the performance counter.</param>
	/// <param name="instanceName">The name of the performance counter category instance, or an empty string (""), if the category contains a single instance.</param>
	/// <param name="machineName">The computer on which the performance counter and its associated category exist.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="categoryName" /> is an empty string ("").  
	/// -or-  
	/// <paramref name="counterName" /> is an empty string ("").  
	/// -or-  
	/// The read/write permission setting requested is invalid for this counter.  
	/// -or-  
	/// The counter does not exist on the specified computer.  
	/// -or-  
	/// The category specified is marked as multi-instance and requires the performance counter to be created with an instance name.  
	/// -or-  
	/// <paramref name="instanceName" /> is longer than 127 characters.  
	/// -or-  
	/// <paramref name="categoryName" /> and <paramref name="counterName" /> have been localized into different languages.</exception>
	/// <exception cref="T:System.ArgumentException">The <paramref name="machineName" /> parameter is not valid.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="categoryName" /> or <paramref name="counterName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public PerformanceCounter(string categoryName, string counterName, string instanceName, string machineName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Begins the initialization of a <see cref="T:System.Diagnostics.PerformanceCounter" /> instance used on a form or by another component. The initialization occurs at runtime.</summary>
	public void BeginInit()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Closes the performance counter and frees all the resources allocated by this performance counter instance.</summary>
	public void Close()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Frees the performance counter library shared state allocated by the counters.</summary>
	public static void CloseSharedResources()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Decrements the associated performance counter by one through an efficient atomic operation.</summary>
	/// <returns>The decremented counter value.</returns>
	/// <exception cref="T:System.InvalidOperationException">The counter is read-only, so the application cannot decrement it.  
	///  -or-  
	///  The instance is not correctly associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	public long Decrement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(long);
	}

	/// <summary>Ends the initialization of a <see cref="T:System.Diagnostics.PerformanceCounter" /> instance that is used on a form or by another component. The initialization occurs at runtime.</summary>
	public void EndInit()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Increments the associated performance counter by one through an efficient atomic operation.</summary>
	/// <returns>The incremented counter value.</returns>
	/// <exception cref="T:System.InvalidOperationException">The counter is read-only, so the application cannot increment it.  
	///  -or-  
	///  The instance is not correctly associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	public long Increment()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(long);
	}

	/// <summary>Increments or decrements the value of the associated performance counter by a specified amount through an efficient atomic operation.</summary>
	/// <param name="value">The value to increment by. (A negative value decrements the counter.)</param>
	/// <returns>The new counter value.</returns>
	/// <exception cref="T:System.InvalidOperationException">The counter is read-only, so the application cannot increment it.  
	///  -or-  
	///  The instance is not correctly associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	public long IncrementBy(long value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(long);
	}

	/// <summary>Obtains a counter sample, and returns the raw, or uncalculated, value for it.</summary>
	/// <returns>A <see cref="T:System.Diagnostics.CounterSample" /> that represents the next raw value that the system obtains for this counter.</returns>
	/// <exception cref="T:System.InvalidOperationException">The instance is not correctly associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public CounterSample NextSample()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(CounterSample);
	}

	/// <summary>Obtains a counter sample and returns the calculated value for it.</summary>
	/// <returns>The next calculated value that the system obtains for this counter.</returns>
	/// <exception cref="T:System.InvalidOperationException">The instance is not correctly associated with a performance counter.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	/// <exception cref="T:System.UnauthorizedAccessException">Code that is executing without administrative privileges attempted to read a performance counter.</exception>
	public float NextValue()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(float);
	}

	/// <summary>Deletes the category instance specified by the <see cref="T:System.Diagnostics.PerformanceCounter" /> object <see cref="P:System.Diagnostics.PerformanceCounter.InstanceName" /> property.</summary>
	/// <exception cref="T:System.InvalidOperationException">This counter is read-only, so any instance that is associated with the category cannot be removed.  
	///  -or-  
	///  The instance is not correctly associated with a performance counter.  
	///  -or-  
	///  The <see cref="P:System.Diagnostics.PerformanceCounter.InstanceLifetime" /> property is set to <see cref="F:System.Diagnostics.PerformanceCounterInstanceLifetime.Process" /> when using global shared memory.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is Windows 98 or Windows Millennium Edition (Me), which does not support performance counters.</exception>
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	public void RemoveInstance()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
