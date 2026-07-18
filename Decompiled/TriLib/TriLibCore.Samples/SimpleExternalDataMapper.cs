using System;
using System.IO;
using TriLibCore.Mappers;

namespace TriLibCore.Samples;

public class SimpleExternalDataMapper : ExternalDataMapper
{
	private Func<string, Stream> _streamReceivingCallback;

	private Func<string, string> _finalPathReceivingCallback;

	public void Setup(Func<string, Stream> streamReceivingCallback, Func<string, string> finalPathReceivingCallback)
	{
		if (streamReceivingCallback == null)
		{
			throw new Exception("Callback parameter is missing.");
		}
		_streamReceivingCallback = streamReceivingCallback;
		_finalPathReceivingCallback = finalPathReceivingCallback;
	}

	public override Stream Map(AssetLoaderContext assetLoaderContext, string originalFilename, out string finalPath)
	{
		finalPath = ((_finalPathReceivingCallback != null) ? _finalPathReceivingCallback(originalFilename) : originalFilename);
		return _streamReceivingCallback(originalFilename);
	}
}
