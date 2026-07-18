using System.Data.Common;
using Unity;

namespace System.Data.Odbc;

/// <summary>Represents a set of methods for creating instances of the ODBC provider's implementation of the data source classes.</summary>
public sealed class OdbcFactory : DbProviderFactory
{
	/// <summary>Gets an instance of the <see cref="T:System.Data.Odbc.OdbcFactory" />, which can be used to retrieve strongly-typed data objects.</summary>
	public static readonly OdbcFactory Instance;

	internal OdbcFactory()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
