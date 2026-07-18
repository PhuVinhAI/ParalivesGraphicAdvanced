using System;
using System.IO;
using System.Runtime.InteropServices;
using Hebron.Runtime;

namespace StbImageSharp;

public class ImageResultFloat
{
	public int Width { get; set; }

	public int Height { get; set; }

	public ColorComponents SourceComp { get; set; }

	public ColorComponents Comp { get; set; }

	public float[] Data { get; set; }

	internal unsafe static ImageResultFloat FromResult(float* result, int width, int height, ColorComponents comp, ColorComponents req_comp)
	{
		if (result == null)
		{
			throw new InvalidOperationException(StbImage.stbi__g_failure_reason);
		}
		ImageResultFloat imageResultFloat = new ImageResultFloat
		{
			Width = width,
			Height = height,
			SourceComp = comp,
			Comp = ((req_comp == ColorComponents.Default) ? comp : req_comp)
		};
		imageResultFloat.Data = new float[width * height * (int)imageResultFloat.Comp];
		Marshal.Copy(new IntPtr(result), imageResultFloat.Data, 0, imageResultFloat.Data.Length);
		return imageResultFloat;
	}

	public unsafe static ImageResultFloat FromStream(Stream stream, ColorComponents requiredComponents = ColorComponents.Default)
	{
		float* ptr = null;
		try
		{
			int width = default(int);
			int height = default(int);
			int comp = default(int);
			ptr = StbImage.stbi__loadf_main(new StbImage.stbi__context(stream), &width, &height, &comp, (int)requiredComponents);
			return FromResult(ptr, width, height, (ColorComponents)comp, requiredComponents);
		}
		finally
		{
			if (ptr != null)
			{
				CRuntime.free(ptr);
			}
		}
	}

	public static ImageResultFloat FromMemory(byte[] data, ColorComponents requiredComponents = ColorComponents.Default)
	{
		using MemoryStream stream = new MemoryStream(data);
		return FromStream(stream, requiredComponents);
	}
}
