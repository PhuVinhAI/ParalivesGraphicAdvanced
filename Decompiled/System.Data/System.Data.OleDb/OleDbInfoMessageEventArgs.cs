using Unity;

namespace System.Data.OleDb;

/// <summary>Provides data for the <see cref="E:System.Data.OleDb.OleDbConnection.InfoMessage" /> event. This class cannot be inherited.</summary>
public sealed class OleDbInfoMessageEventArgs : EventArgs
{
	/// <summary>Gets the HRESULT following the ANSI SQL standard for the database.</summary>
	/// <returns>The HRESULT, which identifies the source of the error, if the error can be issued from more than one place.</returns>
	public int ErrorCode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the collection of warnings sent from the data source.</summary>
	/// <returns>The collection of warnings sent from the data source.</returns>
	public OleDbErrorCollection Errors
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the full text of the error sent from the data source.</summary>
	/// <returns>The full text of the error.</returns>
	public string Message
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of the object that generated the error.</summary>
	/// <returns>The name of the object that generated the error.</returns>
	public string Source
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal OleDbInfoMessageEventArgs()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
