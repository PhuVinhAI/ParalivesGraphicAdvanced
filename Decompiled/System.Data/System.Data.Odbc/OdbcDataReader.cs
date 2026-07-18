using System.Collections;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Data.Odbc;

/// <summary>Provides a way of reading a forward-only stream of data rows from a data source. This class cannot be inherited.</summary>
public sealed class OdbcDataReader : DbDataReader
{
	/// <summary>Gets a value that indicates the depth of nesting for the current row.</summary>
	/// <returns>The depth of nesting for the current row.</returns>
	public override int Depth
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the number of columns in the current row.</summary>
	/// <returns>When not positioned in a valid record set, 0; otherwise the number of columns in the current record. The default is -1.</returns>
	/// <exception cref="T:System.NotSupportedException">There is no current connection to a data source.</exception>
	public override int FieldCount
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets a value that indicates whether the <see cref="T:System.Data.Odbc.OdbcDataReader" /> contains one or more rows.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Data.Odbc.OdbcDataReader" /> contains one or more rows; otherwise <see langword="false" />.</returns>
	public override bool HasRows
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Indicates whether the <see cref="T:System.Data.Odbc.OdbcDataReader" /> is closed.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Data.Odbc.OdbcDataReader" /> is closed; otherwise <see langword="false" />.</returns>
	public override bool IsClosed
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the value of the specified column in its native format given the column name.</summary>
	/// <param name="value">The column name.</param>
	/// <returns>The value of the specified column in its native format.</returns>
	/// <exception cref="T:System.IndexOutOfRangeException">No column with the specified name was found.</exception>
	public override object this[string value]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the number of rows changed, inserted, or deleted by execution of the SQL statement.</summary>
	/// <returns>The number of rows changed, inserted, or deleted. -1 for SELECT statements; 0 if no rows were affected, or the statement failed.</returns>
	public override int RecordsAffected
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	internal OdbcDataReader()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	[SpecialName]
	public object get_Item(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the value of the specified column as a Boolean.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>A Boolean that is the value of the column.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override bool GetBoolean(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Gets the value of the specified column as a byte.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a byte.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override byte GetByte(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(byte);
	}

	/// <summary>Reads a stream of bytes from the specified column offset into the buffer as an array, starting at the particular buffer offset.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <param name="dataIndex">The index within the field where the read operation is to start.</param>
	/// <param name="buffer">The buffer into which to read the stream of bytes.</param>
	/// <param name="bufferIndex">The index within the <paramref name="buffer" /> where the write operation is to start.</param>
	/// <param name="length">The number of bytes to read.</param>
	/// <returns>The actual number of bytes read.</returns>
	public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(long);
	}

	/// <summary>Gets the value of the specified column as a character.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a character.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override char GetChar(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(char);
	}

	/// <summary>Reads a stream of characters from the specified column offset into the buffer as an array, starting at the particular buffer offset.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <param name="dataIndex">The index within the row where the read operation is to start.</param>
	/// <param name="buffer">The buffer into which to copy data.</param>
	/// <param name="bufferIndex">The index within the <paramref name="buffer" /> where the write operation is to start.</param>
	/// <param name="length">The number of characters to read.</param>
	/// <returns>The actual number of characters read.</returns>
	public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(long);
	}

	/// <summary>Gets the name of the source data type.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The name of the source data type.</returns>
	public override string GetDataTypeName(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the value of the specified column as a <see cref="T:System.DateTime" /> object.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a <see cref="T:System.DateTime" /> object.</returns>
	public DateTime GetDate(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(DateTime);
	}

	/// <summary>Gets the value of the specified column as a <see cref="T:System.DateTime" /> object.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a <see cref="T:System.DateTime" /> object.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override DateTime GetDateTime(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(DateTime);
	}

	/// <summary>Gets the value of the specified column as a <see cref="T:System.Decimal" /> object.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a <see cref="T:System.Decimal" /> object.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override decimal GetDecimal(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(decimal);
	}

	/// <summary>Gets the value of the specified column as a double-precision floating-point number.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a double-precision floating-point number.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override double GetDouble(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(double);
	}

	/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the rows in the data reader.</summary>
	/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the rows in the data reader.</returns>
	public override IEnumerator GetEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the <see cref="T:System.Type" /> that is the data type of the object.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The <see cref="T:System.Type" /> that is the data type of the object.</returns>
	public override Type GetFieldType(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the value of the specified column as a single-precision floating-point number.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a single-precision floating-point number.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override float GetFloat(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(float);
	}

	/// <summary>Gets the value of the specified column as a globally unique identifier (GUID).</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a GUID.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override Guid GetGuid(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Guid);
	}

	/// <summary>Gets the value of the specified column as a 16-bit signed integer.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a 16-bit signed integer.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override short GetInt16(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(short);
	}

	/// <summary>Gets the value of the specified column as a 32-bit signed integer.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a 32-bit signed integer.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override int GetInt32(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Gets the value of the specified column as a 64-bit signed integer.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a 64-bit signed integer.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override long GetInt64(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(long);
	}

	/// <summary>Gets the name of the specified column.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>A string that is the name of the specified column.</returns>
	public override string GetName(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the column ordinal, given the name of the column.</summary>
	/// <param name="value">The name of the column.</param>
	/// <returns>The zero-based column ordinal.</returns>
	public override int GetOrdinal(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Gets the value of the specified column as a <see cref="T:System.String" />.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a <see cref="T:System.String" />.</returns>
	/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
	public override string GetString(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the value of the specified column as a <see cref="T:System.TimeSpan" /> object.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value of the specified column as a <see cref="T:System.TimeSpan" /> object.</returns>
	public TimeSpan GetTime(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(TimeSpan);
	}

	/// <summary>Gets the value of the column at the specified ordinal in its native format.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>The value to return.</returns>
	public override object GetValue(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Populates an array of objects with the column values of the current row.</summary>
	/// <param name="values">An array of type <see cref="T:System.Object" /> into which to copy the attribute columns.</param>
	/// <returns>The number of instances of <see cref="T:System.Object" /> in the array.</returns>
	public override int GetValues(object[] values)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Gets a value that indicates whether the column contains nonexistent or missing values.</summary>
	/// <param name="i">The zero-based column ordinal.</param>
	/// <returns>
	///   <see langword="true" /> if the specified column value is equivalent to <see cref="T:System.DBNull" />; otherwise <see langword="false" />.</returns>
	public override bool IsDBNull(int i)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Advances the <see cref="T:System.Data.Odbc.OdbcDataReader" /> to the next result when reading the results of batch SQL statements.</summary>
	/// <returns>
	///   <see langword="true" /> if there are more result sets; otherwise <see langword="false" />.</returns>
	public override bool NextResult()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Advances the <see cref="T:System.Data.Odbc.OdbcDataReader" /> to the next record.</summary>
	/// <returns>
	///   <see langword="true" /> if there are more rows; otherwise <see langword="false" />.</returns>
	public override bool Read()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}
}
