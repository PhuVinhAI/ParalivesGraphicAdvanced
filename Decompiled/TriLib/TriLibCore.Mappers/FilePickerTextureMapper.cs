using System;
using System.Collections.Generic;
using TriLibCore.Interfaces;
using TriLibCore.SFB;
using TriLibCore.Utils;

namespace TriLibCore.Mappers;

public class FilePickerTextureMapper : TextureMapper
{
	public override TextureLoadingContext Map(AssetLoaderContext assetLoaderContext, ITexture texture)
	{
		if (string.IsNullOrEmpty(texture.Filename))
		{
			return null;
		}
		IList<ItemWithStream> customData = CustomDataHelper.GetCustomData<IList<ItemWithStream>>(assetLoaderContext.CustomData);
		if (customData != null)
		{
			string text = FileUtils.GetShortFilename(texture.Filename).ToLowerInvariant();
			foreach (ItemWithStream item in customData)
			{
				if (item.HasData)
				{
					string text2 = FileUtils.GetShortFilename(item.Name).ToLowerInvariant();
					if (text == text2)
					{
						return new TextureLoadingContext
						{
							Context = assetLoaderContext,
							Stream = item.OpenStream(),
							Texture = texture
						};
					}
				}
			}
			return null;
		}
		throw new Exception("Missing custom context data.");
	}
}
