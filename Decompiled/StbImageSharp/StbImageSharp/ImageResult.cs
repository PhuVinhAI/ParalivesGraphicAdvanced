using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Hebron.Runtime;

namespace StbImageSharp;

public class ImageResult
{
	public int Width { get; set; }

	public int Height { get; set; }

	public ColorComponents SourceComp { get; set; }

	public ColorComponents Comp { get; set; }

	public byte[] Data { get; set; }

	internal unsafe static ImageResult FromResult(byte* result, int width, int height, ColorComponents comp, ColorComponents req_comp)
	{
		if (result == null)
		{
			throw new InvalidOperationException(StbImage.stbi__g_failure_reason);
		}
		ImageResult imageResult = new ImageResult
		{
			Width = width,
			Height = height,
			SourceComp = comp,
			Comp = ((req_comp == ColorComponents.Default) ? comp : req_comp)
		};
		imageResult.Data = new byte[width * height * (int)imageResult.Comp];
		Marshal.Copy(new IntPtr(result), imageResult.Data, 0, imageResult.Data.Length);
		return imageResult;
	}

	public unsafe static ImageResult FromStream(Stream stream, ColorComponents requiredComponents = ColorComponents.Default)
	{
		byte* ptr = null;
		try
		{
			int width = default(int);
			int height = default(int);
			int comp = default(int);
			ptr = StbImage.stbi__load_and_postprocess_8bit(new StbImage.stbi__context(stream), &width, &height, &comp, (int)requiredComponents);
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

	public static ImageResult FromMemory(byte[] data, ColorComponents requiredComponents = ColorComponents.Default)
	{
		using MemoryStream stream = new MemoryStream(data);
		return FromStream(stream, requiredComponents);
	}

	public static IEnumerable<AnimatedFrameResult> AnimatedGifFramesFromStream(Stream stream, ColorComponents requiredComponents = ColorComponents.Default)
	{
		return new AnimatedGifEnumerable(stream, requiredComponents);
	}
}
