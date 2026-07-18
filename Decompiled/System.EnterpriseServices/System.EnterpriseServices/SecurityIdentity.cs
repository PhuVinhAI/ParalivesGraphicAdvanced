using Unity;

namespace System.EnterpriseServices;

/// <summary>Contains information that regards an identity in a COM+ call chain.</summary>
public sealed class SecurityIdentity
{
	/// <summary>Gets the name of the user described by this identity.</summary>
	/// <returns>The name of the user described by this identity.</returns>
	public string AccountName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the authentication level of the user described by this identity.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.AuthenticationOption" /> values.</returns>
	public AuthenticationOption AuthenticationLevel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(AuthenticationOption);
		}
	}

	/// <summary>Gets the authentication service described by this identity.</summary>
	/// <returns>The authentication service described by this identity.</returns>
	public int AuthenticationService
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the impersonation level of the user described by this identity.</summary>
	/// <returns>A <see cref="T:System.EnterpriseServices.ImpersonationLevelOption" /> value.</returns>
	public ImpersonationLevelOption ImpersonationLevel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ImpersonationLevelOption);
		}
	}

	internal SecurityIdentity()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
