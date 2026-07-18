using System;
using System.IO;
using TriLibCore.Interfaces;

namespace TriLibCore.Gltf.Reader;

public class GltfReader : ReaderBase
{
	internal enum ProcessingSteps
	{
		Parsing,
		LoadBuffers,
		ConvertTextures,
		ConvertMaterials,
		ConvertGeometryGroups,
		ConvertScenes,
		ConvertBindPoses,
		PostProcessModels,
		ConvertAnimations
	}

	public static float SpotLightDistance = 999999f;

	private readonly GtlfProcessor _gtlfProcessor;

	public static Func<byte[], GltfTempGeometryGroup> DracoDecompressorCallback;

	public override string Name => "GLTF2";

	protected override Type LoadingStepEnumType => typeof(ProcessingSteps);

	public static string[] GetExtensions()
	{
		return new string[2] { "gltf", "glb" };
	}

	public GltfReader()
	{
		_gtlfProcessor = new GtlfProcessor(this);
	}

	public override IRootModel ReadStream(Stream stream, AssetLoaderContext assetLoaderContext, string filename = null, Action<AssetLoaderContext, float> onProgress = null)
	{
		base.ReadStream(stream, assetLoaderContext, filename, onProgress);
		IRootModel model = _gtlfProcessor.ParseModel(stream);
		PostProcessModel(ref model);
		return model;
	}

	protected override IRootModel CreateRootModel()
	{
		return new GltfRootModel();
	}
}
