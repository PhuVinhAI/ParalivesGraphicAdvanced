using System;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace TriLibCore;

public class ZipLoadCustomContextData
{
	public ZipFile ZipFile;

	public Stream Stream;

	public object CustomData;

	public Action<IContextualizedError> OnError;

	public Action<AssetLoaderContext> OnMaterialsLoad;
}
