using System.Transactions;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Obtains information about the COM+ object context. This class cannot be inherited.</summary>
public sealed class ContextUtil
{
	/// <summary>Gets a GUID representing the activity containing the component.</summary>
	/// <returns>The GUID for an activity if the current context is part of an activity; otherwise, <see langword="GUID_NULL" />.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static Guid ActivityId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Gets a GUID for the current application.</summary>
	/// <returns>The GUID for the current application.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows XP or later.</exception>
	public static Guid ApplicationId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Gets a GUID for the current application instance.</summary>
	/// <returns>The GUID for the current application instance.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows XP or later.</exception>
	public static Guid ApplicationInstanceId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Gets a GUID for the current context.</summary>
	/// <returns>The GUID for the current context.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static Guid ContextId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Gets or sets the <see langword="done" /> bit in the COM+ context.</summary>
	/// <returns>
	///   <see langword="true" /> if the object is to be deactivated when the method returns; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static bool DeactivateOnReturn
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

	/// <summary>Gets a value that indicates whether the current context is transactional.</summary>
	/// <returns>
	///   <see langword="true" /> if the current context is transactional; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	public static bool IsInTransaction
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value that indicates whether role-based security is active in the current context.</summary>
	/// <returns>
	///   <see langword="true" /> if the current context has security enabled; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	public static bool IsSecurityEnabled
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets the <see langword="consistent" /> bit in the COM+ context.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.TransactionVote" /> values, either <see langword="Commit" /> or <see langword="Abort" />.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static TransactionVote MyTransactionVote
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(TransactionVote);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a GUID for the current partition.</summary>
	/// <returns>The GUID for the current partition.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows XP or later.</exception>
	public static Guid PartitionId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Gets the current transaction context.</summary>
	/// <returns>A <see cref="T:System.Transactions.Transaction" /> that represents the current transaction context.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static Transaction SystemTransaction
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets an object describing the current COM+ DTC transaction.</summary>
	/// <returns>An object that represents the current transaction.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static object Transaction
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the GUID of the current COM+ DTC transaction.</summary>
	/// <returns>A GUID representing the current COM+ DTC transaction, if one exists.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static Guid TransactionId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	internal ContextUtil()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets both the <see langword="consistent" /> bit and the <see langword="done" /> bit to <see langword="false" /> in the COM+ context.</summary>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">No COM+ context is available.</exception>
	public static void DisableCommit()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the <see langword="consistent" /> bit to <see langword="true" /> and the <see langword="done" /> bit to <see langword="false" /> in the COM+ context.</summary>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">No COM+ context is available.</exception>
	public static void EnableCommit()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns a named property from the COM+ context.</summary>
	/// <param name="name">The name of the requested property.</param>
	/// <returns>The named property for the context.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static object GetNamedProperty(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Determines whether the caller is in the specified role.</summary>
	/// <param name="role">The name of the role to check.</param>
	/// <returns>
	///   <see langword="true" /> if the caller is in the specified role; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	public static bool IsCallerInRole(string role)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Determines whether the serviced component is activated in the default context. Serviced components that do not have COM+ catalog information are activated in the default context.</summary>
	/// <returns>
	///   <see langword="true" /> if the serviced component is activated in the default context; otherwise, <see langword="false" />.</returns>
	public static bool IsDefaultContext()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Sets the <see langword="consistent" /> bit to <see langword="false" /> and the <see langword="done" /> bit to <see langword="true" /> in the COM+ context.</summary>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	public static void SetAbort()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the <see langword="consistent" /> bit and the <see langword="done" /> bit to <see langword="true" /> in the COM+ context.</summary>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	public static void SetComplete()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the named property for the COM+ context.</summary>
	/// <param name="name">The name of the property to set.</param>
	/// <param name="value">Object that represents the property value to set.</param>
	/// <exception cref="T:System.Runtime.InteropServices.COMException">There is no COM+ context available.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The platform is not Windows 2000 or later.</exception>
	public static void SetNamedProperty(string name, object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
