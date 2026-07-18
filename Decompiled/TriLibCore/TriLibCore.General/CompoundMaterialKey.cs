using System;
using TriLibCore.Interfaces;

namespace TriLibCore.General;

public struct CompoundMaterialKey(IMaterial material, TextureType type) : IEquatable<CompoundMaterialKey>
{
	public IMaterial Material = material;

	public TextureType Type = type;

	public bool Equals(CompoundMaterialKey other)
	{
		if (object.Equals(Material, other.Material))
		{
			return Type == other.Type;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is CompoundMaterialKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((Material != null) ? Material.GetHashCode() : 0) * 397) ^ (int)Type;
	}
}
