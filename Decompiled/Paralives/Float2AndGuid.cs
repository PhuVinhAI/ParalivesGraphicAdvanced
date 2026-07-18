using System;
using Unity.Mathematics;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class Float2AndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public float2 Value;

	public static implicit operator float2(Float2AndGuid float2AndGuid)
	{
		return float2AndGuid.Value;
	}

	public static implicit operator Float2AndGuid(float2 value)
	{
		return new Float2AndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(Float2AndGuid a, Float2AndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value.Equals(b.Value);
	}

	public static bool operator !=(Float2AndGuid a, Float2AndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(Float2AndGuid other)
	{
		return Value.Equals(other.Value);
	}
}
