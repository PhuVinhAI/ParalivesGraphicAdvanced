using System;
using ICSharpCode.SharpZipLib.Zip;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Mappers;

public class ZipFileTextureMapper : TextureMapper
{
	public override TextureLoadingContext Map(AssetLoaderContext assetLoaderContext, ITexture texture)
	{
		ZipFile zipFile = (CustomDataHelper.GetCustomData<ZipLoadCustomContextData>(assetLoaderContext.CustomData) ?? throw new Exception("Missing custom context data.")).ZipFile;
		if (zipFile == null)
		{
			throw new Exception("Zip file instance is null.");
		}
		if (string.IsNullOrWhiteSpace(texture.Filename))
		{
			if (assetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning("Texture name is null.");
			}
			return null;
		}
		string text = FileUtils.GetShortFilename(texture.Filename).ToLowerInvariant();
		foreach (ZipEntry item in zipFile)
		{
			if (item.IsFile)
			{
				string text2 = FileUtils.GetShortFilename(item.Name).ToLowerInvariant();
				string fileExtension;
				if (text == text2)
				{
					return new TextureLoadingContext
					{
						Context = assetLoaderContext,
						Stream = AssetLoaderZip.ZipFileEntryToStream(out fileExtension, item, zipFile),
						Texture = texture
					};
				}
			}
		}
		return null;
	}
}
