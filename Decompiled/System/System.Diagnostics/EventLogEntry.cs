using System.ComponentModel;
using System.Runtime.Serialization;
using Unity;

namespace System.Diagnostics;

/// <summary>Encapsulates a single record in the event log. This class cannot be inherited.</summary>
[Serializable]
[ToolboxItem(false)]
[DesignTimeVisible(false)]
public sealed class EventLogEntry : Component, ISerializable
{
	/// <summary>Gets the text associated with the <see cref="P:System.Diagnostics.EventLogEntry.CategoryNumber" /> property for this entry.</summary>
	/// <returns>The application-specific category text.</returns>
	/// <exception cref="T:System.Exception">The space could not be allocated for one of the insertion strings associated with the category.</exception>
	public string Category
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the category number of the event log entry.</summary>
	/// <returns>The application-specific category number for this entry.</returns>
	public short CategoryNumber
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(short);
		}
	}

	/// <summary>Gets the binary data associated with the entry.</summary>
	/// <returns>An array of bytes that holds the binary data associated with the entry.</returns>
	public byte[] Data
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the event type of this entry.</summary>
	/// <returns>The event type that is associated with the entry in the event log.</returns>
	public EventLogEntryType EntryType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(EventLogEntryType);
		}
	}

	/// <summary>Gets the application-specific event identifier for the current event entry.</summary>
	/// <returns>The application-specific identifier for the event message.</returns>
	public int EventID
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the index of this entry in the event log.</summary>
	/// <returns>The index of this entry in the event log.</returns>
	public int Index
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the resource identifier that designates the message text of the event entry.</summary>
	/// <returns>A resource identifier that corresponds to a string definition in the message resource file of the event source.</returns>
	public long InstanceId
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(long);
		}
	}

	/// <summary>Gets the name of the computer on which this entry was generated.</summary>
	/// <returns>The name of the computer that contains the event log.</returns>
	public string MachineName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the localized message associated with this event entry.</summary>
	/// <returns>The formatted, localized text for the message. This includes associated replacement strings.</returns>
	/// <exception cref="T:System.Exception">The space could not be allocated for one of the insertion strings associated with the message.</exception>
	public string Message
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the replacement strings associated with the event log entry.</summary>
	/// <returns>An array that holds the replacement strings stored in the event entry.</returns>
	public string[] ReplacementStrings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of the application that generated this event.</summary>
	/// <returns>The name registered with the event log as the source of this event.</returns>
	public string Source
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the local time at which this event was generated.</summary>
	/// <returns>The local time at which this event was generated.</returns>
	public DateTime TimeGenerated
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(DateTime);
		}
	}

	/// <summary>Gets the local time at which this event was written to the log.</summary>
	/// <returns>The local time at which this event was written to the log.</returns>
	public DateTime TimeWritten
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(DateTime);
		}
	}

	/// <summary>Gets the name of the user who is responsible for this event.</summary>
	/// <returns>The security identifier (SID) that uniquely identifies a user or group.</returns>
	/// <exception cref="T:System.SystemException">Account information could not be obtained for the user's SID.</exception>
	public string UserName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal EventLogEntry()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Performs a comparison between two event log entries.</summary>
	/// <param name="otherEntry">The <see cref="T:System.Diagnostics.EventLogEntry" /> to compare.</param>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Diagnostics.EventLogEntry" /> objects are identical; otherwise, <see langword="false" />.</returns>
	public bool Equals(EventLogEntry otherEntry)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
	/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
	/// <param name="context">The destination (see <see cref="T:System.Runtime.Serialization.StreamingContext" />) for this serialization.</param>
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
