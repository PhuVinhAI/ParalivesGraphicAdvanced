using Unity;

namespace System.Diagnostics;

/// <summary>Defines the smallest unit of a code access security permission that is set for a <see cref="T:System.Diagnostics.PerformanceCounter" />.</summary>
[Serializable]
public class PerformanceCounterPermissionEntry
{
	/// <summary>Gets the name of the performance counter category (performance object).</summary>
	/// <returns>The name of the performance counter category (performance object).</returns>
	public string CategoryName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of the server on which the category of the performance counter resides.</summary>
	/// <returns>The name of the server on which the category resides.</returns>
	public string MachineName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the permission access level of the entry.</summary>
	/// <returns>A bitwise combination of the <see cref="T:System.Diagnostics.PerformanceCounterPermissionAccess" /> values.</returns>
	public PerformanceCounterPermissionAccess PermissionAccess
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PerformanceCounterPermissionAccess);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.PerformanceCounterPermissionEntry" /> class.</summary>
	/// <param name="permissionAccess">A bitwise combination of the <see cref="T:System.Diagnostics.PerformanceCounterPermissionAccess" /> values. The <see cref="P:System.Diagnostics.PerformanceCounterPermissionEntry.PermissionAccess" /> property is set to this value.</param>
	/// <param name="machineName">The server on which the category of the performance counter resides.</param>
	/// <param name="categoryName">The name of the performance counter category (performance object) with which this performance counter is associated.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="categoryName" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="machineName" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="permissionAccess" /> is not a valid <see cref="T:System.Diagnostics.PerformanceCounterPermissionAccess" /> value.  
	/// -or-  
	/// <paramref name="machineName" /> is not a valid computer name.</exception>
	public PerformanceCounterPermissionEntry(PerformanceCounterPermissionAccess permissionAccess, string machineName, string categoryName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
