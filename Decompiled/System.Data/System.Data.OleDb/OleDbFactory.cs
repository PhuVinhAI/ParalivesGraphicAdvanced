using System.Data.Common;
using Unity;

namespace System.Data.OleDb;

/// <summary>Represents a set of methods for creating instances of the OLEDB provider's implementation of the data source classes.</summary>
public sealed class OleDbFactory : DbProviderFactory
{
	/// <summary>Gets an instance of the <see cref="T:System.Data.OleDb.OleDbFactory" />. This can be used to retrieve strongly-typed data objects.</summary>
	public static readonly OleDbFactory Instance;

	internal OleDbFactory()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
