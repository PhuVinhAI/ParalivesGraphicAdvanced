using System;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class DoubleAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public double Value;

	public static implicit operator double(DoubleAndGuid doubleAndGuid)
	{
		return doubleAndGuid.Value;
	}

	public static implicit operator DoubleAndGuid(double value)
	{
		return new DoubleAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(DoubleAndGuid a, DoubleAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(DoubleAndGuid a, DoubleAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(DoubleAndGuid other)
	{
		return Value == other.Value;
	}
}
