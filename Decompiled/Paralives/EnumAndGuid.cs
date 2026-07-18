using System;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class EnumAndGuid<T> where T : Enum
{
	[AlwaysHidden]
	public ulong GUID;

	public T Value;

	public static implicit operator T(EnumAndGuid<T> enumAndGuid)
	{
		return enumAndGuid.Value;
	}

	public static implicit operator EnumAndGuid<T>(T value)
	{
		return new EnumAndGuid<T>
		{
			Value = value
		};
	}

	public static bool operator ==(EnumAndGuid<T> a, EnumAndGuid<T> b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		ref T value = ref a.Value;
		object obj = b.Value;
		return value.Equals(obj);
	}

	public static bool operator !=(EnumAndGuid<T> a, EnumAndGuid<T> b)
	{
		return !(a == b);
	}

	public bool Equals(EnumAndGuid<T> other)
	{
		ref T value = ref Value;
		object obj = other.Value;
		return value.Equals(obj);
	}
}
