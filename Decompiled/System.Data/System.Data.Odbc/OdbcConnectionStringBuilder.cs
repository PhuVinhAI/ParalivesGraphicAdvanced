using System.ComponentModel;
using System.Data.Common;
using System.Reflection;
using Unity;

namespace System.Data.Odbc;

/// <summary>Provides a simple way to create and manage the contents of connection strings used by the <see cref="T:System.Data.Odbc.OdbcConnection" /> class.</summary>
[DefaultMember("Item")]
[TypeConverter("System.Data.Odbc.OdbcConnectionStringBuilder.OdbcConnectionStringBuilderConverter")]
[DefaultProperty("Driver")]
public sealed class OdbcConnectionStringBuilder : DbConnectionStringBuilder
{
	/// <summary>Gets or sets the name of the ODBC driver associated with the connection.</summary>
	/// <returns>The value of the <see cref="P:System.Data.Odbc.OdbcConnectionStringBuilder.Driver" /> property, or <see langword="String.Empty" /> if none has been supplied.</returns>
	public string Driver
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

	/// <summary>Gets or sets the name of the data source name (DSN) associated with the connection.</summary>
	/// <returns>The value of the <see cref="P:System.Data.Odbc.OdbcConnectionStringBuilder.Dsn" /> property, or <see langword="String.Empty" /> if none has been supplied.</returns>
	public string Dsn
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> class.</summary>
	public OdbcConnectionStringBuilder()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> class. The provided connection string provides the data for the instance's internal connection information.</summary>
	/// <param name="connectionString">The basis for the object's internal connection information. Parsed into key/value pairs.</param>
	/// <exception cref="T:System.ArgumentException">The connection string is incorrectly formatted (perhaps missing the required "=" within a key/value pair).</exception>
	public OdbcConnectionStringBuilder(string connectionString)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
