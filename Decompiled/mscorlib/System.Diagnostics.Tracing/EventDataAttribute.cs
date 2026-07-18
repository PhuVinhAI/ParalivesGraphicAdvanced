namespace System.Diagnostics.Tracing;

/// <summary>Specifies a type to be passed to the <see cref="M:System.Diagnostics.Tracing.EventSource.Write``1(System.String,System.Diagnostics.Tracing.EventSourceOptions,``0)" /> method.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public class EventDataAttribute : Attribute
{
	private EventLevel level = (EventLevel)(-1);

	private EventOpcode opcode = (EventOpcode)(-1);

	/// <summary>Gets or sets the name to apply to an event if the event type or property is not explicitly named.</summary>
	/// <returns>The name to apply to the event or property.</returns>
	public string Name { get; set; }

	internal EventLevel Level
	{
		get
		{
			return level;
		}
		set
		{
			level = value;
		}
	}

	internal EventOpcode Opcode
	{
		get
		{
			return opcode;
		}
		set
		{
			opcode = value;
		}
	}

	internal EventKeywords Keywords { get; set; }

	internal EventTags Tags { get; set; }

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventDataAttribute" /> class.</summary>
	public EventDataAttribute()
	{
	}
}
