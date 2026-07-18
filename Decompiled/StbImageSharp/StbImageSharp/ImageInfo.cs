using System.IO;

namespace StbImageSharp;

public struct ImageInfo
{
	public int Width;

	public int Height;

	public ColorComponents ColorComponents;

	public int BitsPerChannel;

	public unsafe static ImageInfo? FromStream(Stream stream)
	{
		StbImage.stbi__context s = new StbImage.stbi__context(stream);
		bool flag = StbImage.stbi__is_16_main(s) == 1;
		StbImage.stbi__rewind(s);
		int width = default(int);
		int height = default(int);
		int colorComponents = default(int);
		int num = StbImage.stbi__info_main(s, &width, &height, &colorComponents);
		StbImage.stbi__rewind(s);
		if (num == 0)
		{
			return null;
		}
		return new ImageInfo
		{
			Width = width,
			Height = height,
			ColorComponents = (ColorComponents)colorComponents,
			BitsPerChannel = (flag ? 16 : 8)
		};
	}
}
