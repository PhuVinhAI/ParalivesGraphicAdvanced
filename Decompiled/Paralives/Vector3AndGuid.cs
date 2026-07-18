using System;
using UnityEngine;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class Vector3AndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public Vector3 Value;

	public static implicit operator Vector3(Vector3AndGuid vector3AndGuid)
	{
		return vector3AndGuid.Value;
	}

	public static implicit operator Vector3AndGuid(Vector3 value)
	{
		return new Vector3AndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(Vector3AndGuid a, Vector3AndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value.Equals(b.Value);
	}

	public static bool operator !=(Vector3AndGuid a, Vector3AndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(Vector3AndGuid other)
	{
		return Value.Equals(other.Value);
	}
}
