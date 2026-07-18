using System;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Mappers;

public class TextureMapper : ScriptableObject
{
	[Obsolete("Please use the second override.")]
	public virtual TextureLoadingContext Map(AssetLoaderContext assetLoaderContext, ITexture texture)
	{
		return null;
	}

	public virtual void Map(TextureLoadingContext textureLoadingContext)
	{
		TextureLoadingContext textureLoadingContext2 = Map(textureLoadingContext.Context, textureLoadingContext.Texture);
		if (textureLoadingContext2 != null)
		{
			textureLoadingContext.Stream = textureLoadingContext2.Stream;
		}
	}
}
