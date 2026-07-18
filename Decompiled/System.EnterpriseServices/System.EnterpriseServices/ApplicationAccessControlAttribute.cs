using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Specifies access controls to an assembly containing <see cref="T:System.EnterpriseServices.ServicedComponent" /> classes.</summary>
[AttributeUsage(AttributeTargets.Assembly, Inherited = true)]
[ComVisible(false)]
public sealed class ApplicationAccessControlAttribute : Attribute
{
	/// <summary>Gets or sets the access checking level to process level or to component level.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.AccessChecksLevelOption" /> values.</returns>
	public AccessChecksLevelOption AccessChecksLevel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(AccessChecksLevelOption);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the remote procedure call (RPC) authentication level.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.AuthenticationOption" /> values.</returns>
	public AuthenticationOption Authentication
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(AuthenticationOption);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the impersonation level that is allowed for calling targets of this application.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.ImpersonationLevelOption" /> values.</returns>
	public ImpersonationLevelOption ImpersonationLevel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ImpersonationLevelOption);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value indicating whether to enable COM+ security configuration.</summary>
	/// <returns>
	///   <see langword="true" /> if COM+ security configuration is enabled; otherwise, <see langword="false" />.</returns>
	public bool Value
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

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ApplicationAccessControlAttribute" /> class, enabling the COM+ security configuration.</summary>
	public ApplicationAccessControlAttribute()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ApplicationAccessControlAttribute" /> class and sets the <see cref="P:System.EnterpriseServices.ApplicationAccessControlAttribute.Value" /> property indicating whether to enable COM security configuration.</summary>
	/// <param name="val">
	///   <see langword="true" /> to allow configuration of security; otherwise, <see langword="false" />.</param>
	public ApplicationAccessControlAttribute(bool val)
	{
	}
}
