using System;
using UnityEngine;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class Vector4AndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public Vector4 Value;

	public static implicit operator Vector4(Vector4AndGuid vector4AndGuid)
	{
		return vector4AndGuid.Value;
	}

	public static implicit operator Vector4AndGuid(Vector4 value)
	{
		return new Vector4AndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(Vector4AndGuid a, Vector4AndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value.Equals(b.Value);
	}

	public static bool operator !=(Vector4AndGuid a, Vector4AndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(Vector4AndGuid other)
	{
		return Value.Equals(other.Value);
	}
}
