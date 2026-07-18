using System.ComponentModel;
using System.Data.Common;
using Unity;

namespace System.Data.Odbc;

/// <summary>Represents an SQL statement or stored procedure to execute against a data source. This class cannot be inherited.</summary>
[DefaultEvent("RecordsAffected")]
[Designer("Microsoft.VSDesigner.Data.VS.OdbcCommandDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem(true)]
public sealed class OdbcCommand : DbCommand, ICloneable
{
	/// <summary>Gets or sets the SQL statement or stored procedure to execute against the data source.</summary>
	/// <returns>The SQL statement or stored procedure to execute. The default value is an empty string ("").</returns>
	public override string CommandText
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

	/// <summary>Gets or sets the wait time before terminating an attempt to execute a command and generating an error.</summary>
	/// <returns>The time in seconds to wait for the command to execute. The default is 30 seconds.</returns>
	public override int CommandTimeout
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

	/// <summary>Gets or sets a value that indicates how the <see cref="P:System.Data.Odbc.OdbcCommand.CommandText" /> property is interpreted.</summary>
	/// <returns>One of the <see cref="T:System.Data.CommandType" /> values. The default is <see langword="Text" />.</returns>
	/// <exception cref="T:System.ArgumentException">The value was not a valid <see cref="T:System.Data.CommandType" />.</exception>
	public override CommandType CommandType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(CommandType);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the <see cref="T:System.Data.Odbc.OdbcConnection" /> used by this instance of the <see cref="T:System.Data.Odbc.OdbcCommand" />.</summary>
	/// <returns>The connection to a data source. The default is a null value.</returns>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Data.Odbc.OdbcCommand.Connection" /> property was changed while a transaction was in progress.</exception>
	public new OdbcConnection Connection
	{
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	protected override DbConnection DbConnection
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

	protected override DbParameterCollection DbParameterCollection
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	protected override DbTransaction DbTransaction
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

	/// <summary>Gets or sets a value that indicates whether the command object should be visible in a customized interface control.</summary>
	/// <returns>
	///   <see langword="true" /> if the command object should be visible in a control; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	public override bool DesignTimeVisible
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

	/// <summary>Gets or sets the <see cref="T:System.Data.Odbc.OdbcTransaction" /> within which the <see cref="T:System.Data.Odbc.OdbcCommand" /> executes.</summary>
	/// <returns>An <see cref="T:System.Data.Odbc.OdbcTransaction" />. The default is a null value.</returns>
	public new OdbcTransaction Transaction
	{
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value that specifies how the Update method should apply command results to the DataRow.</summary>
	/// <returns>One of the <see cref="T:System.Data.UpdateRowSource" /> values.</returns>
	public override UpdateRowSource UpdatedRowSource
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(UpdateRowSource);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcCommand" /> class.</summary>
	public OdbcCommand()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcCommand" /> class with the text of the query.</summary>
	/// <param name="cmdText">The text of the query.</param>
	public OdbcCommand(string cmdText)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcCommand" /> class with the text of the query and an <see cref="T:System.Data.Odbc.OdbcConnection" /> object.</summary>
	/// <param name="cmdText">The text of the query.</param>
	/// <param name="connection">An <see cref="T:System.Data.Odbc.OdbcConnection" /> object that represents the connection to a data source.</param>
	public OdbcCommand(string cmdText, OdbcConnection connection)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcCommand" /> class with the text of the query, an <see cref="T:System.Data.Odbc.OdbcConnection" /> object, and the <see cref="P:System.Data.Odbc.OdbcCommand.Transaction" />.</summary>
	/// <param name="cmdText">The text of the query.</param>
	/// <param name="connection">An <see cref="T:System.Data.Odbc.OdbcConnection" /> object that represents the connection to a data source.</param>
	/// <param name="transaction">The transaction in which the <see cref="T:System.Data.Odbc.OdbcCommand" /> executes.</param>
	public OdbcCommand(string cmdText, OdbcConnection connection, OdbcTransaction transaction)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Tries to cancel the execution of an <see cref="T:System.Data.Odbc.OdbcCommand" />.</summary>
	public override void Cancel()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override DbParameter CreateDbParameter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Executes an SQL statement against the <see cref="P:System.Data.Odbc.OdbcCommand.Connection" /> and returns the number of rows affected.</summary>
	/// <returns>For UPDATE, INSERT, and DELETE statements, the return value is the number of rows affected by the command. For all other types of statements, the return value is -1.</returns>
	/// <exception cref="T:System.InvalidOperationException">The connection does not exist.  
	///  -or-  
	///  The connection is not open.</exception>
	public override int ExecuteNonQuery()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Executes the query, and returns the first column of the first row in the result set returned by the query. Additional columns or rows are ignored.</summary>
	/// <returns>The first column of the first row in the result set, or a null reference if the result set is empty.</returns>
	public override object ExecuteScalar()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a prepared or compiled version of the command at the data source.</summary>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Data.Odbc.OdbcCommand.Connection" /> is not set.  
	///  -or-  
	///  The <see cref="P:System.Data.Odbc.OdbcCommand.Connection" /> is not <see cref="M:System.Data.Odbc.OdbcConnection.Open" />.</exception>
	public override void Prepare()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Resets the <see cref="P:System.Data.Odbc.OdbcCommand.CommandTimeout" /> property to the default value.</summary>
	public void ResetCommandTimeout()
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
