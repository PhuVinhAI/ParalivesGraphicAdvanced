using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Specifies the type of transaction that is available to the attributed object. Permissible values are members of the <see cref="T:System.EnterpriseServices.TransactionOption" /> enumeration.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
[ComVisible(false)]
public sealed class TransactionAttribute : Attribute
{
	/// <summary>Gets or sets the transaction isolation level.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.TransactionIsolationLevel" /> values.</returns>
	public TransactionIsolationLevel Isolation
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(TransactionIsolationLevel);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the time-out for this transaction.</summary>
	/// <returns>The transaction time-out in seconds.</returns>
	public int Timeout
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the <see cref="T:System.EnterpriseServices.TransactionOption" /> value for the transaction, optionally disabling the transaction service.</summary>
	/// <returns>The specified transaction type, a <see cref="T:System.EnterpriseServices.TransactionOption" /> value.</returns>
	public TransactionOption Value
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(TransactionOption);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.TransactionAttribute" /> class, setting the component's requested transaction type to <see cref="F:System.EnterpriseServices.TransactionOption.Required" />.</summary>
	public TransactionAttribute()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.TransactionAttribute" /> class, specifying the transaction type.</summary>
	/// <param name="val">The specified transaction type, a <see cref="T:System.EnterpriseServices.TransactionOption" /> value.</param>
	public TransactionAttribute(TransactionOption val)
	{
	}
}
