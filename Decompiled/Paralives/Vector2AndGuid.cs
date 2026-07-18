using System;
using UnityEngine;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class Vector2AndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public Vector2 Value;

	public static implicit operator Vector2(Vector2AndGuid vector2AndGuid)
	{
		return vector2AndGuid.Value;
	}

	public static implicit operator Vector2AndGuid(Vector2 value)
	{
		return new Vector2AndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(Vector2AndGuid a, Vector2AndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value.Equals(b.Value);
	}

	public static bool operator !=(Vector2AndGuid a, Vector2AndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(Vector2AndGuid other)
	{
		return Value.Equals(other.Value);
	}
}
