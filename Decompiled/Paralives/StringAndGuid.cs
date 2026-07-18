using System;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class StringAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public string Value;

	public static implicit operator string(StringAndGuid stringAndGuid)
	{
		return stringAndGuid.Value;
	}

	public static implicit operator StringAndGuid(string value)
	{
		return new StringAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(StringAndGuid a, StringAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(StringAndGuid a, StringAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(StringAndGuid other)
	{
		return Value == other.Value;
	}
}
