using System;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class FloatAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public float Value;

	public static implicit operator float(FloatAndGuid floatAndGuid)
	{
		return floatAndGuid.Value;
	}

	public static implicit operator FloatAndGuid(float value)
	{
		return new FloatAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(FloatAndGuid a, FloatAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(FloatAndGuid a, FloatAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(FloatAndGuid other)
	{
		return Value == other.Value;
	}
}
