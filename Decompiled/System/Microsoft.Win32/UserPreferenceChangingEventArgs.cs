using System;
using System.Security.Permissions;
using Unity;

namespace Microsoft.Win32;

/// <summary>Provides data for the <see cref="E:Microsoft.Win32.SystemEvents.UserPreferenceChanging" /> event.</summary>
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class UserPreferenceChangingEventArgs : EventArgs
{
	/// <summary>Gets the category of user preferences that is changing.</summary>
	/// <returns>One of the <see cref="T:Microsoft.Win32.UserPreferenceCategory" /> values that indicates the category of user preferences that is changing.</returns>
	public UserPreferenceCategory Category
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(UserPreferenceCategory);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Win32.UserPreferenceChangingEventArgs" /> class using the specified user preference category identifier.</summary>
	/// <param name="category">One of the <see cref="T:Microsoft.Win32.UserPreferenceCategory" /> values that indicate the user preference category that is changing.</param>
	public UserPreferenceChangingEventArgs(UserPreferenceCategory category)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
