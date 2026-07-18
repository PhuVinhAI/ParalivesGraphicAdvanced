using Unity;

namespace System.EnterpriseServices.CompensatingResourceManager;

/// <summary>Represents an unstructured log record delivered as a COM+ <see langword="CrmLogRecordRead" /> structure. This class cannot be inherited.</summary>
public sealed class LogRecord
{
	/// <summary>Gets a value that indicates when the log record was written.</summary>
	/// <returns>A bitwise combination of the <see cref="T:System.EnterpriseServices.CompensatingResourceManager.LogRecordFlags" /> values which provides information about when this record was written.</returns>
	public LogRecordFlags Flags
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(LogRecordFlags);
		}
	}

	/// <summary>Gets the log record user data.</summary>
	/// <returns>A single BLOB that contains the user data.</returns>
	public object Record
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>The sequence number of the log record.</summary>
	/// <returns>An integer value that specifies the sequence number of the log record.</returns>
	public int Sequence
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	internal LogRecord()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
