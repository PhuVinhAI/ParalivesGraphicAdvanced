using System.Security.Permissions;
using Unity;

namespace System.Security.Cryptography;

/// <summary>Provides a CNG (Cryptography Next Generation) implementation of the MD5 (Message Digest 5) 128-bit hashing algorithm.</summary>
[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
public sealed class MD5Cng : MD5
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.MD5Cng" /> class. </summary>
	/// <exception cref="T:System.InvalidOperationException">This implementation is not part of the Windows Platform FIPS-validated cryptographic algorithms.</exception>
	public MD5Cng()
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
