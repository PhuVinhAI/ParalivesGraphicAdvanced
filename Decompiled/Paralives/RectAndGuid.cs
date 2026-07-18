using System;
using UnityEngine;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class RectAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public Rect Value;

	public static implicit operator Rect(RectAndGuid rectAndGuid)
	{
		return rectAndGuid.Value;
	}

	public static implicit operator RectAndGuid(Rect value)
	{
		return new RectAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(RectAndGuid a, RectAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value.Equals(b.Value);
	}

	public static bool operator !=(RectAndGuid a, RectAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(RectAndGuid other)
	{
		return Value.Equals(other.Value);
	}
}
