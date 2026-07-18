using System;
using UnityEngine;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class ColorAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public Color Value;

	public static implicit operator Color(ColorAndGuid colorAndGuid)
	{
		return colorAndGuid.Value;
	}

	public static implicit operator ColorAndGuid(Color value)
	{
		return new ColorAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(ColorAndGuid a, ColorAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value.Equals(b.Value);
	}

	public static bool operator !=(ColorAndGuid a, ColorAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(ColorAndGuid other)
	{
		return Value.Equals(other.Value);
	}
}
