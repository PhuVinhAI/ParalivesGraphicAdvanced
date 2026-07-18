using Unity;

namespace System.EnterpriseServices.CompensatingResourceManager;

/// <summary>Contains information describing an active Compensating Resource Manager (CRM) Clerk object.</summary>
public sealed class ClerkInfo
{
	/// <summary>Gets the activity ID of the current Compensating Resource Manager (CRM) Worker.</summary>
	/// <returns>Gets the activity ID of the current Compensating Resource Manager (CRM) Worker.</returns>
	public string ActivityId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets <see cref="F:System.Runtime.InteropServices.UnmanagedType.IUnknown" /> for the current Clerk.</summary>
	/// <returns>
	///   <see cref="F:System.Runtime.InteropServices.UnmanagedType.IUnknown" /> for the current Clerk.</returns>
	public Clerk Clerk
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the ProgId of the Compensating Resource Manager (CRM) Compensator for the current CRM Clerk.</summary>
	/// <returns>The ProgId of the CRM Compensator for the current CRM Clerk.</returns>
	public string Compensator
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the description of the Compensating Resource Manager (CRM) Compensator for the current CRM Clerk. The description string is the string that was provided by the <see langword="ICrmLogControl::RegisterCompensator" /> method.</summary>
	/// <returns>The description of the CRM Compensator for the current CRM Clerk.</returns>
	public string Description
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the instance class ID (CLSID) of the current Compensating Resource Manager (CRM) Clerk.</summary>
	/// <returns>The instance CLSID of the current CRM Clerk.</returns>
	public string InstanceId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the unit of work (UOW) of the transaction for the current Compensating Resource Manager (CRM) Clerk.</summary>
	/// <returns>The UOW of the transaction for the current CRM Clerk.</returns>
	public string TransactionUOW
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal ClerkInfo()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
