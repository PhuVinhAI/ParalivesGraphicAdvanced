using System.Security.Permissions;
using Unity;

namespace System.Security.Cryptography;

/// <summary>Provides a Cryptography Next Generation (CNG) implementation of the Secure Hash Algorithm (SHA) for 384-bit hash values.</summary>
[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
public sealed class SHA384Cng : SHA384
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SHA384Cng" /> class. </summary>
	public SHA384Cng()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void HashCore(byte[] array, int ibStart, int cbSize)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override byte[] HashFinal()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Initializes, or re-initializes, the instance of the hash algorithm. </summary>
	public override void Initialize()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
