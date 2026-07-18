using System.Security.Permissions;
using Unity;

namespace System.Media;

/// <summary>Represents a system sound type.</summary>
[HostProtection(SecurityAction.LinkDemand, UI = true)]
public class SystemSound
{
	internal SystemSound()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Plays the system sound type.</summary>
	public void Play()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
