using System;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class IntAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public int Value;

	public static implicit operator int(IntAndGuid intAndGuid)
	{
		return intAndGuid.Value;
	}

	public static implicit operator IntAndGuid(int value)
	{
		return new IntAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(IntAndGuid a, IntAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(IntAndGuid a, IntAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(IntAndGuid other)
	{
		return Value == other.Value;
	}
}
