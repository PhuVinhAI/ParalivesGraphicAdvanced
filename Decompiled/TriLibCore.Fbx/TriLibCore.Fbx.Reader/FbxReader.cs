using System;
using System.IO;
using System.Text;
using TriLibCore.Extensions;
using TriLibCore.Fbx.ASCII;
using TriLibCore.Fbx.Binary;
using TriLibCore.Interfaces;

namespace TriLibCore.Fbx.Reader;

public class FbxReader : ReaderBase
{
	internal enum ProcessingSteps
	{
		Parsing,
		ProcessHeaderExtension,
		ProcessGlobalSettings,
		ProcessDefinitions,
		ProcessObjects,
		ProcessConnections,
		PostProcessDeformers,
		PostProcessModels,
		PostProcessPivots,
		PostProcessGeometries,
		PostProcessAnimations,
		PostProcessTextures
	}

	[Obsolete("Feature removed.")]
	public static bool FBXCompatibilityMode = true;

	public static FBXPivotMode PivotMode = FBXPivotMode.PreserveRotationPivot;

	[Obsolete("Feature removed.")]
	public static bool EnableSpecularMaterials = false;

	public static double? FBXConversionPrecision;

	[Obsolete("Will be integrated in all readers.")]
	public static bool MergeSingleChildDocument = false;

	private static bool BufferizeStream = true;

	private byte[] _fileBuffer;

	protected override Type LoadingStepEnumType => typeof(ProcessingSteps);

	public override string Name => "FBX";

	public static string[] GetExtensions()
	{
		return new string[1] { "fbx" };
	}

	public override IRootModel ReadStream(Stream stream, AssetLoaderContext assetLoaderContext, string filename = null, Action<AssetLoaderContext, float> onProgress = null)
	{
		base.ReadStream(stream, assetLoaderContext, filename, onProgress);
		if (IsBinary(stream))
		{
			IRootModel model = ParseBinary(stream);
			PostProcessModel(ref model);
			return model;
		}
		if (IsASCII(stream))
		{
			IRootModel model2 = ParseASCII(stream);
			PostProcessModel(ref model2);
			return model2;
		}
		return null;
	}

	protected override IRootModel CreateRootModel()
	{
		return new FBXDocument();
	}

	private IRootModel ParseBinary(Stream stream)
	{
		FBXProcessor fBXProcessor = new FBXProcessor(this);
		Stream inputStream;
		if (BufferizeStream && !(stream is MemoryStream))
		{
			_fileBuffer = new byte[stream.Length];
			stream.Read(_fileBuffer, 0, (int)stream.Length);
			inputStream = new MemoryStream(_fileBuffer);
		}
		else
		{
			inputStream = stream;
		}
		FBXBinaryReader fBXBinaryReader = new FBXBinaryReader(inputStream, this, fBXProcessor);
		FBXNode rootNode = fBXBinaryReader.ReadDocument();
		FBXRootModel result = fBXProcessor.Process(rootNode, isBinary: true);
		fBXBinaryReader.Unload();
		fBXBinaryReader.Dispose();
		return result;
	}

	private IRootModel ParseASCII(Stream stream)
	{
		FBXProcessor fBXProcessor = new FBXProcessor(this);
		Stream stream2;
		if (BufferizeStream && !(stream is MemoryStream))
		{
			_fileBuffer = new byte[stream.Length];
			stream.Read(_fileBuffer, 0, (int)stream.Length);
			stream2 = new MemoryStream(_fileBuffer);
		}
		else
		{
			stream2 = stream;
		}
		FBXNode rootNode = new FBXASCIIReader(fBXProcessor, stream2).ReadDocument();
		UpdateLoadingPercentage(1f);
		return fBXProcessor.Process(rootNode, isBinary: false);
	}

	private static bool IsBinary(Stream stream)
	{
		bool result = false;
		byte[] array = new byte[18];
		stream.Read(array, 0, 18);
		if (Encoding.UTF8.GetString(array) == "Kaydara FBX Binary")
		{
			result = true;
		}
		stream.Seek(0L, SeekOrigin.Begin);
		return result;
	}

	private static bool IsASCII(Stream stream)
	{
		return stream.MatchRegex("FBXHeaderExtension\\s*:");
	}
}
