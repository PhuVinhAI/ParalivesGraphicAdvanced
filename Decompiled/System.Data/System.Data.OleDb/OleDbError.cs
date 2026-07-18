using Unity;

namespace System.Data.OleDb;

/// <summary>Collects information relevant to a warning or error returned by the data source.</summary>
[Serializable]
public sealed class OleDbError
{
	/// <summary>Gets a short description of the error.</summary>
	/// <returns>A short description of the error.</returns>
	public string Message
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the database-specific error information.</summary>
	/// <returns>The database-specific error information.</returns>
	public int NativeError
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the name of the provider that generated the error.</summary>
	/// <returns>The name of the provider that generated the error.</returns>
	public string Source
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the five-character error code following the ANSI SQL standard for the database.</summary>
	/// <returns>The five-character error code, which identifies the source of the error, if the error can be issued from more than one place.</returns>
	public string SQLState
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal OleDbError()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
