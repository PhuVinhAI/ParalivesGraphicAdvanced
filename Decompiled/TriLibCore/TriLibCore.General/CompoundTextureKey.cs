using System;
using TriLibCore.Interfaces;

namespace TriLibCore.General;

public struct CompoundTextureKey(ITexture texture, TextureType type) : IEquatable<CompoundTextureKey>
{
	public ITexture Texture = texture;

	public TextureType Type = type;

	public bool Equals(CompoundTextureKey other)
	{
		if (object.Equals(Texture, other.Texture))
		{
			return Type == other.Type;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is CompoundTextureKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((Texture != null) ? Texture.GetHashCode() : 0) * 397) ^ (int)Type;
	}
}
