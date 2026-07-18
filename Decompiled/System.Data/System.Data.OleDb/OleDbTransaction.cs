using System.Data.Common;
using Unity;

namespace System.Data.OleDb;

/// <summary>Represents an SQL transaction to be made at a data source. This class cannot be inherited.</summary>
public sealed class OleDbTransaction : DbTransaction
{
	protected override DbConnection DbConnection
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Specifies the <see cref="T:System.Data.IsolationLevel" /> for this transaction.</summary>
	/// <returns>The <see cref="T:System.Data.IsolationLevel" /> for this transaction. The default is <see langword="ReadCommitted" />.</returns>
	public override IsolationLevel IsolationLevel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(IsolationLevel);
		}
	}

	internal OleDbTransaction()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initiates a nested database transaction.</summary>
	/// <returns>A nested database transaction.</returns>
	/// <exception cref="T:System.InvalidOperationException">Nested transactions are not supported.</exception>
	public OleDbTransaction Begin()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Initiates a nested database transaction and specifies the isolation level to use for the new transaction.</summary>
	/// <param name="isolevel">The isolation level to use for the transaction.</param>
	/// <returns>A nested database transaction.</returns>
	/// <exception cref="T:System.InvalidOperationException">Nested transactions are not supported.</exception>
	public OleDbTransaction Begin(IsolationLevel isolevel)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Commits the database transaction.</summary>
	/// <exception cref="T:System.Exception">An error occurred while trying to commit the transaction.</exception>
	/// <exception cref="T:System.InvalidOperationException">The transaction has already been committed or rolled back.  
	///  -or-  
	///  The connection is broken.</exception>
	public override void Commit()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Rolls back a transaction from a pending state.</summary>
	/// <exception cref="T:System.Exception">An error occurred while trying to commit the transaction.</exception>
	/// <exception cref="T:System.InvalidOperationException">The transaction has already been committed or rolled back.  
	///  -or-  
	///  The connection is broken.</exception>
	public override void Rollback()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
