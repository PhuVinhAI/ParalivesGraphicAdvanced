using System;
using System.Collections.Generic;
using System.IO;
using TriLibCore.SFB;
using TriLibCore.Utils;

namespace TriLibCore.Mappers;

public class FilePickerExternalDataMapper : ExternalDataMapper
{
	public override Stream Map(AssetLoaderContext assetLoaderContext, string originalFilename, out string finalPath)
	{
		if (!string.IsNullOrEmpty(originalFilename))
		{
			IList<ItemWithStream> customData = CustomDataHelper.GetCustomData<IList<ItemWithStream>>(assetLoaderContext.CustomData);
			if (customData == null)
			{
				throw new Exception("Missing custom context data.");
			}
			string text = FileUtils.GetShortFilename(originalFilename).ToLowerInvariant();
			foreach (ItemWithStream item in customData)
			{
				if (item.HasData)
				{
					string text2 = FileUtils.GetShortFilename(item.Name).ToLowerInvariant();
					if (text == text2)
					{
						finalPath = item.Name;
						return item.OpenStream();
					}
				}
			}
		}
		finalPath = null;
		return null;
	}
}
