using System;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class UlongAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public ulong Value;

	public static implicit operator ulong(UlongAndGuid ulongAndGuid)
	{
		return ulongAndGuid.Value;
	}

	public static implicit operator UlongAndGuid(ulong value)
	{
		return new UlongAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(UlongAndGuid a, UlongAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(UlongAndGuid a, UlongAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(UlongAndGuid other)
	{
		return Value == other.Value;
	}
}
