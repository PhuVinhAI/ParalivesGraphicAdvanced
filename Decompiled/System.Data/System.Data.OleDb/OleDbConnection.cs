using System.ComponentModel;
using System.Data.Common;
using System.EnterpriseServices;
using Unity;

namespace System.Data.OleDb;

/// <summary>Represents an open connection to a data source.</summary>
[DefaultEvent("InfoMessage")]
public sealed class OleDbConnection : DbConnection, ICloneable
{
	/// <summary>Gets or sets the string used to open a database.</summary>
	/// <returns>The OLE DB provider connection string that includes the data source name, and other parameters needed to establish the initial connection. The default value is an empty string.</returns>
	/// <exception cref="T:System.ArgumentException">An invalid connection string argument has been supplied or a required connection string argument has not been supplied.</exception>
	public override string ConnectionString
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the name of the current database or the database to be used after a connection is opened.</summary>
	/// <returns>The name of the current database or the name of the database to be used after a connection is opened. The default value is an empty string.</returns>
	public override string Database
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the server name or file name of the data source.</summary>
	/// <returns>The server name or file name of the data source. The default value is an empty string.</returns>
	public override string DataSource
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of the OLE DB provider specified in the "Provider= " clause of the connection string.</summary>
	/// <returns>The name of the provider as specified in the "Provider= " clause of the connection string. The default value is an empty string.</returns>
	public string Provider
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a string that contains the version of the server to which the client is connected.</summary>
	/// <returns>The version of the connected server.</returns>
	/// <exception cref="T:System.InvalidOperationException">The connection is closed.</exception>
	public override string ServerVersion
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the current state of the connection.</summary>
	/// <returns>A bitwise combination of the <see cref="T:System.Data.ConnectionState" /> values. The default is Closed.</returns>
	public override ConnectionState State
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ConnectionState);
		}
	}

	/// <summary>Occurs when the provider sends a warning or an informational message.</summary>
	public event OleDbInfoMessageEventHandler InfoMessage
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbConnection" /> class.</summary>
	public OleDbConnection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbConnection" /> class with the specified connection string.</summary>
	/// <param name="connectionString">The connection used to open the database.</param>
	public OleDbConnection(string connectionString)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Changes the current database for an open <see cref="T:System.Data.OleDb.OleDbConnection" />.</summary>
	/// <param name="value">The database name.</param>
	/// <exception cref="T:System.ArgumentException">The database name is not valid.</exception>
	/// <exception cref="T:System.InvalidOperationException">The connection is not open.</exception>
	/// <exception cref="T:System.Data.OleDb.OleDbException">Cannot change the database.</exception>
	public override void ChangeDatabase(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Closes the connection to the data source.</summary>
	public override void Close()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override DbCommand CreateDbCommand()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Enlists in the specified transaction as a distributed transaction.</summary>
	/// <param name="transaction">A reference to an existing <see cref="T:System.EnterpriseServices.ITransaction" /> in which to enlist.</param>
	public void EnlistDistributedTransaction(ITransaction transaction)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns schema information from a data source as indicated by a GUID, and after it applies the specified restrictions.</summary>
	/// <param name="schema">One of the <see cref="T:System.Data.OleDb.OleDbSchemaGuid" /> values that specifies the schema table to return.</param>
	/// <param name="restrictions">An <see cref="T:System.Object" /> array of restriction values. These are applied in the order of the restriction columns. That is, the first restriction value applies to the first restriction column, the second restriction value applies to the second restriction column, and so on.</param>
	/// <returns>A <see cref="T:System.Data.DataTable" /> that contains the requested schema information.</returns>
	/// <exception cref="T:System.Data.OleDb.OleDbException">The specified set of restrictions is invalid.</exception>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Data.OleDb.OleDbConnection" /> is closed.</exception>
	/// <exception cref="T:System.ArgumentException">The specified schema rowset is not supported by the OLE DB provider.  
	///  -or-  
	///  The <paramref name="schema" /> parameter contains a value of <see cref="F:System.Data.OleDb.OleDbSchemaGuid.DbInfoLiterals" /> and the <paramref name="restrictions" /> parameter contains one or more restrictions.</exception>
	public DataTable GetOleDbSchemaTable(Guid schema, object[] restrictions)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Opens a database connection with the property settings specified by the <see cref="P:System.Data.OleDb.OleDbConnection.ConnectionString" />.</summary>
	/// <exception cref="T:System.InvalidOperationException">The connection is already open.</exception>
	/// <exception cref="T:System.Data.OleDb.OleDbException">A connection-level error occurred while opening the connection.</exception>
	public override void Open()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Indicates that the <see cref="T:System.Data.OleDb.OleDbConnection" /> object pool can be released when the last underlying connection is released.</summary>
	public static void ReleaseObjectPool()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Updates the <see cref="P:System.Data.OleDb.OleDbConnection.State" /> property of the <see cref="T:System.Data.OleDb.OleDbConnection" /> object.</summary>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public void ResetState()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>For a description of this member, see <see cref="M:System.ICloneable.Clone" />.</summary>
	/// <returns>A new <see cref="T:System.Object" /> that is a copy of this instance.</returns>
	object ICloneable.Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
