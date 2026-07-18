using System;
using System.IO;
using TriLibCore.Interfaces;

namespace TriLibCore.Ply.Reader;

public class PlyReader : ReaderBase
{
	internal enum ProcessingSteps
	{
		Parsing,
		ConvertMaterials,
		ConvertGeometryGroups,
		PostProcessGeometries
	}

	public override string Name => "PLY";

	protected override Type LoadingStepEnumType => typeof(ProcessingSteps);

	public static string[] GetExtensions()
	{
		return new string[1] { "ply" };
	}

	public override IRootModel ReadStream(Stream stream, AssetLoaderContext assetLoaderContext, string filename = null, Action<AssetLoaderContext, float> onProgress = null)
	{
		base.ReadStream(stream, assetLoaderContext, filename, onProgress);
		IRootModel model = new PlyProcessor().Process(this, stream);
		PostProcessModel(ref model);
		return model;
	}

	protected override IRootModel CreateRootModel()
	{
		return new PlyRootModel();
	}
}
