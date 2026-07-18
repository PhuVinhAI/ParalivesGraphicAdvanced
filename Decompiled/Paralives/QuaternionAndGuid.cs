using System;
using UnityEngine;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class QuaternionAndGuid
{
	[AlwaysHidden]
	public ulong GUID;

	public Quaternion Value;

	public static implicit operator Quaternion(QuaternionAndGuid quaternionAndGuid)
	{
		return quaternionAndGuid.Value;
	}

	public static implicit operator QuaternionAndGuid(Quaternion value)
	{
		return new QuaternionAndGuid
		{
			Value = value
		};
	}

	public static bool operator ==(QuaternionAndGuid a, QuaternionAndGuid b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Value.Equals(b.Value);
	}

	public static bool operator !=(QuaternionAndGuid a, QuaternionAndGuid b)
	{
		return !(a == b);
	}

	public bool Equals(QuaternionAndGuid other)
	{
		return Value.Equals(other.Value);
	}
}
