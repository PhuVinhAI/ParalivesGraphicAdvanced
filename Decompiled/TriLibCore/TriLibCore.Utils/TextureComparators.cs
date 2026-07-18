using TriLibCore.Interfaces;

namespace TriLibCore.Utils;

public static class TextureComparators
{
	public static bool TextureEquals(ITexture a, ITexture b)
	{
		if (b != null && a.TextureId == b.TextureId)
		{
			if (a.Filename == null || !(a.Filename == b.Filename))
			{
				if (a.Name != null)
				{
					return a.Name == b.Name;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool Equals(ITexture a, object b)
	{
		if (b is ITexture b2)
		{
			return TextureEquals(a, b2);
		}
		return false;
	}

	public static int GetHashCode(ITexture a)
	{
		return a.TextureId.GetHashCode() * 31 + ((a.Filename != null) ? a.Filename.GetHashCode() : ((a.Name != null) ? a.Name.GetHashCode() : 0));
	}
}
