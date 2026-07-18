using System.ComponentModel;
using System.Data.Common;
using System.EnterpriseServices;
using Unity;

namespace System.Data.Odbc;

/// <summary>Represents an open connection to a data source.</summary>
[DefaultEvent("InfoMessage")]
public sealed class OdbcConnection : DbConnection, ICloneable
{
	/// <summary>Gets or sets the string used to open a data source.</summary>
	/// <returns>The ODBC driver connection string that includes settings, such as the data source name, needed to establish the initial connection. The default value is an empty string (""). The maximum length is 1024 characters.</returns>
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

	/// <summary>Gets or sets the time to wait while trying to establish a connection before terminating the attempt and generating an error.</summary>
	/// <returns>The time in seconds to wait for a connection to open. The default value is 15 seconds.</returns>
	/// <exception cref="T:System.ArgumentException">The value set is less than 0.</exception>
	public new int ConnectionTimeout
	{
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the name of the current database or the database to be used after a connection is opened.</summary>
	/// <returns>The name of the current database. The default value is an empty string ("") until the connection is opened.</returns>
	public override string Database
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the server name or file name of the data source.</summary>
	/// <returns>The server name or file name of the data source. The default value is an empty string ("") until the connection is opened.</returns>
	public override string DataSource
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of the ODBC driver specified for the current connection.</summary>
	/// <returns>The name of the ODBC driver. This typically is the DLL name (for example, Sqlsrv32.dll). The default value is an empty string ("") until the connection is opened.</returns>
	public string Driver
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
	/// <returns>A bitwise combination of the <see cref="T:System.Data.ConnectionState" /> values. The default is <see langword="Closed" />.</returns>
	public override ConnectionState State
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ConnectionState);
		}
	}

	/// <summary>Occurs when the ODBC driver sends a warning or an informational message.</summary>
	public event OdbcInfoMessageEventHandler InfoMessage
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcConnection" /> class.</summary>
	public OdbcConnection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcConnection" /> class with the specified connection string.</summary>
	/// <param name="connectionString">The connection used to open the data source.</param>
	public OdbcConnection(string connectionString)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Changes the current database associated with an open <see cref="T:System.Data.Odbc.OdbcConnection" />.</summary>
	/// <param name="value">The database name.</param>
	/// <exception cref="T:System.ArgumentException">The database name is not valid.</exception>
	/// <exception cref="T:System.InvalidOperationException">The connection is not open.</exception>
	/// <exception cref="T:System.Data.Odbc.OdbcException">Cannot change the database.</exception>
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

	/// <summary>Opens a connection to a data source with the property settings specified by the <see cref="P:System.Data.Odbc.OdbcConnection.ConnectionString" />.</summary>
	/// <exception cref="T:System.NotSupportedException">The functionality of this method is unsupported in the base class and must be implemented in a derived class instead.</exception>
	public override void Open()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Indicates that the ODBC Driver Manager environment handle can be released when the last underlying connection is released.</summary>
	public static void ReleaseObjectPool()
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
