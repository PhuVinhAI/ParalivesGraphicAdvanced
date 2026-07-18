using Unity;

namespace System.Data.Common;

/// <summary>Represents a set of static methods for creating one or more instances of <see cref="T:System.Data.Common.DbProviderFactory" /> classes.</summary>
public static class DbProviderFactories
{
	/// <summary>Returns an instance of a <see cref="T:System.Data.Common.DbProviderFactory" />.</summary>
	/// <param name="connection">The connection used.</param>
	/// <returns>An instance of a <see cref="T:System.Data.Common.DbProviderFactory" /> for a specified connection.</returns>
	public static DbProviderFactory GetFactory(DbConnection connection)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns an instance of a <see cref="T:System.Data.Common.DbProviderFactory" />.</summary>
	/// <param name="providerRow">
	///   <see cref="T:System.Data.DataRow" /> containing the provider's configuration information.</param>
	/// <returns>An instance of a <see cref="T:System.Data.Common.DbProviderFactory" /> for a specified <see cref="T:System.Data.DataRow" />.</returns>
	public static DbProviderFactory GetFactory(DataRow providerRow)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns an instance of a <see cref="T:System.Data.Common.DbProviderFactory" />.</summary>
	/// <param name="providerInvariantName">Invariant name of a provider.</param>
	/// <returns>An instance of a <see cref="T:System.Data.Common.DbProviderFactory" /> for a specified provider name.</returns>
	public static DbProviderFactory GetFactory(string providerInvariantName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a <see cref="T:System.Data.DataTable" /> that contains information about all installed providers that implement <see cref="T:System.Data.Common.DbProviderFactory" />.</summary>
	/// <returns>A <see cref="T:System.Data.DataTable" /> containing <see cref="T:System.Data.DataRow" /> objects that contain the following data:  
	///   Column ordinal  
	///
	///   Column name  
	///
	///   Description  
	///
	///   0  
	///
	///   **Name**  
	///
	///   Human-readable name for the data provider.  
	///
	///   1  
	///
	///   **Description**  
	///
	///   Human-readable description of the data provider.  
	///
	///   2  
	///
	///   **InvariantName**  
	///
	///   Name that can be used programmatically to refer to the data provider.  
	///
	///   3  
	///
	///   **AssemblyQualifiedName**  
	///
	///   Fully qualified name of the factory class, which contains enough information to instantiate the object.</returns>
	public static DataTable GetFactoryClasses()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
