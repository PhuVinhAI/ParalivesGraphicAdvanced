using System;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class BoolAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public bool Value;

	public static implicit operator bool(BoolAndGuid boolAndGuid)
	{
		return boolAndGuid.Value;
	}

	public static implicit operator BoolAndGuid(bool value)
	{
		return new BoolAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(BoolAndGuid a, BoolAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(BoolAndGuid a, BoolAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(BoolAndGuid other)
	{
		return Value == other.Value;
	}
}
