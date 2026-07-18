using System;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using TriLibCore.Utils;

namespace TriLibCore.Mappers;

public class ZipFileExternalDataMapper : ExternalDataMapper
{
	public override Stream Map(AssetLoaderContext assetLoaderContext, string originalFilename, out string finalPath)
	{
		ZipFile zipFile = (CustomDataHelper.GetCustomData<ZipLoadCustomContextData>(assetLoaderContext.CustomData) ?? throw new Exception("Missing custom context data.")).ZipFile;
		if (zipFile == null)
		{
			throw new Exception("Zip file instance is null.");
		}
		string text = FileUtils.GetShortFilename(originalFilename).ToLowerInvariant();
		foreach (ZipEntry item in zipFile)
		{
			if (item.IsFile)
			{
				string text2 = FileUtils.GetShortFilename(item.Name).ToLowerInvariant();
				if (text == text2)
				{
					finalPath = zipFile.Name;
					string fileExtension;
					return AssetLoaderZip.ZipFileEntryToStream(out fileExtension, item, zipFile);
				}
			}
		}
		finalPath = null;
		return null;
	}
}
