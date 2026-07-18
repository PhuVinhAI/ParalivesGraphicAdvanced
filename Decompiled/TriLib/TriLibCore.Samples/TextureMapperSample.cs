using System;
using System.IO;
using TriLibCore.Interfaces;
using TriLibCore.Mappers;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Samples;

public class TextureMapperSample : TextureMapper
{
	public override TextureLoadingContext Map(AssetLoaderContext assetLoaderContext, ITexture texture)
	{
		string text = assetLoaderContext.BasePath + "/" + FileUtils.GetFilename(texture.Filename);
		if (File.Exists(text))
		{
			TextureLoadingContext result = new TextureLoadingContext
			{
				Context = assetLoaderContext,
				Stream = File.OpenRead(text),
				Texture = texture
			};
			Debug.Log("Found texture at: " + text);
			return result;
		}
		throw new Exception("Texture [" + texture.Filename + "] not found.");
	}
}
