using System;
using System.IO;
using TriLibCore.Interfaces;
using TriLibCore.Mappers;

namespace TriLibCore.Samples;

public class SimpleTextureMapper : TextureMapper
{
	private Func<ITexture, Stream> _streamReceivingCallback;

	public void Setup(Func<ITexture, Stream> streamReceivingCallback)
	{
		if (streamReceivingCallback == null)
		{
			throw new Exception("Callback parameter is missing.");
		}
		_streamReceivingCallback = streamReceivingCallback;
	}

	public override TextureLoadingContext Map(AssetLoaderContext assetLoaderContext, ITexture texture)
	{
		Stream stream = _streamReceivingCallback(texture);
		return new TextureLoadingContext
		{
			Context = assetLoaderContext,
			Stream = stream,
			Texture = texture
		};
	}
}
