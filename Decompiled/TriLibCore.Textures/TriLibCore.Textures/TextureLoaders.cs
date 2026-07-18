using System;
using System.IO;
using Hebron.Runtime;
using StbImageSharp;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Utils;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace TriLibCore.Textures;

public static class TextureLoaders
{
	public static void LoadTexture(TextureLoadingContext textureLoadingContext)
	{
		if (GetTextureDataStream(textureLoadingContext) && !textureLoadingContext.Context.Options.UseUnityNativeTextureLoader)
		{
			StbLoadFromContext(textureLoadingContext);
		}
		if (!textureLoadingContext.TextureLoaded && textureLoadingContext.Context.Options.ShowLoadingWarnings)
		{
			Debug.LogWarning("Could not load texture :" + (textureLoadingContext.Texture.Filename ?? "No-name"));
		}
		else if (textureLoadingContext.Context.Options.ScanForAlphaPixels)
		{
			ScanForAlphaPixels(textureLoadingContext);
		}
	}

	private static bool GetTextureDataStream(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.Context.Options.TextureMapper != null)
		{
			textureLoadingContext.Context.Options.TextureMapper.Map(textureLoadingContext);
		}
		if (textureLoadingContext.Stream == null)
		{
			if (textureLoadingContext.Texture.Filename != null)
			{
				if (textureLoadingContext.Texture.ResolvedFilename == null)
				{
					textureLoadingContext.Texture.ResolvedFilename = FileUtils.FindFile(textureLoadingContext.Context.BasePath, textureLoadingContext.Texture.Filename);
				}
				if (textureLoadingContext.Texture.ResolvedFilename != null && File.Exists(textureLoadingContext.Texture.ResolvedFilename))
				{
					textureLoadingContext.Stream = new FileStream(textureLoadingContext.Texture.ResolvedFilename, FileMode.Open, FileAccess.Read);
				}
			}
			if (textureLoadingContext.Stream == null && textureLoadingContext.Texture.Data != null)
			{
				textureLoadingContext.Stream = new MemoryStream(textureLoadingContext.Texture.Data);
			}
		}
		return textureLoadingContext.Stream != null;
	}

	private static void ScanForAlphaPixels(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.Components < 4)
		{
			return;
		}
		bool flag = false;
		if (textureLoadingContext.Data16.IsCreated)
		{
			for (int i = 3; i < textureLoadingContext.Data16.Length; i += 4)
			{
				if (textureLoadingContext.Data16[i] < ushort.MaxValue)
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			for (int j = 3; j < textureLoadingContext.Data.Length; j += 4)
			{
				if (textureLoadingContext.Data[j] < byte.MaxValue)
				{
					flag = true;
					break;
				}
			}
		}
		textureLoadingContext.HasAlpha |= flag;
	}

	private static void UnityLoadFromContext(TextureLoadingContext textureLoadingContext)
	{
		TextureUtils.LoadTexture2D(textureLoadingContext);
		if (textureLoadingContext.UnityTexture == null && textureLoadingContext.Context.Options.ShowLoadingWarnings)
		{
			Debug.LogWarning("Could not load texture [" + (textureLoadingContext.Texture.Name ?? textureLoadingContext.Texture.Filename ?? "No-name") + "]");
		}
		textureLoadingContext.Stream.TryToDispose();
	}

	private unsafe static void StbLoadFromContext(TextureLoadingContext textureLoadingContext)
	{
		try
		{
			if (textureLoadingContext.Data.IsCreated || textureLoadingContext.Data16.IsCreated)
			{
				StbImage.stbi__context s = new StbImage.stbi__context(textureLoadingContext.Stream);
				StbImage.stbi_set_flip_vertically_on_load(1);
				int num = default(int);
				int num2 = default(int);
				int num3 = default(int);
				void* ptr = StbImage.stbi__load_and_postprocess(s, &num, &num2, &num3, 4);
				void* destination = (textureLoadingContext.Data16.IsCreated ? textureLoadingContext.Data16.GetUnsafePtr() : textureLoadingContext.Data.GetUnsafePtr());
				int num4 = (textureLoadingContext.Data16.IsCreated ? (num * num2 * 4 * 2) : (num * num2 * 4));
				UnsafeUtility.MemCpy(destination, ptr, num4);
				CRuntime.free(ptr);
				textureLoadingContext.TextureLoaded = true;
			}
		}
		catch (Exception arg)
		{
			if (textureLoadingContext.Context.Options.ShowLoadingWarnings && !textureLoadingContext.TextureLoaded)
			{
				Debug.LogWarning(string.Format("Could not load texture [{0}]\nStbImage:[${1}]{2}", textureLoadingContext.Texture.Name ?? textureLoadingContext.Texture.Filename ?? "No-name", StbImage.stbi__g_failure_reason, arg));
			}
		}
		textureLoadingContext.Stream.TryToDispose();
	}

	public static void WriteToFile(Stream stream, string destinationFile, int bufferSize = 4096, FileMode mode = FileMode.OpenOrCreate, FileAccess access = FileAccess.ReadWrite, FileShare share = FileShare.ReadWrite)
	{
		using FileStream fileStream = new FileStream(destinationFile, mode, access, share);
		while (stream.Position < stream.Length)
		{
			fileStream.WriteByte((byte)stream.ReadByte());
		}
	}

	public static void CreateTexture(TextureLoadingContext textureLoadingContext)
	{
		if (!GetTextureDataStream(textureLoadingContext))
		{
			return;
		}
		if (textureLoadingContext.Context.Options.UseUnityNativeTextureLoader)
		{
			UnityLoadFromContext(textureLoadingContext);
			return;
		}
		ImageInfo? imageInfo = ImageInfo.FromStream(textureLoadingContext.Stream);
		if (imageInfo.HasValue)
		{
			textureLoadingContext.Width = imageInfo.Value.Width;
			textureLoadingContext.Height = imageInfo.Value.Height;
			textureLoadingContext.Components = (int)imageInfo.Value.ColorComponents;
			textureLoadingContext.CreationBytesPerPixel = ((imageInfo.Value.BitsPerChannel == 16) ? 8 : 4);
			if (textureLoadingContext.Context.Options.MaxTexturesResolution == 0 || (textureLoadingContext.Width <= textureLoadingContext.Context.Options.MaxTexturesResolution && textureLoadingContext.Height <= textureLoadingContext.Context.Options.MaxTexturesResolution))
			{
				TextureUtils.CreateTexture2D(textureLoadingContext);
			}
		}
		textureLoadingContext.Stream.Close();
		textureLoadingContext.Stream = null;
	}

	public static void PostProcessTexture(TextureLoadingContext textureLoadingContext)
	{
		if (!textureLoadingContext.TextureProcessed)
		{
			TextureUtils.ApplyTexture2D(textureLoadingContext);
			TextureUtils.FixNPOTTexture(textureLoadingContext);
			TextureUtils.FixNormalMap(textureLoadingContext);
			if (textureLoadingContext.MaterialMapperContext.VirtualMaterial != null && textureLoadingContext.TextureType == TextureType.Diffuse)
			{
				textureLoadingContext.MaterialMapperContext.VirtualMaterial.HasAlpha |= textureLoadingContext.HasAlpha;
			}
			textureLoadingContext.MaterialMapperContext.Material.PostProcessTexture(textureLoadingContext);
			textureLoadingContext.TextureProcessed = true;
		}
	}
}
