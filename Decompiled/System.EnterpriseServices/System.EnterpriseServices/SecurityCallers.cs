using System.Collections;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Provides an ordered collection of identities in the current call chain.</summary>
public sealed class SecurityCallers : IEnumerable
{
	/// <summary>Gets the number of callers in the chain.</summary>
	/// <returns>The number of callers in the chain.</returns>
	public int Count
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the specified <see cref="T:System.EnterpriseServices.SecurityIdentity" /> item.</summary>
	/// <param name="idx">The item to access using an index number.</param>
	/// <returns>A <see cref="T:System.EnterpriseServices.SecurityIdentity" /> object.</returns>
	public SecurityIdentity this[int idx]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal SecurityCallers()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Retrieves the enumeration interface for the object.</summary>
	/// <returns>The enumerator interface for the <see langword="ISecurityCallersColl" /> collection.</returns>
	public IEnumerator GetEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
