using System.ComponentModel;
using System.Data.Common;
using Unity;

namespace System.Data.OleDb;

/// <summary>Represents an SQL statement or stored procedure to execute against a data source.</summary>
[DefaultEvent("RecordsAffected")]
[Designer("Microsoft.VSDesigner.Data.VS.OleDbCommandDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem(true)]
public sealed class OleDbCommand : DbCommand, ICloneable
{
	/// <summary>Gets or sets the SQL statement or stored procedure to execute at the data source.</summary>
	/// <returns>The SQL statement or stored procedure to execute. The default value is an empty string.</returns>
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
	/// <returns>The time (in seconds) to wait for the command to execute. The default is 30 seconds.</returns>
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

	/// <summary>Gets or sets a value that indicates how the <see cref="P:System.Data.OleDb.OleDbCommand.CommandText" /> property is interpreted.</summary>
	/// <returns>One of the <see cref="P:System.Data.OleDb.OleDbCommand.CommandType" /> values. The default is Text.</returns>
	/// <exception cref="T:System.ArgumentException">The value was not a valid <see cref="P:System.Data.OleDb.OleDbCommand.CommandType" />.</exception>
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

	/// <summary>Gets or sets the <see cref="T:System.Data.OleDb.OleDbConnection" /> used by this instance of the <see cref="T:System.Data.OleDb.OleDbCommand" />.</summary>
	/// <returns>The connection to a data source. The default value is <see langword="null" />.</returns>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Data.OleDb.OleDbCommand.Connection" /> property was changed while a transaction was in progress.</exception>
	public new OleDbConnection Connection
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

	/// <summary>Gets or sets a value that indicates whether the command object should be visible in a customized Windows Forms Designer control.</summary>
	/// <returns>A value that indicates whether the command object should be visible in a control. The default is <see langword="true" />.</returns>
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

	/// <summary>Gets or sets the <see cref="T:System.Data.OleDb.OleDbTransaction" /> within which the <see cref="T:System.Data.OleDb.OleDbCommand" /> executes.</summary>
	/// <returns>The <see cref="T:System.Data.OleDb.OleDbTransaction" />. The default value is <see langword="null" />.</returns>
	public new OleDbTransaction Transaction
	{
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets how command results are applied to the <see cref="T:System.Data.DataRow" /> when used by the <see langword="Update" /> method of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" />.</summary>
	/// <returns>One of the <see cref="T:System.Data.UpdateRowSource" /> values.</returns>
	/// <exception cref="T:System.ArgumentException">The value entered was not one of the <see cref="T:System.Data.UpdateRowSource" /> values.</exception>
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbCommand" /> class.</summary>
	public OleDbCommand()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbCommand" /> class with the text of the query.</summary>
	/// <param name="cmdText">The text of the query.</param>
	public OleDbCommand(string cmdText)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbCommand" /> class with the text of the query and an <see cref="T:System.Data.OleDb.OleDbConnection" />.</summary>
	/// <param name="cmdText">The text of the query.</param>
	/// <param name="connection">An <see cref="T:System.Data.OleDb.OleDbConnection" /> that represents the connection to a data source.</param>
	public OleDbCommand(string cmdText, OleDbConnection connection)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbCommand" /> class with the text of the query, an <see cref="T:System.Data.OleDb.OleDbConnection" />, and the <see cref="P:System.Data.OleDb.OleDbCommand.Transaction" />.</summary>
	/// <param name="cmdText">The text of the query.</param>
	/// <param name="connection">An <see cref="T:System.Data.OleDb.OleDbConnection" /> that represents the connection to a data source.</param>
	/// <param name="transaction">The transaction in which the <see cref="T:System.Data.OleDb.OleDbCommand" /> executes.</param>
	public OleDbCommand(string cmdText, OleDbConnection connection, OleDbTransaction transaction)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Tries to cancel the execution of an <see cref="T:System.Data.OleDb.OleDbCommand" />.</summary>
	public override void Cancel()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a new <see cref="T:System.Data.OleDb.OleDbCommand" /> object that is a copy of the current instance.</summary>
	/// <returns>A new <see cref="T:System.Data.OleDb.OleDbCommand" /> object that is a copy of this instance.</returns>
	public OleDbCommand Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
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

	/// <summary>Executes an SQL statement against the <see cref="P:System.Data.OleDb.OleDbCommand.Connection" /> and returns the number of rows affected.</summary>
	/// <returns>The number of rows affected.</returns>
	/// <exception cref="T:System.InvalidOperationException">The connection does not exist.  
	///  -or-  
	///  The connection is not open.  
	///  -or-  
	///  Cannot execute a command within a transaction context that differs from the context in which the connection was originally enlisted.</exception>
	public override int ExecuteNonQuery()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Executes the query, and returns the first column of the first row in the result set returned by the query. Additional columns or rows are ignored.</summary>
	/// <returns>The first column of the first row in the result set, or a null reference if the result set is empty.</returns>
	/// <exception cref="T:System.InvalidOperationException">Cannot execute a command within a transaction context that differs from the context in which the connection was originally enlisted.</exception>
	public override object ExecuteScalar()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a prepared (or compiled) version of the command on the data source.</summary>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Data.OleDb.OleDbCommand.Connection" /> is not set.  
	///  -or-  
	///  The <see cref="P:System.Data.OleDb.OleDbCommand.Connection" /> is not open.</exception>
	public override void Prepare()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Resets the <see cref="P:System.Data.OleDb.OleDbCommand.CommandTimeout" /> property to the default value.</summary>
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
