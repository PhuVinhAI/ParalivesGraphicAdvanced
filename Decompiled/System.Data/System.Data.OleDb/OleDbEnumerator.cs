using Unity;

namespace System.Data.OleDb;

/// <summary>Provides a mechanism for enumerating all available OLE DB providers within the local network.</summary>
public sealed class OleDbEnumerator
{
	/// <summary>Creates an instance of the <see cref="T:System.Data.OleDb.OleDbEnumerator" /> class.</summary>
	public OleDbEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Retrieves a <see cref="T:System.Data.DataTable" /> that contains information about all visible OLE DB providers.</summary>
	/// <returns>A <see cref="T:System.Data.DataTable" /> that contains information about the visible OLE DB providers.</returns>
	/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
	/// <exception cref="T:System.Data.OleDb.OleDbException">Exception has occurred in the underlying provider.</exception>
	public DataTable GetElements()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Uses a specific OLE DB enumerator to return an <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the currently installed OLE DB providers, without requiring an instance of the <see cref="T:System.Data.OleDb.OleDbEnumerator" /> class.</summary>
	/// <param name="type">A <see cref="T:System.Type" />.</param>
	/// <returns>An <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the requested OLE DB providers, using the specified OLE DB enumerator.</returns>
	/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
	/// <exception cref="T:System.Data.OleDb.OleDbException">An exception has occurred in the underlying provider.</exception>
	public static OleDbDataReader GetEnumerator(Type type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns an <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the currently installed OLE DB providers, without requiring an instance of the <see cref="T:System.Data.OleDb.OleDbEnumerator" /> class.</summary>
	/// <returns>A <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the visible OLE DB providers.</returns>
	/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
	/// <exception cref="T:System.Data.OleDb.OleDbException">Exception has occurred in the underlying provider.</exception>
	public static OleDbDataReader GetRootEnumerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
