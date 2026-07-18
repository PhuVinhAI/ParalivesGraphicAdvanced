using System;

namespace TriLibCore.Utils;

public readonly struct TypeKey(Type @in, Type @out) : IEquatable<TypeKey>
{
	private readonly Type _in = @in;

	private readonly Type _out = @out;

	public bool Equals(TypeKey other)
	{
		if (_in == other._in)
		{
			return _out == other._out;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is TypeKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((_in != null) ? _in.GetHashCode() : 0) * 397) ^ ((_out != null) ? _out.GetHashCode() : 0);
	}
}
